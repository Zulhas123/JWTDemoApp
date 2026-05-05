using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JWTDemoAPP.Application.Abstractions;
using JWTDemoAPP.Domain.Users;
using Microsoft.IdentityModel.Tokens;

namespace JWTDemoAPP.Tests;

internal sealed class SimpleJwtTokenGenerator : IJwtTokenGenerator
{
    public const string Issuer = "JWTDemoAPP.Tests";
    public const string Audience = "JWTDemoAPP.Tests";
    public const string Key = "super_secret_test_key_please_change_1234567890";

    public string Generate(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString("D")),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
            },
            notBefore: now,
            expires: now.AddMinutes(5),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

