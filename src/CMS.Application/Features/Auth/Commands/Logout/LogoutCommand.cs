using MediatR;

namespace CMS.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(Guid UserId) : IRequest;
