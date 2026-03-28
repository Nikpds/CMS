using CMS.Application.Features.Media.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Media.Commands.UploadMedia;

public class UploadMediaCommandHandler : IRequestHandler<UploadMediaCommand, MediaAssetDto>
{
	private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

	private static readonly HashSet<string> AllowedMimeTypes =
	[
		"image/jpeg", "image/png", "image/gif", "image/webp", "image/svg+xml",
		"application/pdf",
	];

	private readonly IRepository<MediaAsset> _mediaRepo;
	private readonly IMediaStore _mediaStore;
	private readonly IUnitOfWork _uow;

	public UploadMediaCommandHandler(IRepository<MediaAsset> mediaRepo, IMediaStore mediaStore, IUnitOfWork uow)
	{
		_mediaRepo = mediaRepo;
		_mediaStore = mediaStore;
		_uow = uow;
	}

	public async Task<MediaAssetDto> Handle(UploadMediaCommand request, CancellationToken cancellationToken)
	{
		if (!AllowedMimeTypes.Contains(request.MimeType.ToLowerInvariant()))
			throw new CMS.Domain.Exceptions.ValidationException(
				new Dictionary<string, string[]> { ["file"] = [$"File type '{request.MimeType}' is not allowed. Allowed types: images and PDF."] });

		if (request.Data.Length > MaxFileSizeBytes)
			throw new ConflictException("File exceeds maximum size of 5 MB.");

		var asset = new MediaAsset
		{
			SiteId = request.SiteId,
			UploadedByUserId = request.UploadedByUserId,
			FileName = request.FileName,
			MimeType = request.MimeType,
			FileSizeBytes = request.Data.Length,
			Data = request.Data,
			AltText = request.AltText,
		};

		await _mediaRepo.AddAsync(asset, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);

		return new MediaAssetDto(asset.Id, asset.SiteId, asset.FileName, asset.MimeType,
			asset.FileSizeBytes, asset.AltText, asset.CreatedAtUtc);
	}
}
