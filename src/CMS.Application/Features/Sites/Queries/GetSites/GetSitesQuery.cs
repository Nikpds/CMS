using CMS.Application.Common;
using CMS.Application.Features.Sites.DTOs;
using MediatR;

namespace CMS.Application.Features.Sites.Queries.GetSites;

public record GetSitesQuery(string? Search, int Page = 1, int PageSize = 20)
	: IRequest<PagedResult<SiteDto>>;
