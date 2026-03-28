using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
	public UserRepository(CmsDbContext context) : base(context) { }

	public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
		await Context.Users
			.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

	public async Task<User?> GetByRefreshTokenHashAsync(string hash, CancellationToken cancellationToken = default) =>
		await Context.Users
			.FirstOrDefaultAsync(u => u.RefreshTokenHash == hash, cancellationToken);
}
