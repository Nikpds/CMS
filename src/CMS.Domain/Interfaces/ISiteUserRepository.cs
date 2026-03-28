using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces;

public interface ISiteUserRepository
{
	Task<SiteUser?> FindAsync(Guid siteId, Guid userId, CancellationToken cancellationToken = default);
	Task AddAsync(SiteUser siteUser, CancellationToken cancellationToken = default);
	void Remove(SiteUser siteUser);
}
