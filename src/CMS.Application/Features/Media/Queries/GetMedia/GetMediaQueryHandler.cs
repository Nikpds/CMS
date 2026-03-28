using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Media.Queries.GetMedia;

public class GetMediaQueryHandler : IRequestHandler<GetMediaQuery, (byte[] Data, string MimeType, string FileName)>
{
	private readonly IRepository<MediaAsset> _mediaRepo;

	public GetMediaQueryHandler(IRepository<MediaAsset> mediaRepo)
	{
		_mediaRepo = mediaRepo;
	}

	public async Task<(byte[] Data, string MimeType, string FileName)> Handle(GetMediaQuery request, CancellationToken cancellationToken)
	{
		var asset = await _mediaRepo.GetByIdAsync(request.MediaId, cancellationToken)
			?? throw new NotFoundException("MediaAsset", request.MediaId);

		return (asset.Data, asset.MimeType, asset.FileName);
	}
}
