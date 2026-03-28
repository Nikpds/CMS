using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;

	public LogoutCommandHandler(IUserRepository users, IUnitOfWork uow)
	{
		_users = users;
		_uow = uow;
	}

	public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
			?? throw new NotFoundException("User", request.UserId);

		user.RefreshTokenHash = null;
		user.RefreshTokenExpiresAt = null;

		_users.Update(user);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
