using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Media;

public class MediaEndpointsTests : IntegrationTestBase
{
	public MediaEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	private async Task<string> CreateSiteAsync()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);
		var slug = "media-site-" + Guid.NewGuid().ToString("N")[..6];
		var response = await Client.PostAsync("/api/sites",
			JsonContent(new { name = "Media Site", slug, defaultLanguage = "en" }));
		return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;
	}

	private static MultipartFormDataContent BuildUploadContent(byte[] fileBytes, string fileName, string mimeType, string siteId)
	{
		var content = new MultipartFormDataContent();
		var fileContent = new ByteArrayContent(fileBytes);
		fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(mimeType);
		content.Add(fileContent, "file", fileName);
		content.Add(new StringContent(siteId), "siteId");
		return content;
	}

	[Fact]
	public async Task ListMedia_without_auth_returns_401()
	{
		var response = await Client.GetAsync($"/api/media?siteId={Guid.NewGuid()}");
		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task UploadMedia_valid_image_returns_201_with_asset()
	{
		var siteId = await CreateSiteAsync();

		var content = BuildUploadContent(new byte[100], "test.jpg", "image/jpeg", siteId);
		var response = await Client.PostAsync("/api/media", content);

		response.StatusCode.Should().Be(HttpStatusCode.Created);
		var body = await response.Content.ReadAsStringAsync();
		var json = JsonDocument.Parse(body);
		json.RootElement.TryGetProperty("id", out _).Should().BeTrue();
		json.RootElement.GetProperty("mimeType").GetString().Should().Be("image/jpeg");
	}

	[Fact]
	public async Task UploadMedia_oversized_file_returns_409()
	{
		var siteId = await CreateSiteAsync();

		var oversized = new byte[6 * 1024 * 1024]; // 6 MB
		var content = BuildUploadContent(oversized, "big.jpg", "image/jpeg", siteId);
		var response = await Client.PostAsync("/api/media", content);

		response.StatusCode.Should().Be(HttpStatusCode.Conflict);
	}

	[Fact]
	public async Task UploadMedia_disallowed_mime_type_returns_422()
	{
		var siteId = await CreateSiteAsync();

		var content = BuildUploadContent(new byte[100], "malware.exe", "application/x-msdownload", siteId);
		var response = await Client.PostAsync("/api/media", content);

		response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
	}

	[Fact]
	public async Task ListMedia_with_siteId_returns_200_paged()
	{
		var siteId = await CreateSiteAsync();

		var response = await Client.GetAsync($"/api/media?siteId={siteId}");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		var json = JsonDocument.Parse(body);
		json.RootElement.TryGetProperty("items", out _).Should().BeTrue();
	}

	[Fact]
	public async Task DeleteMedia_returns_204()
	{
		var siteId = await CreateSiteAsync();

		var uploadContent = BuildUploadContent(new byte[100], "todelete.jpg", "image/jpeg", siteId);
		var uploadResponse = await Client.PostAsync("/api/media", uploadContent);
		uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

		var assetId = JsonDocument.Parse(await uploadResponse.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetString()!;

		var deleteResponse = await Client.DeleteAsync($"/api/media/{assetId}");
		deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
