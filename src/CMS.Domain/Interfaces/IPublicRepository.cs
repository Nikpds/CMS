using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces;

public interface IPublicRepository
{
	Task<Site?> GetActiveSiteBySlugAsync(string slug, bool includeLanguages = false, CancellationToken cancellationToken = default);
	Task<List<Page>> GetPublishedPagesAsync(Guid siteId, CancellationToken cancellationToken = default);
	Task<Page?> GetPublishedPageBySlugAsync(Guid siteId, string slug, CancellationToken cancellationToken = default);
}
