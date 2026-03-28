using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence.Repositories;

public class PublicRepository : IPublicRepository
{
	private readonly CmsDbContext _context;

	public PublicRepository(CmsDbContext context)
	{
		_context = context;
	}

	public async Task<Site?> GetActiveSiteBySlugAsync(
		string slug,
		bool includeLanguages = false,
		CancellationToken cancellationToken = default)
	{
		var query = _context.Sites.Where(s => s.Slug == slug && s.IsActive);

		if (includeLanguages)
			query = query.Include(s => s.Languages);

		return await query.FirstOrDefaultAsync(cancellationToken);
	}

	public async Task<List<Page>> GetPublishedPagesAsync(Guid siteId, CancellationToken cancellationToken = default) =>
		await _context.Pages
			.Where(p => p.SiteId == siteId && p.IsPublished)
			.Include(p => p.Sections)
				.ThenInclude(s => s.ContentBlocks)
			.OrderBy(p => p.SortOrder)
			.ToListAsync(cancellationToken);

	public async Task<Page?> GetPublishedPageBySlugAsync(Guid siteId, string slug, CancellationToken cancellationToken = default) =>
		await _context.Pages
			.Where(p => p.SiteId == siteId && p.Slug == slug && p.IsPublished)
			.Include(p => p.Sections)
				.ThenInclude(s => s.ContentBlocks)
			.FirstOrDefaultAsync(cancellationToken);
}
