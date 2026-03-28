using CMS.Application.Features.Public.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicPage;

public class GetPublicPageQueryHandler : IRequestHandler<GetPublicPageQuery, PublicPageDto>
{
	private readonly IPublicRepository _repo;

	public GetPublicPageQueryHandler(IPublicRepository repo)
	{
		_repo = repo;
	}

	public async Task<PublicPageDto> Handle(GetPublicPageQuery request, CancellationToken cancellationToken)
	{
		var site = await _repo.GetActiveSiteBySlugAsync(request.SiteSlug, cancellationToken: cancellationToken)
			?? throw new NotFoundException("Site", request.SiteSlug);

		var page = await _repo.GetPublishedPageBySlugAsync(site.Id, request.PageSlug, cancellationToken)
			?? throw new NotFoundException("Page", request.PageSlug);

		var sections = page.Sections
			.OrderBy(s => s.SortOrder)
			.Select(section =>
			{
				var blocks = section.ContentBlocks
					.Where(b => b.LanguageCode == request.LanguageCode)
					.OrderBy(b => b.SortOrder)
					.Select(b => new PublicContentBlockDto(b.Key, b.Value, b.ContentType, b.SortOrder))
					.ToList();

				return new PublicSectionDto(section.Key, section.Label, section.SortOrder, blocks);
			})
			.ToList();

		return new PublicPageDto(page.Id, page.Slug, page.Title, page.SortOrder, sections);
	}
}
