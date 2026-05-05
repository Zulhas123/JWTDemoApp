namespace JWTDemoAPP.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "JWTDemoAPP";
    public string Audience { get; init; } = "JWTDemoAPP";
    public string Key { get; init; } = "";
    public int AccessTokenMinutes { get; init; } = 60;
}

