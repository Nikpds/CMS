namespace CMS.Domain.Entities;

public class Site : BaseEntity
{
	public required string Name { get; set; }
	public required string Slug { get; set; }
	public required string ApiKey { get; set; }
	public required string DefaultLanguage { get; set; }
	public bool IsActive { get; set; } = true;

	public ICollection<SiteLanguage> Languages { get; set; } = [];
	public ICollection<Page> Pages { get; set; } = [];
	public ICollection<MediaAsset> MediaAssets { get; set; } = [];
	public ICollection<SiteUser> SiteUsers { get; set; } = [];
}
