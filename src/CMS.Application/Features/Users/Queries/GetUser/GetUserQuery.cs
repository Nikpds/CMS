using CMS.Application.Features.Users.DTOs;
using MediatR;

namespace CMS.Application.Features.Users.Queries.GetUser;

public record GetUserQuery(Guid UserId) : IRequest<UserDto>;
