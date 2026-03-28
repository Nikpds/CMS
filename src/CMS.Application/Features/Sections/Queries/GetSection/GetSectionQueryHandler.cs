using CMS.Application.Features.Sections.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sections.Queries.GetSection;

public class GetSectionQueryHandler : IRequestHandler<GetSectionQuery, SectionDto>
{
	private readonly IRepository<Section> _sections;

	public GetSectionQueryHandler(IRepository<Section> sections)
	{
		_sections = sections;
	}

	public async Task<SectionDto> Handle(GetSectionQuery request, CancellationToken cancellationToken)
	{
		var section = await _sections.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Section", request.Id);

		return new SectionDto(section.Id, section.PageId, section.Key, section.Label, section.SortOrder, section.CreatedAtUtc);
	}
}
