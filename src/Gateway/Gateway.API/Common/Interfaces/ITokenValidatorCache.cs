using Shared.Kernel;

namespace Gateway.API.Common.Interfaces;

public interface ITokenValidatorCache
{
    Task<Result<bool>> IsTokenBlacklisted(string jti, CancellationToken cancellationToken);
}