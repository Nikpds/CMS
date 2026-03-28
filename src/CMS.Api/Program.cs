using CMS.Api;
using CMS.Api.Endpoints;
using CMS.Api.Middleware;
using CMS.Api.Settings;
using CMS.Application;
using CMS.Application.Settings;
using CMS.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Json.Serialization;
var builder = WebApplication.CreateBuilder(args);

// ── Settings ─────────────────────────────────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
	?? throw new InvalidOperationException("JWT settings are not configured.");
var corsSettings = builder.Configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>()
	?? new CorsSettings { AllowedOrigins = [] };

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection(CorsSettings.SectionName));
builder.Services.Configure<MediaSettings>(builder.Configuration.GetSection(MediaSettings.SectionName));

// ── JSON ─────────────────────────────────────────────────────────────────────
builder.Services.ConfigureHttpJsonOptions(options =>
	options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── Infrastructure ───────────────────────────────────────────────────────────
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// ── Authentication ───────────────────────────────────────────────────────────
builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = jwtSettings.Issuer,
			ValidAudience = jwtSettings.Audience,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
			ClockSkew = TimeSpan.Zero,
		};
	});

builder.Services.AddAuthorization();

// ── CORS ─────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
	{
		policy.WithOrigins(corsSettings.AllowedOrigins)
			.AllowAnyHeader()
			.AllowAnyMethod()
			.AllowCredentials(); // Required for httpOnly refresh-token cookie
	});
});

// ── OpenAPI ───────────────────────────────────────────────────────────────────
builder.Services.AddOpenApi(options =>
{
	options.AddDocumentTransformer((document, _, _) =>
	{
		document.Info.Title = "Headless CMS API";
		document.Info.Version = "v1";
		document.Info.Description = "Multi-tenant headless CMS — admin and public APIs.";
		return Task.CompletedTask;
	});
});

var app = builder.Build();

// ── Seeding ───────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
	await DataSeeder.SeedAsync(app.Services);

// ── Middleware ────────────────────────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api/public"), branch =>
	branch.UseMiddleware<ApiKeyMiddleware>());
app.UseAuthentication();
app.UseAuthorization();

// ── OpenAPI / Scalar UI ───────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.MapScalarApiReference();
}

// ── Endpoints ─────────────────────────────────────────────────────────────────
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
	.WithTags("Health")
	.AllowAnonymous();

app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapSiteEndpoints();
app.MapMediaEndpoints();
app.MapPageEndpoints();
app.MapSectionEndpoints();
app.MapContentBlockEndpoints();
app.MapPublicEndpoints();

app.Run();

// Expose for WebApplicationFactory in integration tests
public partial class Program { }
