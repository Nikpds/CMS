using CMS.Application.Features.ContentBlocks.Commands.BulkUpsertContentBlocks;
using CMS.Application.Features.ContentBlocks.Commands.DeleteContentBlock;
using CMS.Application.Features.ContentBlocks.Queries.GetContentBlocks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Endpoints;

public static class ContentBlockEndpoints
{
	public static IEndpointRouteBuilder MapContentBlockEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/sections/{sectionId:guid}/content").WithTags("ContentBlocks").RequireAuthorization();

		group.MapGet("/{languageCode}", GetContentBlocks);
		group.MapPut("/{languageCode}", BulkUpsertContentBlocks);
		group.MapDelete("/{id:guid}", DeleteContentBlock);

		return app;
	}

	private static async Task<IResult> GetContentBlocks(Guid sectionId, string languageCode, ISender mediator)
	{
		var result = await mediator.Send(new GetContentBlocksQuery(sectionId, languageCode));
		return Results.Ok(result);
	}

	private static async Task<IResult> BulkUpsertContentBlocks(
		Guid sectionId,
		string languageCode,
		[FromBody] BulkUpsertBody body,
		ISender mediator)
	{
		var result = await mediator.Send(new BulkUpsertContentBlocksCommand(sectionId, languageCode, body.Blocks));
		return Results.Ok(result);
	}

	private static async Task<IResult> DeleteContentBlock(Guid sectionId, Guid id, ISender mediator)
	{
		await mediator.Send(new DeleteContentBlockCommand(id));
		return Results.NoContent();
	}

	private record BulkUpsertBody(List<ContentBlockUpsertItem> Blocks);
}
