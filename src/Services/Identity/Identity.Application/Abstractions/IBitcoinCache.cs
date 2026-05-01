using Shared.Kernel;

namespace Identity.Application.Abstractions;

public interface IBitcoinCache
{
    Task<Result> BlacklistToken(string jti, TimeSpan expiry, CancellationToken cancellationToken);
    Task<Result<bool>> IsTokenBlacklisted(string jti, CancellationToken cancellationToken);
}
