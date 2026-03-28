using CMS.Application.Features.Auth.Commands.Login;
using CMS.Application.Settings;
using CMS.Domain.Entities;
using CMS.Domain.Enums;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace CMS.UnitTests.Application.Auth;

public class LoginCommandHandlerTests
{
	private readonly IUserRepository _users = Substitute.For<IUserRepository>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
	private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
	private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
	private readonly IOptions<JwtSettings> _jwtOptions =
		Options.Create(new JwtSettings
		{
			Secret = "test-secret-key-that-is-long-enough",
			Issuer = "test",
			Audience = "test",
			AccessTokenExpiryMinutes = 60,
			RefreshTokenExpiryDays = 7,
		});

	private LoginCommandHandler CreateHandler() =>
		new(_users, _uow, _tokenService, _passwordHasher, _jwtOptions);

	private static User MakeUser(bool isActive = true) => new()
	{
		Id = Guid.NewGuid(),
		Email = "admin@cms.local",
		DisplayName = "Admin",
		PasswordHash = "hashed",
		Role = Role.SuperAdmin,
		IsActive = isActive,
	};

	[Fact]
	public async Task Handle_ValidCredentials_ReturnsTokens()
	{
		var user = MakeUser();
		var command = new LoginCommand("admin@cms.local", "Password1!");

		_users.GetByEmailAsync(command.Email, default).Returns(user);
		_passwordHasher.Verify(command.Password, user.PasswordHash).Returns(true);
		_tokenService.GenerateAccessToken(user).Returns("access-token");
		_tokenService.GenerateRefreshToken().Returns("refresh-token");

		var result = await CreateHandler().Handle(command, default);

		Assert.Equal("access-token", result.AccessToken);
		Assert.Equal("refresh-token", result.RawRefreshToken);
		Assert.Equal(user.Email, result.User.Email);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_UserNotFound_ThrowsNotFoundException()
	{
		_users.GetByEmailAsync(Arg.Any<string>(), default).ReturnsNull();

		var ex = await Assert.ThrowsAsync<NotFoundException>(
			() => CreateHandler().Handle(new LoginCommand("x@x.com", "pass"), default));

		Assert.Contains("x@x.com", ex.Message);
	}

	[Fact]
	public async Task Handle_InactiveUser_ThrowsForbiddenException()
	{
		_users.GetByEmailAsync(Arg.Any<string>(), default).Returns(MakeUser(isActive: false));
		_passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(true);

		await Assert.ThrowsAsync<ForbiddenException>(
			() => CreateHandler().Handle(new LoginCommand("a@b.com", "pass"), default));
	}

	[Fact]
	public async Task Handle_WrongPassword_ThrowsForbiddenException()
	{
		_users.GetByEmailAsync(Arg.Any<string>(), default).Returns(MakeUser());
		_passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

		await Assert.ThrowsAsync<ForbiddenException>(
			() => CreateHandler().Handle(new LoginCommand("a@b.com", "wrong"), default));
	}

	[Fact]
	public void HashToken_SameInput_ReturnsSameHash()
	{
		var h1 = LoginCommandHandler.HashToken("some-token");
		var h2 = LoginCommandHandler.HashToken("some-token");
		Assert.Equal(h1, h2);
	}

	[Fact]
	public void HashToken_DifferentInputs_ReturnDifferentHashes()
	{
		var h1 = LoginCommandHandler.HashToken("token-a");
		var h2 = LoginCommandHandler.HashToken("token-b");
		Assert.NotEqual(h1, h2);
	}
}
