using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Content;

public class SectionEndpointsTests : IntegrationTestBase
{
	public SectionEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	private async Task<(string siteId, string pageId)> CreateSiteAndPageAsync()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var siteSlug = "sections-site-" + Guid.NewGuid().ToString("N")[..6];
		var siteResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Sections Site", slug = siteSlug, defaultLanguage = "en" }));
		var siteId = JsonDocument.Parse(await siteResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = "page-for-sections", title = "Page", sortOrder = 1 }));
		var pageId = JsonDocument.Parse(await pageResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		return (siteId, pageId);
	}

	[Fact]
	public async Task CreateSection_returns_201()
	{
		var (_, pageId) = await CreateSiteAndPageAsync();

		var response = await Client.PostAsync($"/api/pages/{pageId}/sections",
			JsonContent(new { key = "hero", label = "Hero Section", sortOrder = 1 }));

		response.StatusCode.Should().Be(HttpStatusCode.Created);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("hero");
	}

	[Fact]
	public async Task GetSections_returns_200_with_list()
	{
		var (_, pageId) = await CreateSiteAndPageAsync();

		// Create a section first
		await Client.PostAsync($"/api/pages/{pageId}/sections",
			JsonContent(new { key = "footer", label = "Footer", sortOrder = 1 }));

		var response = await Client.GetAsync($"/api/pages/{pageId}/sections");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("footer");
	}

	[Fact]
	public async Task DeleteSection_returns_204()
	{
		var (_, pageId) = await CreateSiteAndPageAsync();

		var createResponse = await Client.PostAsync($"/api/pages/{pageId}/sections",
			JsonContent(new { key = "to-del", label = "To Delete", sortOrder = 1 }));
		var sectionId = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var deleteResponse = await Client.DeleteAsync($"/api/pages/{pageId}/sections/{sectionId}");
		deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
