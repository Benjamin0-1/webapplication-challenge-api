using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Dtos;
using Microsoft.IdentityModel.Tokens;
using Shared.Entities;

namespace Api.Helpers;

public static class JwtService
{
    // en una applicacion real, estos secretos no deben estar "libres".
    private static string _secret = string.Empty;
    private static string _issuer = string.Empty;
    private static string _audience = string.Empty;

    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

    public static void Configure(string secret, string issuer, string audience)
    {
        _secret = secret;
        _issuer = issuer;
        _audience = audience;
    }

    public static SymmetricSecurityKey GetSigningKey() =>
        new(Encoding.UTF8.GetBytes(_secret));

    public static ClaimsIdentity BuildClaims(ExecutiveEntity user) =>
        new(
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName),
            new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName),
        ]);

    public static JwtDto CreateToken(ExecutiveEntity user)
    {
        var expiry = DateTime.UtcNow.Add(TokenLifetime);
        var credentials = new SigningCredentials(GetSigningKey(), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: BuildClaims(user).Claims, // <-- this is screaming on "user" now
            expires: expiry,
            signingCredentials: credentials);

        return new JwtDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            Expires = expiry
        };
    }
}
