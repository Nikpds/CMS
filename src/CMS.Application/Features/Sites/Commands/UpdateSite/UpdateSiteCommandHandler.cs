using CMS.Application.Features.Sites.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.UpdateSite;

public class UpdateSiteCommandHandler : IRequestHandler<UpdateSiteCommand, SiteDto>
{
	private readonly ISiteRepository _sites;
	private readonly IUnitOfWork _uow;

	public UpdateSiteCommandHandler(ISiteRepository sites, IUnitOfWork uow)
	{
		_sites = sites;
		_uow = uow;
	}

	public async Task<SiteDto> Handle(UpdateSiteCommand request, CancellationToken cancellationToken)
	{
		var site = await _sites.GetByIdAsync(request.SiteId, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteId);

		site.Name = request.Name;
		site.DefaultLanguage = request.DefaultLanguage;
		site.IsActive = request.IsActive;

		_sites.Update(site);
		await _uow.SaveChangesAsync(cancellationToken);

		return new SiteDto(site.Id, site.Name, site.Slug, site.DefaultLanguage, site.IsActive, site.ApiKey, site.CreatedAtUtc);
	}
}
