using MediatR;

namespace CMS.Application.Features.Sites.Commands.AssignUserToSite;

public record AssignUserToSiteCommand(Guid SiteId, Guid UserId) : IRequest;
