using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LocalFlow.Api.Configurations;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LocalFlow.Api.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwt;
    private readonly IDateTimeProvider _dateTime;

    public JwtTokenService(IOptions<JwtSettings> jwt, IDateTimeProvider dateTime)
    {
        _jwt = jwt.Value;
        _dateTime = dateTime;
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: _dateTime.UtcNow.AddMinutes(_jwt.ExpirationInMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
