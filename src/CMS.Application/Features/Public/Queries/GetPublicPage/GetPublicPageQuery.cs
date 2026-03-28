using CMS.Application.Features.Public.DTOs;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicPage;

public record GetPublicPageQuery(string SiteSlug, string PageSlug, string LanguageCode) : IRequest<PublicPageDto>;
