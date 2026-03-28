namespace CMS.Application.Features.Auth.DTOs;

public record LoginResponseDto(
	string AccessToken,
	string RawRefreshToken,
	AuthUserDto User
);
