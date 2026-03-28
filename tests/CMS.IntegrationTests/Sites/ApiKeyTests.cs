using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Sites;

public class ApiKeyTests : IntegrationTestBase
{
	public ApiKeyTests(CmsWebApplicationFactory factory) : base(factory) { }

	private async Task<(string siteId, string siteSlug, string apiKey)> CreateSiteAsync(bool isActive = true)
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var slug = "apikey-site-" + Guid.NewGuid().ToString("N")[..6];
		var createResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "ApiKey Site", slug, defaultLanguage = "en" }));
		createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

		var body = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
		var siteId = body.RootElement.GetProperty("id").GetString()!;
		var apiKey = body.RootElement.GetProperty("apiKey").GetString()!;

		if (!isActive)
		{
			// Deactivate the site
			await Client.PutAsync($"/api/sites/{siteId}",
				JsonContent(new { name = "ApiKey Site", defaultLanguage = "en", isActive = false }));
		}

		return (siteId, slug, apiKey);
	}

	[Fact]
	public async Task Wrong_api_key_returns_401()
	{
		var (_, slug, _) = await CreateSiteAsync();
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", "wrong-key-value");

		var response = await Client.GetAsync($"/api/public/{slug}");

		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task Valid_api_key_for_inactive_site_returns_403()
	{
		var (_, slug, apiKey) = await CreateSiteAsync(isActive: false);
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

		var response = await Client.GetAsync($"/api/public/{slug}");

		response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task RegenerateApiKey_returns_200_with_different_key()
	{
		var (siteId, _, oldKey) = await CreateSiteAsync();
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var response = await Client.PostAsync($"/api/sites/{siteId}/regenerate-api-key", null);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		var newKey = body.RootElement.GetProperty("apiKey").GetString()!;
		newKey.Should().NotBe(oldKey);
	}

	[Fact]
	public async Task After_regeneration_old_api_key_is_rejected()
	{
		var (siteId, slug, oldKey) = await CreateSiteAsync();
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		// Regenerate
		await Client.PostAsync($"/api/sites/{siteId}/regenerate-api-key", null);

		// Try old key
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", oldKey);

		var response = await Client.GetAsync($"/api/public/{slug}");
		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task After_regeneration_new_api_key_is_accepted()
	{
		var (siteId, slug, _) = await CreateSiteAsync();
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var regenResponse = await Client.PostAsync($"/api/sites/{siteId}/regenerate-api-key", null);
		var newKey = JsonDocument.Parse(await regenResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("apiKey").GetString()!;

		// Use new key
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", newKey);

		var response = await Client.GetAsync($"/api/public/{slug}");
		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}
}
