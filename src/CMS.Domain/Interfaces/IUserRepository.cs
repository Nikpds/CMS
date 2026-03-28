using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
	Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
	Task<User?> GetByRefreshTokenHashAsync(string hash, CancellationToken cancellationToken = default);
}
