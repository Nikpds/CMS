using CMS.Domain.Enums;

namespace CMS.Application.Features.ContentBlocks.DTOs;

public record ContentBlockDto(Guid Id, Guid SectionId, string Key, string LanguageCode, string? Value, ContentType ContentType, int SortOrder);
