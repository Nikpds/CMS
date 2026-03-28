using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.AssignUserToSite;

public class AssignUserToSiteCommandHandler : IRequestHandler<AssignUserToSiteCommand>
{
	private readonly ISiteRepository _sites;
	private readonly IUserRepository _users;
	private readonly ISiteUserRepository _siteUsers;
	private readonly IUnitOfWork _uow;

	public AssignUserToSiteCommandHandler(
		ISiteRepository sites,
		IUserRepository users,
		ISiteUserRepository siteUsers,
		IUnitOfWork uow)
	{
		_sites = sites;
		_users = users;
		_siteUsers = siteUsers;
		_uow = uow;
	}

	public async Task Handle(AssignUserToSiteCommand request, CancellationToken cancellationToken)
	{
		var site = await _sites.GetByIdAsync(request.SiteId, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteId);

		var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
			?? throw new NotFoundException("User", request.UserId);

		var existing = await _siteUsers.FindAsync(request.SiteId, request.UserId, cancellationToken);
		if (existing is not null)
			throw new ConflictException($"User '{request.UserId}' is already assigned to site '{request.SiteId}'.");

		var siteUser = new SiteUser { SiteId = request.SiteId, UserId = request.UserId };
		await _siteUsers.AddAsync(siteUser, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
