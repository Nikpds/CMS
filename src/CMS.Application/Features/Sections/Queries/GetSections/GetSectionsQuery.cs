using CMS.Application.Features.Sections.DTOs;
using MediatR;

namespace CMS.Application.Features.Sections.Queries.GetSections;

public record GetSectionsQuery(Guid PageId) : IRequest<List<SectionDto>>;
