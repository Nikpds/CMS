using CMS.Application.Features.Users.Commands.CreateUser;
using CMS.Application.Features.Users.Commands.DeactivateUser;
using CMS.Application.Features.Users.Commands.UpdateUser;
using CMS.Application.Features.Users.Queries.GetUser;
using CMS.Application.Features.Users.Queries.GetUsers;
using CMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CMS.Api.Endpoints;

public static class UserEndpoints
{
	public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/users").WithTags("Users").RequireAuthorization();

		group.MapGet("/", GetUsers);
		group.MapGet("/{id:guid}", GetUser);
		group.MapPost("/", CreateUser);
		group.MapPut("/{id:guid}", UpdateUser);
		group.MapDelete("/{id:guid}", DeactivateUser);

		return app;
	}

	private static async Task<IResult> GetUsers(
		ISender mediator,
		HttpContext ctx,
		[FromQuery] string? search,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20)
	{
		if (!IsSuperAdmin(ctx)) return Results.Forbid();
		var result = await mediator.Send(new GetUsersQuery(search, page, pageSize));
		return Results.Ok(result);
	}

	private static async Task<IResult> GetUser(Guid id, ISender mediator, HttpContext ctx)
	{
		if (!IsSuperAdmin(ctx)) return Results.Forbid();
		var user = await mediator.Send(new GetUserQuery(id));
		return Results.Ok(user);
	}

	private static async Task<IResult> CreateUser(
		[FromBody] CreateUserCommand command,
		ISender mediator,
		HttpContext ctx)
	{
		if (!IsSuperAdmin(ctx)) return Results.Forbid();
		var user = await mediator.Send(command);
		return Results.Created($"/api/users/{user.Id}", user);
	}

	private static async Task<IResult> UpdateUser(
		Guid id,
		[FromBody] UpdateUserBody body,
		ISender mediator,
		HttpContext ctx)
	{
		if (!IsSuperAdmin(ctx)) return Results.Forbid();
		var user = await mediator.Send(new UpdateUserCommand(id, body.DisplayName, body.Role));
		return Results.Ok(user);
	}

	private static async Task<IResult> DeactivateUser(Guid id, ISender mediator, HttpContext ctx)
	{
		if (!IsSuperAdmin(ctx)) return Results.Forbid();
		await mediator.Send(new DeactivateUserCommand(id));
		return Results.NoContent();
	}

	private static bool IsSuperAdmin(HttpContext ctx) =>
		ctx.User.FindFirstValue(ClaimTypes.Role) == Role.SuperAdmin.ToString();

	private record UpdateUserBody(string DisplayName, Role Role);
}
