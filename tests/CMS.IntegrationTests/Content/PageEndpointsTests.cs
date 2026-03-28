using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Content;

public class PageEndpointsTests : IntegrationTestBase
{
	public PageEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	[Fact]
	public async Task GetPages_without_auth_returns_401()
	{
		var response = await Client.GetAsync($"/api/sites/{Guid.NewGuid()}/pages");
		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task CreatePage_returns_201_and_page_in_get_list()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		// Create a site first
		var siteResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Test Site", slug = "test-site-pages-" + Guid.NewGuid().ToString("N")[..6], defaultLanguage = "en" }));
		siteResponse.StatusCode.Should().Be(HttpStatusCode.Created);
		var siteBody = await siteResponse.Content.ReadAsStringAsync();
		var siteId = JsonDocument.Parse(siteBody).RootElement.GetProperty("id").GetString()!;

		// Create a page
		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = "home", title = "Home Page", sortOrder = 1 }));
		pageResponse.StatusCode.Should().Be(HttpStatusCode.Created);

		var pageBody = await pageResponse.Content.ReadAsStringAsync();
		pageBody.Should().Contain("Home Page");

		// List pages
		var listResponse = await Client.GetAsync($"/api/sites/{siteId}/pages");
		listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
		var listBody = await listResponse.Content.ReadAsStringAsync();
		listBody.Should().Contain("Home Page");
	}

	[Fact]
	public async Task UpdatePage_returns_200_with_updated_data()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		// Create site
		var siteResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Update Site", slug = "update-site-" + Guid.NewGuid().ToString("N")[..6], defaultLanguage = "en" }));
		var siteId = JsonDocument.Parse(await siteResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		// Create page
		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = "about", title = "About", sortOrder = 1 }));
		var pageId = JsonDocument.Parse(await pageResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		// Update page
		var updateResponse = await Client.PutAsync($"/api/sites/{siteId}/pages/{pageId}",
			JsonContent(new { title = "About Us", slug = "about", sortOrder = 1, isPublished = true }));

		updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
		var updateBody = await updateResponse.Content.ReadAsStringAsync();
		updateBody.Should().Contain("About Us");
	}

	[Fact]
	public async Task DeletePage_returns_204()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		// Create site
		var siteResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Delete Site", slug = "del-site-" + Guid.NewGuid().ToString("N")[..6], defaultLanguage = "en" }));
		var siteId = JsonDocument.Parse(await siteResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		// Create page
		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = "to-delete", title = "To Delete", sortOrder = 1 }));
		var pageId = JsonDocument.Parse(await pageResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var deleteResponse = await Client.DeleteAsync($"/api/sites/{siteId}/pages/{pageId}");
		deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
