using CMS.Application.Features.ContentBlocks.Commands.BulkUpsertContentBlocks;
using CMS.Domain.Entities;
using CMS.Domain.Enums;
using CMS.Domain.Interfaces;
using NSubstitute;

namespace CMS.UnitTests.Application.ContentBlocks;

public class BulkUpsertContentBlocksCommandHandlerTests
{
	private readonly IRepository<ContentBlock> _blocks = Substitute.For<IRepository<ContentBlock>>();
	private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

	private BulkUpsertContentBlocksCommandHandler CreateHandler() => new(_blocks, _uow);

	private static ContentBlock MakeBlock(Guid sectionId, string key, string lang = "en") => new()
	{
		Id = Guid.NewGuid(),
		SectionId = sectionId,
		LanguageCode = lang,
		Key = key,
		Value = "old value",
		ContentType = ContentType.Text,
		SortOrder = 0,
	};

	[Fact]
	public async Task Handle_NewBlocks_InsertsAll()
	{
		var sectionId = Guid.NewGuid();
		_blocks.GetAllAsync(default).Returns([]);

		var command = new BulkUpsertContentBlocksCommand(sectionId, "en", [
			new ContentBlockUpsertItem("title", "Hello", ContentType.Text, 1),
			new ContentBlockUpsertItem("body", "<p>Text</p>", ContentType.RichText, 2),
		]);

		var result = await CreateHandler().Handle(command, default);

		Assert.Equal(2, result.Count);
		await _blocks.Received(2).AddAsync(Arg.Any<ContentBlock>(), default);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_ExistingBlocks_UpdatesValues()
	{
		var sectionId = Guid.NewGuid();
		var existing = MakeBlock(sectionId, "title");
		_blocks.GetAllAsync(default).Returns([existing]);

		var command = new BulkUpsertContentBlocksCommand(sectionId, "en", [
			new ContentBlockUpsertItem("title", "Updated Title", ContentType.Text, 1),
		]);

		var result = await CreateHandler().Handle(command, default);

		Assert.Single(result);
		Assert.Equal("Updated Title", result[0].Value);
		_blocks.Received(1).Update(existing);
		await _uow.Received(1).SaveChangesAsync(default);
	}

	[Fact]
	public async Task Handle_RemovedKeys_DeletesBlocks()
	{
		var sectionId = Guid.NewGuid();
		var existingTitle = MakeBlock(sectionId, "title");
		var existingBody = MakeBlock(sectionId, "body");
		_blocks.GetAllAsync(default).Returns([existingTitle, existingBody]);

		// Only send "title" — "body" should be deleted
		var command = new BulkUpsertContentBlocksCommand(sectionId, "en", [
			new ContentBlockUpsertItem("title", "Title", ContentType.Text, 1),
		]);

		var result = await CreateHandler().Handle(command, default);

		Assert.Single(result);
		_blocks.Received(1).Remove(existingBody);
		await _uow.Received(1).SaveChangesAsync(default);
	}
}
