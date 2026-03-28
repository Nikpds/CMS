using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Media.Commands.DeleteMedia;

public class DeleteMediaCommandHandler : IRequestHandler<DeleteMediaCommand>
{
	private readonly IMediaStore _mediaStore;

	public DeleteMediaCommandHandler(IMediaStore mediaStore)
	{
		_mediaStore = mediaStore;
	}

	public async Task Handle(DeleteMediaCommand request, CancellationToken cancellationToken)
	{
		await _mediaStore.DeleteAsync(request.MediaId, cancellationToken);
	}
}
