using CMS.Application.Common;
using CMS.Application.Features.Sites.DTOs;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Queries.GetSites;

public class GetSitesQueryHandler : IRequestHandler<GetSitesQuery, PagedResult<SiteDto>>
{
	private readonly ISiteRepository _sites;

	public GetSitesQueryHandler(ISiteRepository sites)
	{
		_sites = sites;
	}

	public async Task<PagedResult<SiteDto>> Handle(GetSitesQuery request, CancellationToken cancellationToken)
	{
		var (items, total) = await _sites.GetPagedAsync(request.Search, request.Page, request.PageSize, cancellationToken);

		return new PagedResult<SiteDto>(
			items.Select(s => new SiteDto(s.Id, s.Name, s.Slug, s.DefaultLanguage, s.IsActive, s.ApiKey, s.CreatedAtUtc)).ToList(),
			total,
			request.Page,
			request.PageSize);
	}
}
