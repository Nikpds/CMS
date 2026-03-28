using CMS.Application.Features.Pages.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Pages.Queries.GetPage;

public class GetPageQueryHandler : IRequestHandler<GetPageQuery, PageDto>
{
	private readonly IRepository<Page> _pages;

	public GetPageQueryHandler(IRepository<Page> pages)
	{
		_pages = pages;
	}

	public async Task<PageDto> Handle(GetPageQuery request, CancellationToken cancellationToken)
	{
		var page = await _pages.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Page", request.Id);

		return new PageDto(page.Id, page.SiteId, page.Slug, page.Title, page.SortOrder, page.IsPublished, page.CreatedAtUtc);
	}
}
