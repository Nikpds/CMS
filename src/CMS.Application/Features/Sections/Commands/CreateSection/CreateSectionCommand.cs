using CMS.Application.Features.Sections.DTOs;
using MediatR;

namespace CMS.Application.Features.Sections.Commands.CreateSection;

public record CreateSectionCommand(Guid PageId, string Key, string Label, int SortOrder) : IRequest<SectionDto>;
