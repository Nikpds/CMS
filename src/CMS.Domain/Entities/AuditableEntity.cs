namespace CMS.Domain.Entities;

public abstract class AuditableEntity : BaseEntity
{
	public Guid? LastModifiedByUserId { get; set; }
	public User? LastModifiedBy { get; set; }
}
