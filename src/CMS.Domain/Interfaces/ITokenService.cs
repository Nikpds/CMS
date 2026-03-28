using System.Security.Claims;
using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces;

public interface ITokenService
{
	string GenerateAccessToken(User user);
	string GenerateRefreshToken();
	ClaimsPrincipal? ValidateAccessToken(string token);
}
