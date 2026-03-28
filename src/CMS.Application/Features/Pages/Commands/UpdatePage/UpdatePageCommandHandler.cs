using CMS.Application.Features.Pages.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Pages.Commands.UpdatePage;

public class UpdatePageCommandHandler : IRequestHandler<UpdatePageCommand, PageDto>
{
	private readonly IRepository<Page> _pages;
	private readonly IUnitOfWork _uow;

	public UpdatePageCommandHandler(IRepository<Page> pages, IUnitOfWork uow)
	{
		_pages = pages;
		_uow = uow;
	}

	public async Task<PageDto> Handle(UpdatePageCommand request, CancellationToken cancellationToken)
	{
		var page = await _pages.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Page", request.Id);

		page.Title = request.Title;
		page.Slug = request.Slug;
		page.SortOrder = request.SortOrder;
		page.IsPublished = request.IsPublished;

		_pages.Update(page);
		await _uow.SaveChangesAsync(cancellationToken);

		return new PageDto(page.Id, page.SiteId, page.Slug, page.Title, page.SortOrder, page.IsPublished, page.CreatedAtUtc);
	}
}
