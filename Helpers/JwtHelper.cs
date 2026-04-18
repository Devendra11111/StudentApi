using Microsoft.IdentityModel.Tokens;
using StudentAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentAPI.Helpers;

public class JwtHelper
{
    private readonly IConfiguration _configuration;

    public JwtHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");

        string secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is not configured.");
        string issuer    = jwtSettings["Issuer"]   ?? "StudentAPI";
        string audience  = jwtSettings["Audience"] ?? "StudentAPIUsers";
        int    expiryMin = int.TryParse(jwtSettings["ExpiryInMinutes"], out int m) ? m : 60;

        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt   = DateTime.UtcNow.AddMinutes(expiryMin);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,            user.Username),
            new Claim(JwtRegisteredClaimNames.Jti,            Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                                                              ClaimValueTypes.Integer64),
            new Claim(ClaimTypes.NameIdentifier,              user.Id.ToString()),
            new Claim(ClaimTypes.Name,                        user.Username),
            new Claim(ClaimTypes.Role,                        user.Role)
        };

        var token = new JwtSecurityToken(
            issuer:             issuer,
            audience:           audience,
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
