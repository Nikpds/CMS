namespace CMS.Domain.Entities;

public class Section : AuditableEntity
{
	public Guid PageId { get; set; }
	public required string Key { get; set; }
	public required string Label { get; set; }
	public int SortOrder { get; set; }

	public Page Page { get; set; } = null!;
	public ICollection<ContentBlock> ContentBlocks { get; set; } = [];
}
