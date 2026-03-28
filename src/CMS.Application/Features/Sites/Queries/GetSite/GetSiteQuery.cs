using CMS.Application.Features.Sites.DTOs;
using MediatR;

namespace CMS.Application.Features.Sites.Queries.GetSite;

public record GetSiteQuery(Guid SiteId) : IRequest<SiteDto>;
