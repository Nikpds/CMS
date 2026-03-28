namespace CMS.Application.Features.Sections.DTOs;

public record SectionDto(Guid Id, Guid PageId, string Key, string Label, int SortOrder, DateTime CreatedAtUtc);
