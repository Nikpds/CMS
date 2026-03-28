namespace CMS.Domain.Entities;

public class SiteUser
{
	public Guid UserId { get; set; }
	public Guid SiteId { get; set; }
	public DateTime AssignedAtUtc { get; set; }

	public User User { get; set; } = null!;
	public Site Site { get; set; } = null!;
}
