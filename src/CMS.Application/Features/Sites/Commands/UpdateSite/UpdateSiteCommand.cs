using CMS.Application.Features.Sites.DTOs;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.UpdateSite;

public record UpdateSiteCommand(Guid SiteId, string Name, string DefaultLanguage, bool IsActive) : IRequest<SiteDto>;
