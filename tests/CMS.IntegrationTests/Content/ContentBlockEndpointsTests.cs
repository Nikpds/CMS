using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Content;

public class ContentBlockEndpointsTests : IntegrationTestBase
{
	public ContentBlockEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	private async Task<string> CreateSectionAsync()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var siteSlug = "cb-site-" + Guid.NewGuid().ToString("N")[..6];
		var siteResponse = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "CB Site", slug = siteSlug, defaultLanguage = "en" }));
		var siteId = JsonDocument.Parse(await siteResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var pageResponse = await Client.PostAsync($"/api/sites/{siteId}/pages",
			JsonContent(new { slug = "cb-page", title = "CB Page", sortOrder = 1 }));
		var pageId = JsonDocument.Parse(await pageResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var sectionResponse = await Client.PostAsync($"/api/pages/{pageId}/sections",
			JsonContent(new { key = "content", label = "Content", sortOrder = 1 }));
		return JsonDocument.Parse(await sectionResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;
	}

	[Fact]
	public async Task BulkUpsert_returns_200_with_blocks()
	{
		var sectionId = await CreateSectionAsync();

		var response = await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "title", value = "Hello World", contentType = 0, sortOrder = 1 },
					new { key = "body", value = "Some text", contentType = 0, sortOrder = 2 },
				}
			}));

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("Hello World");
		body.Should().Contain("Some text");
	}

	[Fact]
	public async Task GetContentBlocks_returns_previously_upserted_blocks()
	{
		var sectionId = await CreateSectionAsync();

		await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "headline", value = "My Headline", contentType = 0, sortOrder = 1 },
				}
			}));

		var response = await Client.GetAsync($"/api/sections/{sectionId}/content/en");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("My Headline");
	}

	[Fact]
	public async Task BulkUpsert_update_values_are_reflected_in_get()
	{
		var sectionId = await CreateSectionAsync();

		await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "cta", value = "Click Here", contentType = 0, sortOrder = 1 },
				}
			}));

		// Update
		await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "cta", value = "Updated CTA", contentType = 0, sortOrder = 1 },
				}
			}));

		var response = await Client.GetAsync($"/api/sections/{sectionId}/content/en");
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("Updated CTA");
		body.Should().NotContain("Click Here");
	}

	[Fact]
	public async Task BulkUpsert_with_fewer_blocks_removes_excess_blocks()
	{
		var sectionId = await CreateSectionAsync();

		// Upsert 2 blocks
		await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "block1", value = "Block One", contentType = 0, sortOrder = 1 },
					new { key = "block2", value = "Block Two", contentType = 0, sortOrder = 2 },
				}
			}));

		// Upsert only 1 block (block2 should be removed)
		await Client.PutAsync($"/api/sections/{sectionId}/content/en",
			JsonContent(new
			{
				blocks = new[]
				{
					new { key = "block1", value = "Block One", contentType = 0, sortOrder = 1 },
				}
			}));

		var response = await Client.GetAsync($"/api/sections/{sectionId}/content/en");
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("block1");
		body.Should().NotContain("block2");
	}
}
