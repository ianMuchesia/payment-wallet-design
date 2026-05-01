namespace Identity.Application.Contracts;

public sealed record RefreshTokenPayload(string Token, DateTime ExpiresAtUtc);
