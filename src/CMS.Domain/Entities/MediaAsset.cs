namespace CMS.Domain.Entities;

public class MediaAsset : BaseEntity
{
	public Guid SiteId { get; set; }
	public Guid UploadedByUserId { get; set; }
	public required string FileName { get; set; }
	public required string MimeType { get; set; }
	public long FileSizeBytes { get; set; }
	public required byte[] Data { get; set; }
	public string? AltText { get; set; }

	public Site Site { get; set; } = null!;
	public User UploadedBy { get; set; } = null!;
}
