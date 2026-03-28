namespace CMS.Domain.Entities;

public class Page : AuditableEntity
{
	public Guid SiteId { get; set; }
	public required string Slug { get; set; }
	public required string Title { get; set; }
	public int SortOrder { get; set; }
	public bool IsPublished { get; set; }

	public Site Site { get; set; } = null!;
	public ICollection<Section> Sections { get; set; } = [];
}
