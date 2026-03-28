using CMS.Application.Features.Sections.Commands.CreateSection;
using CMS.Application.Features.Sections.Commands.DeleteSection;
using CMS.Application.Features.Sections.Commands.UpdateSection;
using CMS.Application.Features.Sections.Queries.GetSection;
using CMS.Application.Features.Sections.Queries.GetSections;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Endpoints;

public static class SectionEndpoints
{
	public static IEndpointRouteBuilder MapSectionEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/pages/{pageId:guid}/sections").WithTags("Sections").RequireAuthorization();

		group.MapGet("/", GetSections);
		group.MapGet("/{id:guid}", GetSection);
		group.MapPost("/", CreateSection);
		group.MapPut("/{id:guid}", UpdateSection);
		group.MapDelete("/{id:guid}", DeleteSection);

		return app;
	}

	private static async Task<IResult> GetSections(Guid pageId, ISender mediator)
	{
		var result = await mediator.Send(new GetSectionsQuery(pageId));
		return Results.Ok(result);
	}

	private static async Task<IResult> GetSection(Guid pageId, Guid id, ISender mediator)
	{
		var result = await mediator.Send(new GetSectionQuery(id));
		return Results.Ok(result);
	}

	private static async Task<IResult> CreateSection(
		Guid pageId,
		[FromBody] CreateSectionBody body,
		ISender mediator)
	{
		var result = await mediator.Send(new CreateSectionCommand(pageId, body.Key, body.Label, body.SortOrder));
		return Results.Created($"/api/pages/{pageId}/sections/{result.Id}", result);
	}

	private static async Task<IResult> UpdateSection(
		Guid pageId,
		Guid id,
		[FromBody] UpdateSectionBody body,
		ISender mediator)
	{
		var result = await mediator.Send(new UpdateSectionCommand(id, body.Label, body.SortOrder));
		return Results.Ok(result);
	}

	private static async Task<IResult> DeleteSection(Guid pageId, Guid id, ISender mediator)
	{
		await mediator.Send(new DeleteSectionCommand(id));
		return Results.NoContent();
	}

	private record CreateSectionBody(string Key, string Label, int SortOrder);
	private record UpdateSectionBody(string Label, int SortOrder);
}
