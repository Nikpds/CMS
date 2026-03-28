using CMS.Application.Features.Pages.Commands.CreatePage;
using CMS.Application.Features.Pages.Commands.DeletePage;
using CMS.Application.Features.Pages.Commands.UpdatePage;
using CMS.Application.Features.Pages.Queries.GetPage;
using CMS.Application.Features.Pages.Queries.GetPages;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Endpoints;

public static class PageEndpoints
{
	public static IEndpointRouteBuilder MapPageEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/sites/{siteId:guid}/pages").WithTags("Pages").RequireAuthorization();

		group.MapGet("/", GetPages);
		group.MapGet("/{id:guid}", GetPage);
		group.MapPost("/", CreatePage);
		group.MapPut("/{id:guid}", UpdatePage);
		group.MapDelete("/{id:guid}", DeletePage);

		return app;
	}

	private static async Task<IResult> GetPages(
		Guid siteId,
		ISender mediator,
		[FromQuery] string? search,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20)
	{
		var result = await mediator.Send(new GetPagesQuery(siteId, search, page, pageSize));
		return Results.Ok(result);
	}

	private static async Task<IResult> GetPage(Guid siteId, Guid id, ISender mediator)
	{
		var result = await mediator.Send(new GetPageQuery(id));
		return Results.Ok(result);
	}

	private static async Task<IResult> CreatePage(
		Guid siteId,
		[FromBody] CreatePageBody body,
		ISender mediator)
	{
		var result = await mediator.Send(new CreatePageCommand(siteId, body.Slug, body.Title, body.SortOrder));
		return Results.Created($"/api/sites/{siteId}/pages/{result.Id}", result);
	}

	private static async Task<IResult> UpdatePage(
		Guid siteId,
		Guid id,
		[FromBody] UpdatePageBody body,
		ISender mediator)
	{
		var result = await mediator.Send(new UpdatePageCommand(id, body.Title, body.Slug, body.SortOrder, body.IsPublished));
		return Results.Ok(result);
	}

	private static async Task<IResult> DeletePage(Guid siteId, Guid id, ISender mediator)
	{
		await mediator.Send(new DeletePageCommand(id));
		return Results.NoContent();
	}

	private record CreatePageBody(string Slug, string Title, int SortOrder);
	private record UpdatePageBody(string Title, string Slug, int SortOrder, bool IsPublished);
}
