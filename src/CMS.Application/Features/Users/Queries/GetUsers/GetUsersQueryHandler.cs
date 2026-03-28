using CMS.Application.Common;
using CMS.Application.Features.Users.DTOs;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Users.Queries.GetUsers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
	private readonly IUserRepository _users;

	public GetUsersQueryHandler(IUserRepository users)
	{
		_users = users;
	}

	public async Task<PagedResult<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
	{
		var all = await _users.GetAllAsync(cancellationToken);

		var filtered = all.AsQueryable();
		if (!string.IsNullOrWhiteSpace(request.Search))
		{
			var s = request.Search.ToLower();
			filtered = filtered.Where(u =>
				u.Email.ToLower().Contains(s) || u.DisplayName.ToLower().Contains(s));
		}

		var total = filtered.Count();
		var items = filtered
			.OrderBy(u => u.DisplayName)
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.Select(u => new UserDto(u.Id, u.Email, u.DisplayName, u.Role, u.IsActive, u.CreatedAtUtc))
			.ToList();

		return new PagedResult<UserDto>(items, total, request.Page, request.PageSize);
	}
}
