using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sections.Commands.DeleteSection;

public class DeleteSectionCommandHandler : IRequestHandler<DeleteSectionCommand>
{
	private readonly IRepository<Section> _sections;
	private readonly IUnitOfWork _uow;

	public DeleteSectionCommandHandler(IRepository<Section> sections, IUnitOfWork uow)
	{
		_sections = sections;
		_uow = uow;
	}

	public async Task Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
	{
		var section = await _sections.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("Section", request.Id);

		_sections.Remove(section);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
