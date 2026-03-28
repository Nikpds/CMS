using CMS.Domain.Enums;

namespace CMS.Domain.Entities;

public class ContentBlock : AuditableEntity
{
	public Guid SectionId { get; set; }
	public required string LanguageCode { get; set; }
	public required string Key { get; set; }
	public string? Value { get; set; }
	public ContentType ContentType { get; set; }
	public int SortOrder { get; set; }

	public Section Section { get; set; } = null!;
}
