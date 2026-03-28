namespace CMS.Domain.Entities;

public class SiteLanguage : BaseEntity
{
	public Guid SiteId { get; set; }
	public required string LanguageCode { get; set; }
	public required string Label { get; set; }
	public bool IsDefault { get; set; }

	public Site Site { get; set; } = null!;
}
