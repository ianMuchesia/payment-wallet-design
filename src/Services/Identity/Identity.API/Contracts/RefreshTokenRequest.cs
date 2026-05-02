namespace Identity.API.Contracts;

public sealed class RefreshTokenRequest
{
    public required string Token { get; init; }
    public required string RefreshToken { get; init; }
}