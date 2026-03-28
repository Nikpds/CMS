using CMS.Application.Features.Sections.DTOs;
using MediatR;

namespace CMS.Application.Features.Sections.Queries.GetSection;

public record GetSectionQuery(Guid Id) : IRequest<SectionDto>;
