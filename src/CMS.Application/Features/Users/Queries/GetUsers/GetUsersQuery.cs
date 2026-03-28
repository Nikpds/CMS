using CMS.Application.Common;
using CMS.Application.Features.Users.DTOs;
using MediatR;

namespace CMS.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery(string? Search, int Page = 1, int PageSize = 20)
	: IRequest<PagedResult<UserDto>>;
