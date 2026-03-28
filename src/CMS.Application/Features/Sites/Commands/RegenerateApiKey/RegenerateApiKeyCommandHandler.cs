using System.Security.Cryptography;
using CMS.Application.Features.Sites.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.RegenerateApiKey;

public class RegenerateApiKeyCommandHandler : IRequestHandler<RegenerateApiKeyCommand, SiteDto>
{
	private readonly ISiteRepository _sites;
	private readonly IUnitOfWork _uow;

	public RegenerateApiKeyCommandHandler(ISiteRepository sites, IUnitOfWork uow)
	{
		_sites = sites;
		_uow = uow;
	}

	public async Task<SiteDto> Handle(RegenerateApiKeyCommand request, CancellationToken cancellationToken)
	{
		var site = await _sites.GetByIdAsync(request.SiteId, cancellationToken)
			?? throw new NotFoundException("Site", request.SiteId);

		site.ApiKey = GenerateApiKey();

		_sites.Update(site);
		await _uow.SaveChangesAsync(cancellationToken);

		return new SiteDto(site.Id, site.Name, site.Slug, site.DefaultLanguage, site.IsActive, site.ApiKey, site.CreatedAtUtc);
	}

	private static string GenerateApiKey() =>
		Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
			.Replace("+", "-")
			.Replace("/", "_")
			.TrimEnd('=');
}
