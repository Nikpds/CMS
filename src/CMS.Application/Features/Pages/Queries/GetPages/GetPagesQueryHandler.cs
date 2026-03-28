using CMS.Application.Common;
using CMS.Application.Features.Pages.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Pages.Queries.GetPages;

public class GetPagesQueryHandler : IRequestHandler<GetPagesQuery, PagedResult<PageDto>>
{
	private readonly IRepository<Page> _pages;

	public GetPagesQueryHandler(IRepository<Page> pages)
	{
		_pages = pages;
	}

	public async Task<PagedResult<PageDto>> Handle(GetPagesQuery request, CancellationToken cancellationToken)
	{
		var all = await _pages.GetAllAsync(cancellationToken);

		var query = all.Where(p => p.SiteId == request.SiteId).AsEnumerable();

		if (!string.IsNullOrWhiteSpace(request.Search))
		{
			var search = request.Search.ToLowerInvariant();
			query = query.Where(p =>
				p.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
				p.Slug.Contains(search, StringComparison.OrdinalIgnoreCase));
		}

		var ordered = query.OrderBy(p => p.SortOrder).ToList();
		var totalCount = ordered.Count;

		var items = ordered
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.Select(p => new PageDto(p.Id, p.SiteId, p.Slug, p.Title, p.SortOrder, p.IsPublished, p.CreatedAtUtc))
			.ToList();

		return new PagedResult<PageDto>(items, totalCount, request.Page, request.PageSize);
	}
}
