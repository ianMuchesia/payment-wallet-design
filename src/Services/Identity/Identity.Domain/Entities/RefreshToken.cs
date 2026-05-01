using Shared.Kernel;

namespace Identity.Domain.Entities;

public sealed class RefreshToken : BaseEntity
{
    public string Token { get; private set; }
    public DateTime Expiry { get; private set; }
    public bool IsRevoked { get; private set; }

    private RefreshToken()
    {
        Token = string.Empty;
    }

    private RefreshToken(Guid id, string token, DateTime expiry) : base(id)
    {
        Token = token;
        Expiry = expiry;
        IsRevoked = false;
    }

    public static Result<RefreshToken> Create(string token, DateTime expiry)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return Result<RefreshToken>.Failure("Refresh token is required.");
        }

        if (expiry <= DateTime.UtcNow)
        {
            return Result<RefreshToken>.Failure("Refresh token expiry must be in the future.");
        }

        return Result<RefreshToken>.Success(new RefreshToken(Guid.NewGuid(), token.Trim(), expiry));
    }

    public Result Revoke()
    {
        if (IsRevoked)
        {
            return Result.Failure("Refresh token is already revoked.");
        }

        IsRevoked = true;
        return Result.Success();
    }
}
