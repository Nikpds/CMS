using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.ContentBlocks.Commands.DeleteContentBlock;

public class DeleteContentBlockCommandHandler : IRequestHandler<DeleteContentBlockCommand>
{
	private readonly IRepository<ContentBlock> _blocks;
	private readonly IUnitOfWork _uow;

	public DeleteContentBlockCommandHandler(IRepository<ContentBlock> blocks, IUnitOfWork uow)
	{
		_blocks = blocks;
		_uow = uow;
	}

	public async Task Handle(DeleteContentBlockCommand request, CancellationToken cancellationToken)
	{
		var block = await _blocks.GetByIdAsync(request.Id, cancellationToken)
			?? throw new NotFoundException("ContentBlock", request.Id);

		_blocks.Remove(block);
		await _uow.SaveChangesAsync(cancellationToken);
	}
}
