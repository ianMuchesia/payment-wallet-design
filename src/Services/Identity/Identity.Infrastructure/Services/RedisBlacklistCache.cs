using Identity.Application.Common.Interfaces;
using Identity.Domain;
using Identity.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Shared.Infrastructure.Redis;
using Shared.Kernel;

namespace Identity.Infrastructure.Services;

public sealed class RedisBlacklistCache(RedisCacheService redisCacheService, IOptions<RedisOptions> redisOptions)
    : IBlacklistCache
{
    private readonly RedisOptions _redisOptions = redisOptions.Value;

    public async Task<Result> RevokeToken(string jti, TimeSpan expiry, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result.Failure(DomainErrors.Cache.JtiRequired);
        }

        if (expiry <= TimeSpan.Zero)
        {
            return Result.Failure(DomainErrors.Cache.BlacklistExpiryInvalid);
        }

        var cacheKey = BuildKey(jti);
        await redisCacheService.SetStringAsync(cacheKey, "1", expiry);
        return Result.Success();
    }

    public async Task<Result<bool>> IsRevoked(string jti, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result<bool>.Failure(DomainErrors.Cache.JtiRequired);
        }

        var cacheKey = BuildKey(jti);
        var exists = await redisCacheService.KeyExistsAsync(cacheKey);
        return Result<bool>.Success(exists);
    }

    private string BuildKey(string jti) => $"{_redisOptions.KeyPrefix}:{jti}";
}