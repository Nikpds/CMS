using CMS.Application.Features.Users.DTOs;
using CMS.Domain.Enums;
using MediatR;

namespace CMS.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(
	Guid UserId,
	string DisplayName,
	Role Role
) : IRequest<UserDto>;
