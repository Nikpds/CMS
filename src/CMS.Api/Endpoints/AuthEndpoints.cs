using CMS.Application.Features.Auth.Commands.Login;
using CMS.Application.Features.Auth.Commands.Logout;
using CMS.Application.Features.Auth.Commands.Refresh;
using CMS.Application.Features.Auth.Queries.GetCurrentUser;
using CMS.Application.Settings;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace CMS.Api.Endpoints;

public static class AuthEndpoints
{
	private const string CookieName = "refreshToken";

	public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/auth").WithTags("Auth");

		group.MapPost("/login", Login).AllowAnonymous();
		group.MapPost("/refresh", Refresh).AllowAnonymous();
		group.MapPost("/logout", Logout).RequireAuthorization();
		group.MapGet("/me", Me).RequireAuthorization();

		return app;
	}

	private static async Task<IResult> Login(
		[FromBody] LoginCommand command,
		ISender mediator,
		HttpContext ctx,
		IOptions<JwtSettings> jwtSettings)
	{
		var result = await mediator.Send(command);

		SetRefreshCookie(ctx, result.RawRefreshToken, jwtSettings.Value.RefreshTokenExpiryDays);

		return Results.Ok(new { result.AccessToken, result.User });
	}

	private static async Task<IResult> Refresh(
		ISender mediator,
		HttpContext ctx,
		IOptions<JwtSettings> jwtSettings)
	{
		var rawToken = ctx.Request.Cookies[CookieName];
		if (string.IsNullOrEmpty(rawToken))
			return Results.Forbid();

		var result = await mediator.Send(new RefreshCommand(rawToken));
		SetRefreshCookie(ctx, result.RawRefreshToken, jwtSettings.Value.RefreshTokenExpiryDays);

		return Results.Ok(new { result.AccessToken, result.User });
	}

	private static async Task<IResult> Logout(
		ISender mediator,
		HttpContext ctx)
	{
		var userId = GetUserId(ctx);
		if (userId is null) return Results.Forbid();

		await mediator.Send(new LogoutCommand(userId.Value));

		ctx.Response.Cookies.Delete(CookieName);
		return Results.NoContent();
	}

	private static async Task<IResult> Me(ISender mediator, HttpContext ctx)
	{
		var userId = GetUserId(ctx);
		if (userId is null) return Results.Forbid();

		var user = await mediator.Send(new GetCurrentUserQuery(userId.Value));
		return Results.Ok(user);
	}

	private static Guid? GetUserId(HttpContext ctx)
	{
		var claim = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
		return Guid.TryParse(claim, out var id) ? id : null;
	}

	private static void SetRefreshCookie(HttpContext ctx, string token, int expiryDays)
	{
		ctx.Response.Cookies.Append(CookieName, token, new CookieOptions
		{
			HttpOnly = true,
			Secure = true,
			SameSite = SameSiteMode.Strict,
			Expires = DateTimeOffset.UtcNow.AddDays(expiryDays),
		});
	}
}
