namespace Gateway.API.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public required string PublicKeyPem { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
}