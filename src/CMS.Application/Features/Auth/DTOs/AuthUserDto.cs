using CMS.Domain.Enums;

namespace CMS.Application.Features.Auth.DTOs;

public record AuthUserDto(
	Guid Id,
	string Email,
	string DisplayName,
	Role Role
);
