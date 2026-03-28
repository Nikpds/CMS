using CMS.Application.Features.Sites.Commands.AssignUserToSite;
using CMS.Application.Features.Sites.Commands.CreateSite;
using CMS.Application.Features.Sites.Commands.DeleteSite;
using CMS.Application.Features.Sites.Commands.RegenerateApiKey;
using CMS.Application.Features.Sites.Commands.RemoveUserFromSite;
using CMS.Application.Features.Sites.Commands.UpdateSite;
using CMS.Application.Features.Sites.Queries.GetSite;
using CMS.Application.Features.Sites.Queries.GetSites;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Endpoints;

public static class SiteEndpoints
{
	public static IEndpointRouteBuilder MapSiteEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/sites").WithTags("Sites").RequireAuthorization();

		group.MapGet("/", GetSites);
		group.MapGet("/{id:guid}", GetSite);
		group.MapPost("/", CreateSite);
		group.MapPut("/{id:guid}", UpdateSite);
		group.MapDelete("/{id:guid}", DeleteSite);
		group.MapPost("/{id:guid}/regenerate-api-key", RegenerateApiKey);
		group.MapPost("/{id:guid}/users/{userId:guid}", AssignUser);
		group.MapDelete("/{id:guid}/users/{userId:guid}", RemoveUser);

		return app;
	}

	private static async Task<IResult> GetSites(
		ISender mediator,
		[FromQuery] string? search,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20)
	{
		var result = await mediator.Send(new GetSitesQuery(search, page, pageSize));
		return Results.Ok(result);
	}

	private static async Task<IResult> GetSite(Guid id, ISender mediator)
	{
		var site = await mediator.Send(new GetSiteQuery(id));
		return Results.Ok(site);
	}

	private static async Task<IResult> CreateSite(
		[FromBody] CreateSiteCommand command,
		ISender mediator)
	{
		var site = await mediator.Send(command);
		return Results.Created($"/api/sites/{site.Id}", site);
	}

	private static async Task<IResult> UpdateSite(
		Guid id,
		[FromBody] UpdateSiteBody body,
		ISender mediator)
	{
		var site = await mediator.Send(new UpdateSiteCommand(id, body.Name, body.DefaultLanguage, body.IsActive));
		return Results.Ok(site);
	}

	private static async Task<IResult> DeleteSite(Guid id, ISender mediator)
	{
		await mediator.Send(new DeleteSiteCommand(id));
		return Results.NoContent();
	}

	private static async Task<IResult> RegenerateApiKey(Guid id, ISender mediator)
	{
		var site = await mediator.Send(new RegenerateApiKeyCommand(id));
		return Results.Ok(site);
	}

	private static async Task<IResult> AssignUser(Guid id, Guid userId, ISender mediator)
	{
		await mediator.Send(new AssignUserToSiteCommand(id, userId));
		return Results.NoContent();
	}

	private static async Task<IResult> RemoveUser(Guid id, Guid userId, ISender mediator)
	{
		await mediator.Send(new RemoveUserFromSiteCommand(id, userId));
		return Results.NoContent();
	}

	private record UpdateSiteBody(string Name, string DefaultLanguage, bool IsActive);
}
