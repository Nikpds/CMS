using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.DeleteSite;

public class DeleteSiteCommandHandler : IRequestHandler<DeleteSiteCommand>
{
	private readonly ISiteRepository _sites;
	private readonly IUnitOfWork _uow;

	public DeleteSiteCommandHandler(ISiteRepository sites, IUnitOfWork uow)
	{
		_sites = sites;
		_uow = uow;
	}

	public async Task Handle(DeleteSiteCommand request, CancellationToken cancellationToken)
	{
		var site = await _sites.GetByIdAsync(request.SiteId, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteId);

		_sites.Remove(site);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
