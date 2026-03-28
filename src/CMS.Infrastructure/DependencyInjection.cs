using CMS.Application.Interfaces;
using CMS.Application.Settings;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using CMS.Infrastructure.Persistence.Repositories;
using CMS.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var provider = configuration["DatabaseProvider"] ?? "SqlServer";
		var connectionString = configuration.GetConnectionString("Default")
			?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

		services.AddDbContext<CmsDbContext>(options =>
		{
			if (provider.Equals("MariaDb", StringComparison.OrdinalIgnoreCase))
				options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
			else
				options.UseSqlServer(connectionString);
		});

		// Unit of Work — CmsDbContext implements IUnitOfWork
		services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CmsDbContext>());

		// Repositories
		services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
		services.AddScoped<ISiteRepository, SiteRepository>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ISiteUserRepository, SiteUserRepository>();
		services.AddScoped<IPublicRepository, PublicRepository>();

		// Services
		services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
		services.AddScoped<ITokenService, JwtTokenService>();
		services.AddScoped<IPasswordHasher, PasswordHasher>();
		services.AddScoped<IMediaStore, DbMediaStore>();
		services.AddHttpContextAccessor();
		services.AddScoped<ICurrentUserService, CurrentUserService>();

		return services;
	}
}
