using CMS.Application.Common;
using CMS.Application.Features.Media.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Media.Queries.ListMedia;

public class ListMediaQueryHandler : IRequestHandler<ListMediaQuery, PagedResult<MediaAssetDto>>
{
	private readonly IRepository<MediaAsset> _mediaRepo;

	public ListMediaQueryHandler(IRepository<MediaAsset> mediaRepo)
	{
		_mediaRepo = mediaRepo;
	}

	public async Task<PagedResult<MediaAssetDto>> Handle(ListMediaQuery request, CancellationToken cancellationToken)
	{
		var all = await _mediaRepo.GetAllAsync(cancellationToken);
		var forSite = all.Where(m => m.SiteId == request.SiteId).OrderByDescending(m => m.CreatedAtUtc).ToList();
		var total = forSite.Count;
		var items = forSite
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.Select(m => new MediaAssetDto(m.Id, m.SiteId, m.FileName, m.MimeType, m.FileSizeBytes, m.AltText, m.CreatedAtUtc))
			.ToList();

		return new PagedResult<MediaAssetDto>(items, total, request.Page, request.PageSize);
	}
}
