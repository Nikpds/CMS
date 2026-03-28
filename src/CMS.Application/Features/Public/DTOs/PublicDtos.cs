using CMS.Domain.Enums;

namespace CMS.Application.Features.Public.DTOs;

public record PublicContentBlockDto(string Key, string? Value, ContentType ContentType, int SortOrder);

public record PublicSectionDto(string Key, string Label, int SortOrder, IReadOnlyList<PublicContentBlockDto> Blocks);

public record PublicPageDto(Guid Id, string Slug, string Title, int SortOrder, IReadOnlyList<PublicSectionDto> Sections);

public record PublicSiteDto(string Name, string Slug, string DefaultLanguage, IReadOnlyList<string> Languages);
