using CMS.Domain.Enums;

namespace CMS.Application.Features.Users.DTOs;

public record UserDto(
	Guid Id,
	string Email,
	string DisplayName,
	Role Role,
	bool IsActive,
	DateTime CreatedAtUtc
);
