using CMS.Application.Features.Users.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;

	public UpdateUserCommandHandler(IUserRepository users, IUnitOfWork uow)
	{
		_users = users;
		_uow = uow;
	}

	public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
			?? throw new NotFoundException("User", request.UserId);

		user.DisplayName = request.DisplayName;
		user.Role = request.Role;

		_users.Update(user);
		await _uow.SaveChangesAsync(cancellationToken);

		return new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive, user.CreatedAtUtc);
	}
}
