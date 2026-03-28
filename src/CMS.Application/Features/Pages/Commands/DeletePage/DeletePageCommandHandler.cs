using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Pages.Commands.DeletePage;

public class DeletePageCommandHandler : IRequestHandler<DeletePageCommand>
{
	private readonly IRepository<Page> _pages;
	private readonly IUnitOfWork _uow;

	public DeletePageCommandHandler(IRepository<Page> pages, IUnitOfWork uow)
	{
		_pages = pages;
		_uow = uow;
	}

	public async Task Handle(DeletePageCommand request, CancellationToken cancellationToken)
	{
		var page = await _pages.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Page", request.Id);

		_pages.Remove(page);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
