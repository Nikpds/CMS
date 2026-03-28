using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence.Repositories;

public class SiteRepository : Repository<Site>, ISiteRepository
{
	public SiteRepository(CmsDbContext context) : base(context) { }

	public async Task<Site?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
		await Context.Sites
			.Include(s => s.Languages)
			.FirstOrDefaultAsync(s => s.Slug == slug, cancellationToken);

	public async Task<Site?> GetByApiKeyAsync(string apiKey, CancellationToken cancellationToken = default) =>
		await Context.Sites
			.FirstOrDefaultAsync(s => s.ApiKey == apiKey, cancellationToken);

	public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default) =>
		await Context.Sites.AnyAsync(s => s.Slug == slug, cancellationToken);

	public async Task<(IReadOnlyList<Site> Items, int TotalCount)> GetPagedAsync(
		string? search, int page, int pageSize, CancellationToken cancellationToken = default)
	{
		var query = Context.Sites.AsQueryable();

		if (!string.IsNullOrWhiteSpace(search))
			query = query.Where(s => s.Name.Contains(search) || s.Slug.Contains(search));

		var total = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(s => s.Name)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return (items, total);
	}
}
