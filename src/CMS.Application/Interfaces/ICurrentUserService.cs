namespace CMS.Application.Interfaces;

public interface ICurrentUserService
{
	Guid? UserId { get; }
}
