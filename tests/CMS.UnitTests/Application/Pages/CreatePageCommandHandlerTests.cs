using CMS.Application.Features.Pages.Commands.CreatePage;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using NSubstitute;

namespace CMS.UnitTests.Application.Pages;

public class CreatePageCommandHandlerTests
{
	private readonly IRepository<Page> _pages = Substitute.For<IRepository<Page>>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private CreatePageCommandHandler CreateHandler() => new(_pages, _uow);

	[Fact]
	public async Task Handle_ValidCommand_ReturnsPageDto()
	{
		var siteId = Guid.NewGuid();
		_pages.GetAllAsync(default).Returns([]);

		var command = new CreatePageCommand(siteId, "about", "About", 1);
		var result = await CreateHandler().Handle(command, default);

		Assert.Equal("about", result.Slug);
		Assert.Equal("About", result.Title);
		Assert.Equal(siteId, result.SiteId);
		Assert.False(result.IsPublished);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_DuplicateSlug_ThrowsConflictException()
	{
		var siteId = Guid.NewGuid();
		var existing = new Page { Id = Guid.NewGuid(), SiteId = siteId, Slug = "about", Title = "About" };
		_pages.GetAllAsync(default).Returns([existing]);

		var command = new CreatePageCommand(siteId, "about", "About 2", 2);

		await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(command, default));
	}
}
