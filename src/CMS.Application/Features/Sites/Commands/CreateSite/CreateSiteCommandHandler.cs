using System.Security.Cryptography;
using CMS.Application.Features.Sites.DTOs;
using CMS.Domain.Entities;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.CreateSite;

public class CreateSiteCommandHandler : IRequestHandler<CreateSiteCommand, SiteDto>
{
	private readonly ISiteRepository _sites;
	private readonly IUnitOfWork _uow;

	public CreateSiteCommandHandler(ISiteRepository sites, IUnitOfWork uow)
	{
		_sites = sites;
		_uow = uow;
	}

	public async Task<SiteDto> Handle(CreateSiteCommand request, CancellationToken cancellationToken)
	{
		if (await _sites.SlugExistsAsync(request.Slug, cancellationToken))
			throw new ConflictException($"A site with slug '{request.Slug}' already exists.");

		var site = new Site
		{
			Name = request.Name,
			Slug = request.Slug,
			DefaultLanguage = request.DefaultLanguage,
			ApiKey = GenerateApiKey(),
		};

		await _sites.AddAsync(site, cancellationToken);
		await _uow.SaveChangesAsync(cancellationToken);

		return new SiteDto(site.Id, site.Name, site.Slug, site.DefaultLanguage, site.IsActive, site.ApiKey, site.CreatedAtUtc);
	}

	private static string GenerateApiKey() =>
		Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
			.Replace("+", "-")
			.Replace("/", "_")
			.TrimEnd('=');
}
