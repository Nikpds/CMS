using CMS.Application.Features.Public.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicSite;

public class GetPublicSiteQueryHandler : IRequestHandler<GetPublicSiteQuery, PublicSiteDto>
{
	private readonly IPublicRepository _repo;

	public GetPublicSiteQueryHandler(IPublicRepository repo)
	{
		_repo = repo;
	}

	public async Task<PublicSiteDto> Handle(GetPublicSiteQuery request, CancellationToken cancellationToken)
	{
		var site = await _repo.GetActiveSiteBySlugAsync(request.SiteSlug, includeLanguages: true, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteSlug);

		var languages = site.Languages
			.OrderBy(l => l.IsDefault ? 0 : 1)
			.ThenBy(l => l.LanguageCode)
			.Select(l => l.LanguageCode)
			.ToList();

		return new PublicSiteDto(site.Name, site.Slug, site.DefaultLanguage, languages);
	}
}
