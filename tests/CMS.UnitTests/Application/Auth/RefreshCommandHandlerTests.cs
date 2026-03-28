using CMS.Application.Features.Auth.Commands.Login;
using CMS.Application.Features.Auth.Commands.Refresh;
using CMS.Application.Settings;
using CMS.Domain.Entities;
using CMS.Domain.Enums;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace CMS.UnitTests.Application.Auth;

public class RefreshCommandHandlerTests
{
	private readonly IUserRepository _users = Substitute.For<IUserRepository>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
	private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
	private readonly IOptions<JwtSettings> _jwtOptions =
		Options.Create(new JwtSettings
		{
			Secret = "test-secret-key-that-is-long-enough",
			Issuer = "test",
			Audience = "test",
			AccessTokenExpiryMinutes = 60,
			RefreshTokenExpiryDays = 7,
		});

	private RefreshCommandHandler CreateHandler() =>
		new(_users, _uow, _tokenService, _jwtOptions);

	private static User MakeUser(bool isActive = true, bool tokenExpired = false) => new()
	{
		Id = Guid.NewGuid(),
		Email = "admin@cms.local",
		DisplayName = "Admin",
		PasswordHash = "hashed",
		Role = Role.SuperAdmin,
		IsActive = isActive,
		RefreshTokenHash = LoginCommandHandler.HashToken("valid-raw-token"),
		RefreshTokenExpiresAt = tokenExpired
			? DateTime.UtcNow.AddDays(-1)
			: DateTime.UtcNow.AddDays(7),
	};

	[Fact]
	public async Task Handle_ValidToken_ReturnsNewTokens()
	{
		var user = MakeUser();
		_users.GetByRefreshTokenHashAsync(Arg.Any<string>(), default).Returns(user);
		_tokenService.GenerateAccessToken(user).Returns("new-access");
		_tokenService.GenerateRefreshToken().Returns("new-refresh");

		var result = await CreateHandler().Handle(new RefreshCommand("valid-raw-token"), default);

		Assert.Equal("new-access", result.AccessToken);
		Assert.Equal("new-refresh", result.RawRefreshToken);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_TokenNotFound_ThrowsForbiddenException()
	{
		_users.GetByRefreshTokenHashAsync(Arg.Any<string>(), default).ReturnsNull();

		await Assert.ThrowsAsync<ForbiddenException>(
			() => CreateHandler().Handle(new RefreshCommand("unknown-token"), default));
	}

	[Fact]
	public async Task Handle_ExpiredToken_ThrowsForbiddenException()
	{
		_users.GetByRefreshTokenHashAsync(Arg.Any<string>(), default).Returns(MakeUser(tokenExpired: true));

		await Assert.ThrowsAsync<ForbiddenException>(
			() => CreateHandler().Handle(new RefreshCommand("valid-raw-token"), default));
	}

	[Fact]
	public async Task Handle_InactiveUser_ThrowsForbiddenException()
	{
		_users.GetByRefreshTokenHashAsync(Arg.Any<string>(), default).Returns(MakeUser(isActive: false));

		await Assert.ThrowsAsync<ForbiddenException>(
			() => CreateHandler().Handle(new RefreshCommand("valid-raw-token"), default));
	}
}
