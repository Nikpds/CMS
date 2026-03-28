using CMS.Application.Common;
using CMS.Application.Features.Pages.DTOs;
using MediatR;

namespace CMS.Application.Features.Pages.Queries.GetPages;

public record GetPagesQuery(Guid SiteId, string? Search, int Page, int PageSize) : IRequest<PagedResult<PageDto>>;
