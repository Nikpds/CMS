using CMS.Application.Features.Public.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicPages;

public class GetPublicPagesQueryHandler : IRequestHandler<GetPublicPagesQuery, List<PublicPageDto>>
{
	private readonly IPublicRepository _repo;

	public GetPublicPagesQueryHandler(IPublicRepository repo)
	{
		_repo = repo;
	}

	public async Task<List<PublicPageDto>> Handle(GetPublicPagesQuery request, CancellationToken cancellationToken)
	{
		var site = await _repo.GetActiveSiteBySlugAsync(request.SiteSlug, cancellationToken: cancellationToken)
			?? throw new NotFoundException("Site", request.SiteSlug);

		var pages = await _repo.GetPublishedPagesAsync(site.Id, cancellationToken);

		return pages.Select(page => MapPage(page, request.LanguageCode)).ToList();
	}

	private static PublicPageDto MapPage(Domain.Entities.Page page, string languageCode)
	{
		var sections = page.Sections
			.OrderBy(s => s.SortOrder)
			.Select(section => MapSection(section, languageCode))
			.ToList();

		return new PublicPageDto(page.Id, page.Slug, page.Title, page.SortOrder, sections);
	}

	private static PublicSectionDto MapSection(Domain.Entities.Section section, string languageCode)
	{
		var blocks = section.ContentBlocks
			.Where(b => b.LanguageCode == languageCode)
			.OrderBy(b => b.SortOrder)
			.Select(b => new PublicContentBlockDto(b.Key, b.Value, b.ContentType, b.SortOrder))
			.ToList();

		return new PublicSectionDto(section.Key, section.Label, section.SortOrder, blocks);
	}
}
