using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Identity.Application.Abstraction.Security;
using Identity.Domain.Aggregates.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Security;

public sealed class JwtProvider : IJwtProvider
{
    private readonly IConfiguration _configuration;
    public JwtProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string Generate(User user)
    {
        var issuer = GetRequiredConfiguration("Jwt:Issuer");
        var audience = GetRequiredConfiguration("Jwt:Audience");
        var secret = GetRequiredConfiguration("Jwt:Secret");

        if (!int.TryParse(_configuration["Jwt:ExpiryMinutes"], out int expiryMinutes) || expiryMinutes <= 0)
            throw new InvalidOperationException("Jwt:ExpiryMinutes must be a positive integer.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GetRequiredConfiguration(string key)
    {
        var value = _configuration[key];

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"{key} configuration is required.");

        return value;
    }
}
