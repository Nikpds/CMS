using CMS.Application.Common;
using CMS.Application.Features.Media.DTOs;
using MediatR;

namespace CMS.Application.Features.Media.Queries.ListMedia;

public record ListMediaQuery(Guid SiteId, int Page = 1, int PageSize = 24)
	: IRequest<PagedResult<MediaAssetDto>>;
