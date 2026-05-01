using Identity.Application.Abstractions;
using Identity.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Shared.Kernel;
using StackExchange.Redis;

namespace Identity.Infrastructure.Services;

public sealed class RedisBitcoinCache(IConnectionMultiplexer connectionMultiplexer, IOptions<RedisOptions> redisOptions)
    : IBitcoinCache
{
    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
    private readonly RedisOptions _redisOptions = redisOptions.Value;

    public async Task<Result> BlacklistToken(string jti, TimeSpan expiry, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result.Failure("JTI is required.");
        }

        if (expiry <= TimeSpan.Zero)
        {
            return Result.Failure("Blacklist expiry must be greater than zero.");
        }

        var cacheKey = BuildKey(jti);
        await _database.StringSetAsync(cacheKey, "1", expiry);
        return Result.Success();
    }

    public async Task<Result<bool>> IsTokenBlacklisted(string jti, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result<bool>.Failure("JTI is required.");
        }

        var cacheKey = BuildKey(jti);
        var exists = await _database.KeyExistsAsync(cacheKey);
        return Result<bool>.Success(exists);
    }

    private string BuildKey(string jti) => $"{_redisOptions.KeyPrefix}:{jti}";
}
