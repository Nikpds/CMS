using CMS.Application.Features.ContentBlocks.DTOs;
using MediatR;

namespace CMS.Application.Features.ContentBlocks.Queries.GetContentBlocks;

public record GetContentBlocksQuery(Guid SectionId, string LanguageCode) : IRequest<List<ContentBlockDto>>;
