using CMS.Application.Features.Sections.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sections.Commands.UpdateSection;

public class UpdateSectionCommandHandler : IRequestHandler<UpdateSectionCommand, SectionDto>
{
	private readonly IRepository<Section> _sections;
	private readonly IUnitOfWork _uow;

	public UpdateSectionCommandHandler(IRepository<Section> sections, IUnitOfWork uow)
	{
		_sections = sections;
		_uow = uow;
	}

	public async Task<SectionDto> Handle(UpdateSectionCommand request, CancellationToken cancellationToken)
	{
		var section = await _sections.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Section", request.Id);

		section.Label = request.Label;
		section.SortOrder = request.SortOrder;

		_sections.Update(section);
		await _uow.SaveChangesAsync(cancellationToken);

		return new SectionDto(section.Id, section.PageId, section.Key, section.Label, section.SortOrder, section.CreatedAtUtc);
	}
}
