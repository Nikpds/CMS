using CMS.Application.Features.Pages.Commands.DeletePage;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace CMS.UnitTests.Application.Pages;

public class DeletePageCommandHandlerTests
{
	private readonly IRepository<Page> _pages = Substitute.For<IRepository<Page>>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private DeletePageCommandHandler CreateHandler() => new(_pages, _uow);

	[Fact]
	public async Task Handle_ValidCommand_DeletesPage()
	{
		var pageId = Guid.NewGuid();
		var page = new Page { Id = pageId, SiteId = Guid.NewGuid(), Slug = "home", Title = "Home" };
		_pages.GetByIdAsync(pageId, default).Returns(page);

		await CreateHandler().Handle(new DeletePageCommand(pageId), default);

		_pages.Received(1).Remove(page);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_PageNotFound_ThrowsNotFoundException()
	{
		_pages.GetByIdAsync(Arg.Any<Guid>(), default).ReturnsNull();

		await Assert.ThrowsAsync<NotFoundException>(
			() => CreateHandler().Handle(new DeletePageCommand(Guid.NewGuid()), default));
	}
}
