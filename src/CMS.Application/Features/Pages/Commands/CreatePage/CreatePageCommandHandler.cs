using CMS.Application.Features.Pages.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Pages.Commands.CreatePage;

public class CreatePageCommandHandler : IRequestHandler<CreatePageCommand, PageDto>
{
	private readonly IRepository<Page> _pages;
	private readonly IUnitOfWork _uow;

	public CreatePageCommandHandler(IRepository<Page> pages, IUnitOfWork uow)
	{
		_pages = pages;
		_uow = uow;
	}

	public async Task<PageDto> Handle(CreatePageCommand request, CancellationToken cancellationToken)
	{
		var all = await _pages.GetAllAsync(cancellationToken);
		var slugExists = all.Any(p => p.SiteId == request.SiteId && p.Slug == request.Slug);

		if (slugExists)
			throw new ConflictException($"A page with slug '{request.Slug}' already exists in this site.");

		var page = new Page
		{
			SiteId = request.SiteId,
			Slug = request.Slug,
			Title = request.Title,
			SortOrder = request.SortOrder,
			IsPublished = false,
		};

		await _pages.AddAsync(page, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);

		return new PageDto(page.Id, page.SiteId, page.Slug, page.Title, page.SortOrder, page.IsPublished, page.CreatedAtUtc);
	}
}
