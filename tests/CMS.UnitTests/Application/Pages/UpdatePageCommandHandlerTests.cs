using CMS.Application.Features.Pages.Commands.UpdatePage;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace CMS.UnitTests.Application.Pages;

public class UpdatePageCommandHandlerTests
{
	private readonly IRepository<Page> _pages = Substitute.For<IRepository<Page>>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private UpdatePageCommandHandler CreateHandler() => new(_pages, _uow);

	[Fact]
	public async Task Handle_ValidCommand_UpdatesPage()
	{
		var pageId = Guid.NewGuid();
		var page = new Page { Id = pageId, SiteId = Guid.NewGuid(), Slug = "old-slug", Title = "Old Title" };
		_pages.GetByIdAsync(pageId, default).Returns(page);

		var command = new UpdatePageCommand(pageId, "New Title", "new-slug", 5, true);
		var result = await CreateHandler().Handle(command, default);

		Assert.Equal("New Title", result.Title);
		Assert.Equal("new-slug", result.Slug);
		Assert.Equal(5, result.SortOrder);
		Assert.True(result.IsPublished);
		_pages.Received(1).Update(page);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_PageNotFound_ThrowsNotFoundException()
	{
		_pages.GetByIdAsync(Arg.Any<Guid>(), default).ReturnsNull();

		await Assert.ThrowsAsync<NotFoundException>(
			() => CreateHandler().Handle(new UpdatePageCommand(Guid.NewGuid(), "T", "s", 0, false), default));
	}
}
