using MediatR;

namespace CMS.Application.Features.Sites.Commands.DeleteSite;

public record DeleteSiteCommand(Guid SiteId) : IRequest;
