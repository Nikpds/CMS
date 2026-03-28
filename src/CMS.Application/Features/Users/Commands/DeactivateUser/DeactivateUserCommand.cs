using MediatR;

namespace CMS.Application.Features.Users.Commands.DeactivateUser;

public record DeactivateUserCommand(Guid UserId) : IRequest;
