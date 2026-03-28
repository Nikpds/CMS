using CMS.Application.Features.Auth.Commands.Login;
using CMS.Application.Features.Auth.DTOs;
using CMS.Application.Settings;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace CMS.Application.Features.Auth.Commands.Refresh;

public class RefreshCommandHandler : IRequestHandler<RefreshCommand, LoginResponseDto>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;
	private readonly ITokenService _tokenService;
	private readonly JwtSettings _jwtSettings;

	public RefreshCommandHandler(
		IUserRepository users,
		IUnitOfWork uow,
		ITokenService tokenService,
		IOptions<JwtSettings> jwtSettings)
	{
		_users = users;
		_uow = uow;
		_tokenService = tokenService;
		_jwtSettings = jwtSettings.Value;
	}

	public async Task<LoginResponseDto> Handle(RefreshCommand request, CancellationToken cancellationToken)
	{
		var hash = LoginCommandHandler.HashToken(request.RawToken);

		var user = await _users.GetByRefreshTokenHashAsync(hash, cancellationToken)
			?? throw new ForbiddenException("Invalid or expired refresh token.");

		if (user.RefreshTokenExpiresAt < DateTime.UtcNow)
			throw new ForbiddenException("Refresh token has expired.");

		if (!user.IsActive)
			throw new ForbiddenException("Your account is disabled.");

		var accessToken = _tokenService.GenerateAccessToken(user);
		var rawRefreshToken = _tokenService.GenerateRefreshToken();

		user.RefreshTokenHash = LoginCommandHandler.HashToken(rawRefreshToken);
		user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

		_users.Update(user);
		await _uow.SaveChangesAsync(cancellationToken);

		return new LoginResponseDto(
			accessToken,
			rawRefreshToken,
			new AuthUserDto(user.Id, user.Email, user.DisplayName, user.Role));
	}
}
