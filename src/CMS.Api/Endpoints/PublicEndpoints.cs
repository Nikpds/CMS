using CMS.Application.Features.Public.Queries.GetPublicPage;
using CMS.Application.Features.Public.Queries.GetPublicPages;
using CMS.Application.Features.Public.Queries.GetPublicSite;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Endpoints;

public static class PublicEndpoints
{
	public static IEndpointRouteBuilder MapPublicEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/public/{siteSlug}").WithTags("Public").AllowAnonymous();

		group.MapGet("/", GetPublicSite);
		group.MapGet("/pages", GetPublicPages);
		group.MapGet("/pages/{pageSlug}", GetPublicPage);

		return app;
	}

	private static async Task<IResult> GetPublicSite(
		string siteSlug,
		ISender mediator,
		HttpContext context)
	{
		var result = await mediator.Send(new GetPublicSiteQuery(siteSlug));
		context.Response.Headers.CacheControl = "public, max-age=300";
		return Results.Ok(result);
	}

	private static async Task<IResult> GetPublicPages(
		string siteSlug,
		ISender mediator,
		HttpContext context,
		[FromQuery] string lang = "en")
	{
		var result = await mediator.Send(new GetPublicPagesQuery(siteSlug, lang));
		context.Response.Headers.CacheControl = "public, max-age=300";
		return Results.Ok(result);
	}

	private static async Task<IResult> GetPublicPage(
		string siteSlug,
		string pageSlug,
		ISender mediator,
		HttpContext context,
		[FromQuery] string lang = "en")
	{
		var result = await mediator.Send(new GetPublicPageQuery(siteSlug, pageSlug, lang));
		context.Response.Headers.CacheControl = "public, max-age=300";
		return Results.Ok(result);
	}
}
