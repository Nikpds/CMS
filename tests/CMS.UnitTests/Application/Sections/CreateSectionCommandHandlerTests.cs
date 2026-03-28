using CMS.Application.Features.Sections.Commands.CreateSection;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using NSubstitute;

namespace CMS.UnitTests.Application.Sections;

public class CreateSectionCommandHandlerTests
{
	private readonly IRepository<Section> _sections = Substitute.For<IRepository<Section>>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private CreateSectionCommandHandler CreateHandler() => new(_sections, _uow);

	[Fact]
	public async Task Handle_ValidCommand_ReturnsSectionDto()
	{
		var pageId = Guid.NewGuid();
		_sections.GetAllAsync(default).Returns([]);

		var command = new CreateSectionCommand(pageId, "hero", "Hero Section", 1);
		var result = await CreateHandler().Handle(command, default);

		Assert.Equal("hero", result.Key);
		Assert.Equal("Hero Section", result.Label);
		Assert.Equal(pageId, result.PageId);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_DuplicateKey_ThrowsConflictException()
	{
		var pageId = Guid.NewGuid();
		var existing = new Section { Id = Guid.NewGuid(), PageId = pageId, Key = "hero", Label = "Hero" };
		_sections.GetAllAsync(default).Returns([existing]);

		var command = new CreateSectionCommand(pageId, "hero", "Hero 2", 2);

		await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(command, default));
	}
}
