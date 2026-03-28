using CMS.Application.Features.Media.DTOs;
using MediatR;

namespace CMS.Application.Features.Media.Commands.UploadMedia;

public record UploadMediaCommand(
	Guid SiteId,
	Guid UploadedByUserId,
	string FileName,
	string MimeType,
	byte[] Data,
	string? AltText
) : IRequest<MediaAssetDto>;
