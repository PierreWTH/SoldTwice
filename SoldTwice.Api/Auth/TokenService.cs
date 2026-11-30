using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Models;

public class TokenService(IConfiguration config)
{
    public TokenResponse CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Convert.FromBase64String(config["Jwt:Key"]!));
        var expiresAt = DateTime.UtcNow.AddMinutes(config.GetValue<int>("Jwt:ExpiresMinutes"));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        if (user.OrganizerId is not null)
            claims.Add(new("organizer_id", user.OrganizerId.Value.ToString()));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            Expires = expiresAt,
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });

        return new TokenResponse(token, expiresAt);
    }
}