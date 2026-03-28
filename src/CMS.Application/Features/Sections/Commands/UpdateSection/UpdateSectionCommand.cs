using CMS.Application.Features.Sections.DTOs;
using MediatR;

namespace CMS.Application.Features.Sections.Commands.UpdateSection;

public record UpdateSectionCommand(Guid Id, string Label, int SortOrder) : IRequest<SectionDto>;
