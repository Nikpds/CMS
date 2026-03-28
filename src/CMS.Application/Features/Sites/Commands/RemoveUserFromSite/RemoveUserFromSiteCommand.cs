using MediatR;

namespace CMS.Application.Features.Sites.Commands.RemoveUserFromSite;

public record RemoveUserFromSiteCommand(Guid SiteId, Guid UserId) : IRequest;
