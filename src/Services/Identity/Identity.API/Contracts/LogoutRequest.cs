namespace Identity.API.Contracts;

public sealed class LogoutRequest
{
    public required string AccessToken { get; init; }
}