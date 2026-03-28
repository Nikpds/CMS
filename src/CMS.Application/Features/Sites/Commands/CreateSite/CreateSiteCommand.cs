using CMS.Application.Features.Sites.DTOs;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.CreateSite;

public record CreateSiteCommand(
	string Name,
	string Slug,
	string DefaultLanguage
) : IRequest<SiteDto>;
