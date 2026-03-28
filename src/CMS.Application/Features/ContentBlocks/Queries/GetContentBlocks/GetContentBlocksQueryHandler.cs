using CMS.Application.Features.ContentBlocks.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.ContentBlocks.Queries.GetContentBlocks;

public class GetContentBlocksQueryHandler : IRequestHandler<GetContentBlocksQuery, List<ContentBlockDto>>
{
	private readonly IRepository<ContentBlock> _blocks;

	public GetContentBlocksQueryHandler(IRepository<ContentBlock> blocks)
	{
		_blocks = blocks;
	}

	public async Task<List<ContentBlockDto>> Handle(GetContentBlocksQuery request, CancellationToken cancellationToken)
	{
		var all = await _blocks.GetAllAsync(cancellationToken);

		return all
			.Where(b => b.SectionId == request.SectionId && b.LanguageCode == request.LanguageCode)
			.OrderBy(b => b.SortOrder)
			.Select(b => new ContentBlockDto(b.Id, b.SectionId, b.Key, b.LanguageCode, b.Value, b.ContentType, b.SortOrder))
			.ToList();
	}
}
