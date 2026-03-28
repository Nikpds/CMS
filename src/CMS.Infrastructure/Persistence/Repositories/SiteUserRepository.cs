using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence.Repositories;

public class SiteUserRepository : ISiteUserRepository
{
	private readonly CmsDbContext _db;

	public SiteUserRepository(CmsDbContext db)
	{
		_db = db;
	}

	public async Task<SiteUser?> FindAsync(Guid siteId, Guid userId, CancellationToken cancellationToken = default) =>
		await _db.SiteUsers.FirstOrDefaultAsync(su => su.SiteId == siteId && su.UserId == userId, cancellationToken);

	public async Task AddAsync(SiteUser siteUser, CancellationToken cancellationToken = default) =>
		await _db.SiteUsers.AddAsync(siteUser, cancellationToken);

	public void Remove(SiteUser siteUser) =>
		_db.SiteUsers.Remove(siteUser);
}
