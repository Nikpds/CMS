using CMS.Application.Features.Users.DTOs;
using CMS.Domain.Enums;
using MediatR;

namespace CMS.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
	string Email,
	string Password,
	string DisplayName,
	Role Role
) : IRequest<UserDto>;
