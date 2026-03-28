using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CMS.Infrastructure.Persistence;

/// <summary>
/// Used by `dotnet ef migrations` tooling only — not registered in DI.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CmsDbContext>
{
	public CmsDbContext CreateDbContext(string[] args)
	{
		var options = new DbContextOptionsBuilder<CmsDbContext>()
			.UseSqlServer("Server=localhost;Database=CMS_Design;Trusted_Connection=True;TrustServerCertificate=True;")
			.Options;

		return new CmsDbContext(options);
	}
}
