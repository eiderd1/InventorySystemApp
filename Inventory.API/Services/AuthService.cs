using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Inventory.API.Models;

namespace Inventory.API.Services;
public class AuthService : IAuthService {
    private readonly IConfiguration _config;
    public AuthService(IConfiguration config){ _config = config; }
    public string GenerateJwtToken(User user){
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "ReplaceThisSecretKeyForDev12345"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]{
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim("id", user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(6), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public bool VerifyPassword(string password, string storedHash){
        return BCrypt.Net.BCrypt.Verify(password, storedHash);
    }
}
