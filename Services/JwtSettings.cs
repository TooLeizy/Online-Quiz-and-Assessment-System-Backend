using Microsoft.IdentityModel.Tokens;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed record JwtSettings(
    string Issuer, string Audience, SymmetricSecurityKey SigningKey, int ExpirationMinutes,
    SymmetricSecurityKey RefreshSigningKey, int RefreshExpirationDays)
{
    public const string RefreshTokenType = "refresh+jwt";

    public string RefreshAudience => Audience + ":refresh";
}
