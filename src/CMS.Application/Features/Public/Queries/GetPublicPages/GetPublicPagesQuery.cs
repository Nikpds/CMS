using CMS.Application.Features.Public.DTOs;
using MediatR;

namespace CMS.Application.Features.Public.Queries.GetPublicPages;

public record GetPublicPagesQuery(string SiteSlug, string LanguageCode) : IRequest<List<PublicPageDto>>;
