using CMS.Application.Features.Sections.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sections.Commands.CreateSection;

public class CreateSectionCommandHandler : IRequestHandler<CreateSectionCommand, SectionDto>
{
	private readonly IRepository<Section> _sections;
	private readonly IUnitOfWork _uow;

	public CreateSectionCommandHandler(IRepository<Section> sections, IUnitOfWork uow)
	{
		_sections = sections;
		_uow = uow;
	}

	public async Task<SectionDto> Handle(CreateSectionCommand request, CancellationToken cancellationToken)
	{
		var all = await _sections.GetAllAsync(cancellationToken);
		var keyExists = all.Any(s => s.PageId == request.PageId && s.Key == request.Key);

		if (keyExists)
			throw new ConflictException($"A section with key '{request.Key}' already exists on this page.");

		var section = new Section
		{
			PageId = request.PageId,
			Key = request.Key,
			Label = request.Label,
			SortOrder = request.SortOrder,
		};

		await _sections.AddAsync(section, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);

		return new SectionDto(section.Id, section.PageId, section.Key, section.Label, section.SortOrder, section.CreatedAtUtc);
	}
}
