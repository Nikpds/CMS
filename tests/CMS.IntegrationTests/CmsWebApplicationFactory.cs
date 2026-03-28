using CMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.IntegrationTests;

public class CmsWebApplicationFactory : WebApplicationFactory<Program>
{
	// Fixed DB name per factory instance so all scopes share the same in-memory database
	private readonly string _dbName = "TestDb_" + Guid.NewGuid();

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		// Provide a dummy connection string so AddInfrastructure doesn't throw
		builder.ConfigureAppConfiguration((_, config) =>
		{
			config.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["ConnectionStrings:Default"] = "Server=.;Database=TestDb;",
				["DatabaseProvider"] = "SqlServer",
			});
		});

		builder.ConfigureServices(services =>
		{
			// Remove all EF Core registrations for CmsDbContext so we can
			// swap SqlServer for the InMemory provider cleanly.
			var toRemove = services
				.Where(d =>
					d.ServiceType == typeof(DbContextOptions<CmsDbContext>) ||
					d.ServiceType == typeof(CmsDbContext) ||
					(d.ServiceType.IsGenericType &&
					 d.ServiceType.GetGenericArguments().Length == 1 &&
					 d.ServiceType.GetGenericArguments()[0] == typeof(CmsDbContext) &&
					 d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration")))
				.ToList();

			foreach (var d in toRemove)
				services.Remove(d);

			services.AddDbContext<CmsDbContext>(options =>
				options.UseInMemoryDatabase(_dbName));
		});

		builder.UseEnvironment("Testing");
	}
}
