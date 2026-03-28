using CMS.Domain.Interfaces;
using System.Text.Json;

namespace CMS.Api.Middleware;

public class ApiKeyMiddleware
{
	private readonly RequestDelegate _next;
	private readonly IServiceScopeFactory _scopeFactory;

	public ApiKeyMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
	{
		_next = next;
		_scopeFactory = scopeFactory;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		if (!context.Request.Headers.TryGetValue("X-Api-Key", out var apiKeyValues) || string.IsNullOrWhiteSpace(apiKeyValues))
		{
			await WriteErrorAsync(context, 401, "Missing or empty X-Api-Key header.");
			return;
		}

		var apiKey = apiKeyValues.ToString();

		using var scope = _scopeFactory.CreateScope();
		var siteRepo = scope.ServiceProvider.GetRequiredService<ISiteRepository>();

		var site = await siteRepo.GetByApiKeyAsync(apiKey, context.RequestAborted);

		if (site is null)
		{
			await WriteErrorAsync(context, 401, "Invalid API key.");
			return;
		}

		if (!site.IsActive)
		{
			await WriteErrorAsync(context, 403, "The site associated with this API key is inactive.");
			return;
		}

		context.Items["SiteId"] = site.Id;

		await _next(context);
	}

	private static async Task WriteErrorAsync(HttpContext context, int statusCode, string title)
	{
		context.Response.StatusCode = statusCode;
		context.Response.ContentType = "application/problem+json";

		var problem = new
		{
			type = $"https://httpstatuses.com/{statusCode}",
			title,
			status = statusCode,
		};

		var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		});

		await context.Response.WriteAsync(json);
	}
}
