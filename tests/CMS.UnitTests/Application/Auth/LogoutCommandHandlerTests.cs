using CMS.Application.Features.Auth.Commands.Login;
using CMS.Application.Features.Auth.Commands.Logout;
using CMS.Domain.Entities;
using CMS.Domain.Enums;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace CMS.UnitTests.Application.Auth;

public class LogoutCommandHandlerTests
{
	private readonly IUserRepository _users = Substitute.For<IUserRepository>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private LogoutCommandHandler CreateHandler() => new(_users, _uow);

	private static User MakeUser() => new()
	{
		Id = Guid.NewGuid(),
		Email = "admin@cms.local",
		DisplayName = "Admin",
		PasswordHash = "hashed",
		Role = Role.SuperAdmin,
		IsActive = true,
		RefreshTokenHash = LoginCommandHandler.HashToken("old-token"),
		RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7),
	};

	[Fact]
	public async Task Handle_ValidUser_ClearsRefreshToken()
	{
		var user = MakeUser();
		_users.GetByIdAsync(user.Id, default).Returns(user);

		await CreateHandler().Handle(new LogoutCommand(user.Id), default);

		Assert.Null(user.RefreshTokenHash);
		Assert.Null(user.RefreshTokenExpiresAt);
		_users.Received(1).Update(user);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_UserNotFound_ThrowsNotFoundException()
	{
		_users.GetByIdAsync(Arg.Any<Guid>(), default).ReturnsNull();

		await Assert.ThrowsAsync<NotFoundException>(
			() => CreateHandler().Handle(new LogoutCommand(Guid.NewGuid()), default));
	}
}
