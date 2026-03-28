using CMS.Application.Features.Sites.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Queries.GetSite;

public class GetSiteQueryHandler : IRequestHandler<GetSiteQuery, SiteDto>
{
	private readonly ISiteRepository _sites;

	public GetSiteQueryHandler(ISiteRepository sites)
	{
		_sites = sites;
	}

	public async Task<SiteDto> Handle(GetSiteQuery request, CancellationToken cancellationToken)
	{
		var site = await _sites.GetByIdAsync(request.SiteId, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteId);

		return new SiteDto(site.Id, site.Name, site.Slug, site.DefaultLanguage, site.IsActive, site.ApiKey, site.CreatedAtUtc);
	}
}
