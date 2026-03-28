using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.RemoveUserFromSite;

public class RemoveUserFromSiteCommandHandler : IRequestHandler<RemoveUserFromSiteCommand>
{
	private readonly ISiteUserRepository _siteUsers;
	private readonly IUnitOfWork _uow;

	public RemoveUserFromSiteCommandHandler(ISiteUserRepository siteUsers, IUnitOfWork uow)
	{
		_siteUsers = siteUsers;
		_uow = uow;
	}

	public async Task Handle(RemoveUserFromSiteCommand request, CancellationToken cancellationToken)
	{
		var siteUser = await _siteUsers.FindAsync(request.SiteId, request.UserId, cancellationToken)
			?? throw new NotFoundException("SiteUser", $"{request.SiteId}/{request.UserId}");

		_siteUsers.Remove(siteUser);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
