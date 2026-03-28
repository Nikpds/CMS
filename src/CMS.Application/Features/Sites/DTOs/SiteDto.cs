namespace CMS.Application.Features.Sites.DTOs;

public record SiteDto(
	Guid Id,
	string Name,
	string Slug,
	string DefaultLanguage,
	bool IsActive,
	string ApiKey,
	DateTime CreatedAtUtc
);
