using CMS.Domain.Enums;

namespace CMS.Domain.Entities;

public class User : BaseEntity
{
	public required string Email { get; set; }
	public required string PasswordHash { get; set; }
	public required string DisplayName { get; set; }
	public Role Role { get; set; }
	public bool IsActive { get; set; } = true;

	public string? RefreshTokenHash { get; set; }
	public DateTime? RefreshTokenExpiresAt { get; set; }

	public ICollection<SiteUser> SiteUsers { get; set; } = [];
}
