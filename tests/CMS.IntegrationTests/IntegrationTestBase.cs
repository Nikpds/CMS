using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.IntegrationTests;

public abstract class IntegrationTestBase : IClassFixture<CmsWebApplicationFactory>, IAsyncLifetime
{
	protected readonly HttpClient Client;
	protected readonly CmsWebApplicationFactory Factory;

	protected static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
	};

	protected IntegrationTestBase(CmsWebApplicationFactory factory)
	{
		Factory = factory;
		Client = factory.CreateClient();
	}

	public async Task InitializeAsync()
	{
		await SeedAdminUserAsync();
	}

	public Task DisposeAsync() => Task.CompletedTask;

	protected async Task<string> LoginAsAdminAsync()
	{
		var response = await Client.PostAsync("/api/auth/login",
			JsonContent("{ \"email\": \"admin@cms.local\", \"password\": \"Admin@123456\" }"));

		if (!response.IsSuccessStatusCode)
		{
			await SeedAdminUserAsync();
			response = await Client.PostAsync("/api/auth/login",
				JsonContent("{ \"email\": \"admin@cms.local\", \"password\": \"Admin@123456\" }"));
		}

		var body = await response.Content.ReadAsStringAsync();
		var json = JsonDocument.Parse(body);
		return json.RootElement.GetProperty("accessToken").GetString()!;
	}

	protected void SetBearerToken(string token)
	{
		Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
	}

	protected static StringContent JsonContent(string json) =>
		new(json, Encoding.UTF8, "application/json");

	protected static StringContent JsonContent<T>(T obj) =>
		new(JsonSerializer.Serialize(obj, JsonOptions), Encoding.UTF8, "application/json");

	private async Task SeedAdminUserAsync()
	{
		using var scope = Factory.Services.CreateScope();
		var db = scope.ServiceProvider.GetRequiredService<CMS.Infrastructure.Persistence.CmsDbContext>();
		await db.Database.EnsureCreatedAsync();

		if (!db.Users.Any())
		{
			var hasher = scope.ServiceProvider.GetRequiredService<CMS.Domain.Interfaces.IPasswordHasher>();
			db.Users.Add(new CMS.Domain.Entities.User
			{
				Id = Guid.NewGuid(),
				Email = "admin@cms.local",
				PasswordHash = hasher.Hash("Admin@123456"),
				DisplayName = "Admin",
				Role = CMS.Domain.Enums.Role.SuperAdmin,
				IsActive = true,
			});
			await db.SaveChangesAsync();
		}
	}
}
