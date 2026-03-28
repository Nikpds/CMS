using CMS.Application.Features.ContentBlocks.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.ContentBlocks.Commands.BulkUpsertContentBlocks;

public class BulkUpsertContentBlocksCommandHandler : IRequestHandler<BulkUpsertContentBlocksCommand, List<ContentBlockDto>>
{
	private readonly IRepository<ContentBlock> _blocks;
	private readonly IUnitOfWork _uow;

	public BulkUpsertContentBlocksCommandHandler(IRepository<ContentBlock> blocks, IUnitOfWork uow)
	{
		_blocks = blocks;
		_uow = uow;
	}

	public async Task<List<ContentBlockDto>> Handle(BulkUpsertContentBlocksCommand request, CancellationToken cancellationToken)
	{
		var all = await _blocks.GetAllAsync(cancellationToken);
		var existing = all
			.Where(b => b.SectionId == request.SectionId && b.LanguageCode == request.LanguageCode)
			.ToList();

		var requestKeys = request.Blocks.Select(b => b.Key).ToHashSet();

		// Delete blocks not in the request
		foreach (var block in existing.Where(b => !requestKeys.Contains(b.Key)))
		{
			_blocks.Remove(block);
		}

		// Upsert blocks
		var resultBlocks = new List<ContentBlock>();

		foreach (var item in request.Blocks)
		{
			var existingBlock = existing.FirstOrDefault(b => b.Key == item.Key);
			if (existingBlock is not null)
			{
				existingBlock.Value = item.Value;
				existingBlock.ContentType = item.ContentType;
				existingBlock.SortOrder = item.SortOrder;
				_blocks.Update(existingBlock);
				resultBlocks.Add(existingBlock);
			}
			else
			{
				var newBlock = new ContentBlock
				{
					SectionId = request.SectionId,
					LanguageCode = request.LanguageCode,
					Key = item.Key,
					Value = item.Value,
					ContentType = item.ContentType,
					SortOrder = item.SortOrder,
				};
				await _blocks.AddAsync(newBlock, cancellationToken);
				resultBlocks.Add(newBlock);
			}
		}

		await _uow.SaveChangesAsync(cancellationToken);

		return resultBlocks
			.OrderBy(b => b.SortOrder)
			.Select(b => new ContentBlockDto(b.Id, b.SectionId, b.Key, b.LanguageCode, b.Value, b.ContentType, b.SortOrder))
			.ToList();
	}
}
