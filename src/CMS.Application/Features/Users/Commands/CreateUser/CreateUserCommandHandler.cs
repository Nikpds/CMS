using CMS.Application.Features.Users.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;
	private readonly IPasswordHasher _passwordHasher;

	public CreateUserCommandHandler(IUserRepository users, IUnitOfWork uow, IPasswordHasher passwordHasher)
	{
		_users = users;
		_uow = uow;
		_passwordHasher = passwordHasher;
	}

	public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
	{
		if (await _users.GetByEmailAsync(request.Email, cancellationToken) is not null)
			throw new ConflictException($"A user with email '{request.Email}' already exists.");

		var user = new User
		{
			Email = request.Email,
			PasswordHash = _passwordHasher.Hash(request.Password),
			DisplayName = request.DisplayName,
			Role = request.Role,
		};

		await _users.AddAsync(user, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);

		return new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive, user.CreatedAtUtc);
	}
}
