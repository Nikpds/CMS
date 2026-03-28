using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Public;

public class PublicEndpointsTests : IntegrationTestBase
{
	public PublicEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	private async Task<(string siteSlug, string apiKey)> CreateActiveSiteAsync()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var slug = "pub-site-" + Guid.NewGuid().ToString("N")[..6];
		var response = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Public Site", slug, defaultLanguage = "en" }));
		response.StatusCode.Should().Be(HttpStatusCode.Created);

		var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		var apiKey = body.RootElement.GetProperty("apiKey").GetString()!;

		return (slug, apiKey);
	}

	[Fact]
	public async Task GetPublicSite_without_api_key_returns_401()
	{
		var (slug, _) = await CreateActiveSiteAsync();
		Client.DefaultRequestHeaders.Remove("X-Api-Key");

		var response = await Client.GetAsync($"/api/public/{slug}");

		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task GetPublicSite_with_valid_api_key_returns_200_with_site_info()
	{
		var (slug, apiKey) = await CreateActiveSiteAsync();
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

		var response = await Client.GetAsync($"/api/public/{slug}");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain(slug);
	}

	[Fact]
	public async Task GetPublicPages_returns_200_empty_initially()
	{
		var (slug, apiKey) = await CreateActiveSiteAsync();
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

		var response = await Client.GetAsync($"/api/public/{slug}/pages?lang=en");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		var arr = JsonDocument.Parse(body).RootElement;
		arr.ValueKind.Should().Be(JsonValueKind.Array);
	}

	[Fact]
	public async Task GetPublicPage_published_returns_200()
	{
		var (slug, apiKey) = await CreateActiveSiteAsync();

		// Get siteId to create a page
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var sitesResponse = await Client.GetAsync("/api/sites");
		var sitesBody = JsonDocument.Parse(await sitesResponse.Content.ReadAsStringAsync());
		var siteItem = sitesBody.RootElement.GetProperty("items").EnumerateArray()
			.FirstOrDefault(s => s.GetProperty("slug").GetString() == slug);
		var siteId = siteItem.GetProperty("id").GetString()!;

		// Create and publish a page
		var pageSlug = "published-page";
		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = pageSlug, title = "Published Page", sortOrder = 1 }));
		var pageId = JsonDocument.Parse(await pageResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		await Client.PutAsync($"/api/sites/{siteId}/pages/{pageId}",
			JsonContent(new { slug = pageSlug, title = "Published Page", sortOrder = 1, isPublished = true }));

		// Now access via public API
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

		var response = await Client.GetAsync($"/api/public/{slug}/pages/{pageSlug}?lang=en");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("Published Page");
	}

	[Fact]
	public async Task GetPublicPage_unpublished_returns_404()
	{
		var (slug, apiKey) = await CreateActiveSiteAsync();

		// Get siteId
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);
		var sitesResponse = await Client.GetAsync("/api/sites");
		var sitesBody = JsonDocument.Parse(await sitesResponse.Content.ReadAsStringAsync());
		var siteItem = sitesBody.RootElement.GetProperty("items").EnumerateArray()
			.FirstOrDefault(s => s.GetProperty("slug").GetString() == slug);
		var siteId = siteItem.GetProperty("id").GetString()!;

		// Create an unpublished page (default IsPublished = false)
		var pageSlug = "unpublished-page";
		await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = pageSlug, title = "Unpublished Page", sortOrder = 2 }));

		// Access via public API
		Client.DefaultRequestHeaders.Remove("Authorization");
		Client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

		var response = await Client.GetAsync($"/api/public/{slug}/pages/{pageSlug}?lang=en");

		response.StatusCode.Should().Be(HttpStatusCode.NotFound);
	}
}
