using CMS.Application.Interfaces;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Persistence;

public class CmsDbContext : DbContext, IUnitOfWork
{
	private readonly ICurrentUserService? _currentUserService;

	public CmsDbContext(DbContextOptions<CmsDbContext> options, ICurrentUserService? currentUserService = null)
		: base(options)
	{
		_currentUserService = currentUserService;
	}

	public DbSet<Site> Sites => Set<Site>();
	public DbSet<SiteLanguage> SiteLanguages => Set<SiteLanguage>();
	public DbSet<Page> Pages => Set<Page>();
	public DbSet<Section> Sections => Set<Section>();
	public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
	public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
	public DbSet<User> Users => Set<User>();
	public DbSet<SiteUser> SiteUsers => Set<SiteUser>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(CmsDbContext).Assembly);
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		var now = DateTime.UtcNow;

		foreach (var entry in ChangeTracker.Entries<BaseEntity>())
		{
			if (entry.State == EntityState.Added)
			{
				entry.Entity.Id = entry.Entity.Id == Guid.Empty ? Guid.NewGuid() : entry.Entity.Id;
				entry.Entity.CreatedAtUtc = now;
				entry.Entity.UpdatedAtUtc = now;
			}
			else if (entry.State == EntityState.Modified)
			{
				entry.Entity.UpdatedAtUtc = now;
			}
		}

		foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
		{
			if (entry.State is EntityState.Added or EntityState.Modified)
				entry.Entity.LastModifiedByUserId = _currentUserService?.UserId;
		}

		foreach (var entry in ChangeTracker.Entries<SiteUser>())
		{
			if (entry.State == EntityState.Added)
				entry.Entity.AssignedAtUtc = now;
		}

		return base.SaveChangesAsync(cancellationToken);
	}
}
