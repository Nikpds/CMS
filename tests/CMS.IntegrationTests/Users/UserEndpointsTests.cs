using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace CMS.IntegrationTests.Users;

public class UserEndpointsTests : IntegrationTestBase
{
	public UserEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	[Fact]
	public async Task GetUsers_without_auth_returns_401()
	{
		var response = await Client.GetAsync("/api/users");
		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task GetUsers_with_SuperAdmin_returns_200_paged_result()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var response = await Client.GetAsync("/api/users");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		var json = JsonDocument.Parse(body);
		json.RootElement.TryGetProperty("items", out _).Should().BeTrue();
		json.RootElement.TryGetProperty("totalCount", out _).Should().BeTrue();
	}

	[Fact]
	public async Task CreateUser_with_SuperAdmin_returns_201_with_user()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var response = await Client.PostAsync("/api/users",
			JsonContent(new
			{
				email = "newuser@cms.local",
				password = "Password@123",
				displayName = "New User",
				role = 1, // SiteAdmin
			}));

		response.StatusCode.Should().Be(HttpStatusCode.Created);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("newuser@cms.local");
	}

	[Fact]
	public async Task CreateUser_duplicate_email_returns_409()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var payload = JsonContent(new
		{
			email = "duplicate@cms.local",
			password = "Password@123",
			displayName = "Dup User",
			role = 1,
		});

		await Client.PostAsync("/api/users", payload);

		// Second attempt with same email
		var response = await Client.PostAsync("/api/users",
			JsonContent(new
			{
				email = "duplicate@cms.local",
				password = "Password@123",
				displayName = "Dup User 2",
				role = 1,
			}));

		response.StatusCode.Should().Be(HttpStatusCode.Conflict);
	}

	[Fact]
	public async Task DeactivateUser_returns_204()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		// Create a user to deactivate
		var createResponse = await Client.PostAsync("/api/users",
			JsonContent(new
			{
				email = "todeactivate@cms.local",
				password = "Password@123",
				displayName = "To Deactivate",
				role = 1,
			}));
		createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

		var body = await createResponse.Content.ReadAsStringAsync();
		var json = JsonDocument.Parse(body);
		var userId = json.RootElement.GetProperty("id").GetString();

		var deleteResponse = await Client.DeleteAsync($"/api/users/{userId}");
		deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
