using CMS.Application.Features.Sections.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sections.Queries.GetSections;

public class GetSectionsQueryHandler : IRequestHandler<GetSectionsQuery, List<SectionDto>>
{
	private readonly IRepository<Section> _sections;

	public GetSectionsQueryHandler(IRepository<Section> sections)
	{
		_sections = sections;
	}

	public async Task<List<SectionDto>> Handle(GetSectionsQuery request, CancellationToken cancellationToken)
	{
		var all = await _sections.GetAllAsync(cancellationToken);

		return all
			.Where(s => s.PageId == request.PageId)
			.OrderBy(s => s.SortOrder)
			.Select(s => new SectionDto(s.Id, s.PageId, s.Key, s.Label, s.SortOrder, s.CreatedAtUtc))
			.ToList();
	}
}
