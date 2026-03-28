using CMS.Application.Features.ContentBlocks.DTOs;
using CMS.Domain.Enums;
using MediatR;

namespace CMS.Application.Features.ContentBlocks.Commands.BulkUpsertContentBlocks;

public record ContentBlockUpsertItem(string Key, string? Value, ContentType ContentType, int SortOrder);

public record BulkUpsertContentBlocksCommand(
	Guid SectionId,
	string LanguageCode,
	List<ContentBlockUpsertItem> Blocks) : IRequest<List<ContentBlockDto>>;
