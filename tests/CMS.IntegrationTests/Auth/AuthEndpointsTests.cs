using System.Net;
using FluentAssertions;

namespace CMS.IntegrationTests.Auth;

public class AuthEndpointsTests : IntegrationTestBase
{
	public AuthEndpointsTests(CmsWebApplicationFactory factory) : base(factory) { }

	[Fact]
	public async Task Login_with_valid_credentials_returns_200_and_token()
	{
		var response = await Client.PostAsync("/api/auth/login",
			JsonContent(new { email = "admin@cms.local", password = "Admin@123456" }));

		response.StatusCode.Should().Be(HttpStatusCode.OK);

		var body = await response.Content.ReadAsStringAsync();
		var json = System.Text.Json.JsonDocument.Parse(body);
		json.RootElement.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();
	}

	[Fact]
	public async Task Login_with_wrong_password_returns_403()
	{
		var response = await Client.PostAsync("/api/auth/login",
			JsonContent(new { email = "admin@cms.local", password = "WrongPassword!" }));

		response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
	}

	[Fact]
	public async Task Login_with_unknown_email_returns_404()
	{
		var response = await Client.PostAsync("/api/auth/login",
			JsonContent(new { email = "nobody@nowhere.com", password = "Whatever1!" }));

		response.StatusCode.Should().Be(HttpStatusCode.NotFound);
	}

	[Fact]
	public async Task Me_without_token_returns_401()
	{
		var response = await Client.GetAsync("/api/auth/me");

		response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task Me_with_valid_token_returns_200_with_user_email()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var response = await Client.GetAsync("/api/auth/me");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		var body = await response.Content.ReadAsStringAsync();
		body.Should().Contain("admin@cms.local");
	}

	[Fact]
	public async Task Logout_authenticated_returns_204()
	{
		var token = await LoginAsAdminAsync();
		SetBearerToken(token);

		var response = await Client.PostAsync("/api/auth/logout", null);

		response.StatusCode.Should().Be(HttpStatusCode.NoContent);
	}
}
