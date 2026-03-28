using System.Security.Cryptography;
using System.Text;
using CMS.Application.Features.Auth.DTOs;
using CMS.Application.Settings;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace CMS.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
	private readonly IUserRepository _users;
	private readonly IUnitOfWork _uow;
	private readonly ITokenService _tokenService;
	private readonly IPasswordHasher _passwordHasher;
	private readonly JwtSettings _jwtSettings;

	public LoginCommandHandler(
		IUserRepository users,
		IUnitOfWork uow,
		ITokenService tokenService,
		IPasswordHasher passwordHasher,
		IOptions<JwtSettings> jwtSettings)
	{
		_users = users;
		_uow = uow;
		_tokenService = tokenService;
		_passwordHasher = passwordHasher;
		_jwtSettings = jwtSettings.Value;
	}

	public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByEmailAsync(request.Email, cancellationToken)
			?? throw new NotFoundException("User", request.Email);

		if (!user.IsActive)
			throw new ForbiddenException("Your account is disabled.");

		if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
			throw new ForbiddenException("Invalid credentials.");

		var accessToken = _tokenService.GenerateAccessToken(user);
		var rawRefreshToken = _tokenService.GenerateRefreshToken();

		user.RefreshTokenHash = HashToken(rawRefreshToken);
		user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

		_users.Update(user);
		await _uow.SaveChangesAsync(cancellationToken);

		return new LoginResponseDto(
			accessToken,
			rawRefreshToken,
			new AuthUserDto(user.Id, user.Email, user.DisplayName, user.Role));
	}

	internal static string HashToken(string token) =>
		Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
