using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KenzGhranata.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace KenzGhranata.API.Services;

public class JwtService
{
    // 32+ characters (256+ bits)
    private const string SecretKey =
        "KenzGhranataSecretKey12345678901234567890";

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role?.Name ?? "User")
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(6),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}