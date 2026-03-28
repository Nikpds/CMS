using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CMS.Application.Settings;
using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CMS.Infrastructure.Services;

public class JwtTokenService : ITokenService
{
	private readonly JwtSettings _settings;

	public JwtTokenService(IOptions<JwtSettings> settings)
	{
		_settings = settings.Value;
	}

	public string GenerateAccessToken(User user)
	{
		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Role, user.Role.ToString()),
			new Claim("displayName", user.DisplayName),
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: _settings.Issuer,
			audience: _settings.Audience,
			claims: claims,
			expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpiryMinutes),
			signingCredentials: creds);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}

	public string GenerateRefreshToken()
	{
		var bytes = new byte[64];
		RandomNumberGenerator.Fill(bytes);
		return Convert.ToBase64String(bytes);
	}

	public ClaimsPrincipal? ValidateAccessToken(string token)
	{
		var handler = new JwtSecurityTokenHandler();
		try
		{
			return handler.ValidateToken(token, new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = false, // Allow reading expired tokens (used during refresh)
				ValidateIssuerSigningKey = true,
				ValidIssuer = _settings.Issuer,
				ValidAudience = _settings.Audience,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret)),
			}, out _);
		}
		catch
		{
			return null;
		}
	}
}
