using CMS.Application.Features.Public.DTOs;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicSite;

public record GetPublicSiteQuery(string SiteSlug) : IRequest<PublicSiteDto>;
