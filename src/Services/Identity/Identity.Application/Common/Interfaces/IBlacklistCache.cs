using Shared.Kernel;

namespace Identity.Application.Common.Interfaces;

public interface IBlacklistCache
{
    Task<Result> RevokeToken(string jti, TimeSpan expiry, CancellationToken cancellationToken);
    Task<Result<bool>> IsRevoked(string jti, CancellationToken cancellationToken);
}