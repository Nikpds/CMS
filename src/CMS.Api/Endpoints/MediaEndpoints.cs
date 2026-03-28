using CMS.Application.Features.Media.Commands.DeleteMedia;
using CMS.Application.Features.Media.Commands.UploadMedia;
using CMS.Application.Features.Media.Queries.GetMedia;
using CMS.Application.Features.Media.Queries.ListMedia;
using CMS.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CMS.Api.Endpoints;

public static class MediaEndpoints
{
	public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/media").WithTags("Media").RequireAuthorization();

		group.MapGet("/", ListMedia);
		group.MapGet("/{id:guid}/file", GetMediaFile).AllowAnonymous();
		group.MapPost("/", UploadMedia).DisableAntiforgery();
		group.MapDelete("/{id:guid}", DeleteMedia);

		return app;
	}

	private static async Task<IResult> ListMedia(
		ISender mediator,
		[FromQuery] Guid siteId,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 24)
	{
		var result = await mediator.Send(new ListMediaQuery(siteId, page, pageSize));
		return Results.Ok(result);
	}

	private static async Task<IResult> GetMediaFile(Guid id, ISender mediator)
	{
		var (data, mimeType, fileName) = await mediator.Send(new GetMediaQuery(id));
		return Results.File(data, mimeType, fileName);
	}

	private static async Task<IResult> UploadMedia(
		IFormFile file,
		[FromForm] Guid siteId,
		[FromForm] string? altText,
		ISender mediator,
		HttpContext ctx)
	{
		var userId = GetUserId(ctx);
		if (userId is null) return Results.Forbid();

		using var ms = new MemoryStream();
		await file.CopyToAsync(ms);

		var command = new UploadMediaCommand(
			siteId,
			userId.Value,
			file.FileName,
			file.ContentType,
			ms.ToArray(),
			altText);

		var asset = await mediator.Send(command);
		return Results.Created($"/api/media/{asset.Id}/file", asset);
	}

	private static async Task<IResult> DeleteMedia(Guid id, ISender mediator)
	{
		await mediator.Send(new DeleteMediaCommand(id));
		return Results.NoContent();
	}

	private static Guid? GetUserId(HttpContext ctx)
	{
		var claim = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
		return Guid.TryParse(claim, out var id) ? id : null;
	}
}
