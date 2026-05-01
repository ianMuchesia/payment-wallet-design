namespace Identity.Application.Contracts;

public sealed record AuthTokens(string AccessToken, string RefreshToken, DateTime RefreshTokenExpiresAtUtc);
