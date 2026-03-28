using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Users.Commands.DeactivateUser;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;

	public DeactivateUserCommandHandler(IUserRepository users, IUnitOfWork uow)
	{
		_users = users;
		_uow = uow;
	}

	public async Task Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
			?? throw new NotFoundException("User", request.UserId);

		user.IsActive = false;
		user.RefreshTokenHash = null;
		user.RefreshTokenExpiresAt = null;

		_users.Update(user);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
