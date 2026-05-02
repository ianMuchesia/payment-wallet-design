using Gateway.API.Common.Interfaces;
using Gateway.API.Options;
using Microsoft.Extensions.Options;
using Shared.Infrastructure.Redis;
using Shared.Kernel;

namespace Gateway.API.Services;

public sealed class TokenValidatorCache(RedisCacheService redisCacheService, IOptions<RedisOptions> redisOptions)
    : ITokenValidatorCache
{
    private readonly RedisOptions _redisOptions = redisOptions.Value;

    public async Task<Result<bool>> IsTokenBlacklisted(string jti, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result<bool>.Failure(new Error("Cache.JtiRequired", "JTI is required.", ErrorType.Validation));
        }

        var cacheKey = BuildKey(jti);
        var exists = await redisCacheService.KeyExistsAsync(cacheKey);
        return Result<bool>.Success(exists);
    }

    private string BuildKey(string jti) => $"{_redisOptions.KeyPrefix}:{jti}";
}