namespace CMS.Application.Features.Pages.DTOs;

public record PageDto(Guid Id, Guid SiteId, string Slug, string Title, int SortOrder, bool IsPublished, DateTime CreatedAtUtc);
