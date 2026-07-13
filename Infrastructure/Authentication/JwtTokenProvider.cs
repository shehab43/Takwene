using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

internal sealed class JwtTokenProvider : ITokenProvider
{
    private readonly JwtOptions _jwtOptions;

    public JwtTokenProvider(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }

    private SigningCredentials CreateSigningCredentials()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    private string WriteToken(SecurityTokenDescriptor descriptor)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    //public string CreateTenantToken(User user, ITenantContext claims)
    //{
    //    var claimsList = new List<Claim>
    //    {
    //        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
    //        new("clinic_id", claims.ClinicId.ToString()),
    //        new("branch_id", claims.BranchId.ToString()),
    //        new("lang", claims.Lang),
    //        new("subscription_status", claims.SubscriptionStatus.ToString()),
    //        new(ClaimTypes.Role, user.Role.ToString()),
    //        new(ClaimTypes.Email, user.Email)
    //    };

    //    var descriptor = new SecurityTokenDescriptor
    //    {
    //        Subject = new ClaimsIdentity(claimsList),
    //        Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
    //        Issuer = _jwtOptions.Issuer,
    //        Audience = _jwtOptions.Audience,
    //        SigningCredentials = CreateSigningCredentials()
    //    };

    //    return WriteToken(descriptor);
    //}

    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public string HashRefreshToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}