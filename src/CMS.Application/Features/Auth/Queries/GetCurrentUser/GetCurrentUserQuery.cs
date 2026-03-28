using CMS.Application.Features.Auth.DTOs;
using MediatR;

namespace CMS.Application.Features.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<AuthUserDto>;
