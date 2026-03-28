using CMS.Domain.Entities;
using CMS.Domain.Enums;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Api;

public static class DataSeeder
{
	public static async Task SeedAsync(IServiceProvider services)
	{
		await using var scope = services.CreateAsyncScope();
		var context = scope.ServiceProvider.GetRequiredService<CmsDbContext>();
		var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
		var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

		try
		{
			await context.Database.MigrateAsync();

			if (!await context.Users.AnyAsync(u => u.Role == Role.SuperAdmin))
			{
				var admin = new User
				{
					Email = "admin@cms.local",
					DisplayName = "Super Admin",
					PasswordHash = passwordHasher.Hash("Admin@123456"),
					Role = Role.SuperAdmin,
				};

				context.Users.Add(admin);
				await context.SaveChangesAsync();

				logger.LogInformation("Seeded default SuperAdmin: admin@cms.local");
			}
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Error during database seeding");
			throw;
		}
	}
}
