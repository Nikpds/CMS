namespace CMS.Application.Features.Media.DTOs;

public record MediaAssetDto(
	Guid Id,
	Guid SiteId,
	string FileName,
	string MimeType,
	long FileSizeBytes,
	string? AltText,
	DateTime CreatedAtUtc
);
