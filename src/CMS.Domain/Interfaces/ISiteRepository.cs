using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces;

public interface ISiteRepository : IRepository<Site>
{
	Task<Site?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
	Task<Site?> GetByApiKeyAsync(string apiKey, CancellationToken cancellationToken = default);
	Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
	Task<(IReadOnlyList<Site> Items, int TotalCount)> GetPagedAsync(
		string? search, int page, int pageSize, CancellationToken cancellationToken = default);
}
