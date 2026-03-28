using CMS.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace CMS.Api.Middleware;

public class ExceptionMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<ExceptionMiddleware> _logger;

	public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (Exception ex)
		{
			await HandleExceptionAsync(context, ex);
		}
	}

	private async Task HandleExceptionAsync(HttpContext context, Exception exception)
	{
		HttpStatusCode status;
		string title;
		IReadOnlyDictionary<string, string[]>? errors = null;

		switch (exception)
		{
			case ValidationException vex:
				status = HttpStatusCode.UnprocessableEntity;
				title = "Validation failed.";
				errors = vex.Errors;
				break;
			case ConflictException:
				status = HttpStatusCode.Conflict;
				title = exception.Message;
				break;
			case NotFoundException:
				status = HttpStatusCode.NotFound;
				title = exception.Message;
				break;
			case ForbiddenException:
				status = HttpStatusCode.Forbidden;
				title = exception.Message;
				break;
			case DomainException:
				status = HttpStatusCode.BadRequest;
				title = exception.Message;
				break;
			default:
				status = HttpStatusCode.InternalServerError;
				title = "An unexpected error occurred.";
				_logger.LogError(exception, "Unhandled exception");
				break;
		}

		context.Response.StatusCode = (int)status;
		context.Response.ContentType = "application/problem+json";

		var problem = new
		{
			type = $"https://httpstatuses.com/{(int)status}",
			title,
			status = (int)status,
			errors,
		};

		var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
		});

		await context.Response.WriteAsync(json);
	}
}
