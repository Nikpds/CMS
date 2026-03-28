using CMS.Application.Features.Auth.DTOs;
using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using MediatR;

namespace CMS.Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, AuthUserDto>
{
	private readonly IUserRepository _users;

	public GetCurrentUserQueryHandler(IUserRepository users)
	{
		_users = users;
	}

	public async Task<AuthUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
			?? throw new NotFoundException("User", request.UserId);

		if (!user.IsActive)
			throw new ForbiddenException("Your account is disabled.");

		return new AuthUserDto(user.Id, user.Email, user.DisplayName, user.Role);
	}
}
