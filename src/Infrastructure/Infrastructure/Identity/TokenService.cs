using System.Security.Claims;
using System.Text;
using Ghando.Entity;
using Ghando.Service.Identity.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.identity;

public class TokenService : ITokenService
{
    private readonly JwtSettings  _jwtSettings;
    private readonly UserManager<User>  _userManager;

    public TokenService(
        UserManager<User> userManager,
        JwtSettings jwtSettings)
    {
        _userManager = userManager;
        _jwtSettings = jwtSettings;
    }

    public async Task<string> GenerateTokenAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        var key = _jwtSettings.Key;
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        var credentials =
            new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, user.UserName ??  string.Empty),
            new Claim(JwtRegisteredClaimNames.Sub , user.Id.ToString())

        };

        var userRoles = await _userManager.GetRolesAsync(user);
        claims.AddRange(userRoles.Select(r=>new Claim(ClaimTypes.Role,r)));
        cancellationToken.ThrowIfCancellationRequested();
        
        var userClaims = await _userManager.GetClaimsAsync(user);
        cancellationToken.ThrowIfCancellationRequested();

        claims.AddRange(userClaims);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = _jwtSettings.Audience,
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            SigningCredentials = credentials,
            Subject = new ClaimsIdentity(claims),
        };

        var handler = new JsonWebTokenHandler();

        var token = handler.CreateToken(tokenDescriptor);

        return token;

    }
}