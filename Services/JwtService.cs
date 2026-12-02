using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BeFitAPI.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BeFitAPI.Services;

public class JwtService(IConfiguration configuration, UserManager<IdentityUser> userManager)
{
    public async Task<AuthenticationResponse> CreateTokenAsync(IdentityUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? ""),
            new(ClaimTypes.Email, user.Email ?? "")
        };
        // The roles go into the token - [Authorize(Roles = ...)] reads them from there, without the database.
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.UtcNow.AddHours(1);

        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new AuthenticationResponse(new JwtSecurityTokenHandler().WriteToken(token), expiration, roles);
    }
}