using StackExchange.Redis;

namespace Shared.Infrastructure.Redis;

public sealed class RedisCacheService(IConnectionMultiplexer connectionMultiplexer)
{
    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();

    public async Task<string?> GetStringAsync(string key)
    {
        var value = await _database.StringGetAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public Task SetStringAsync(string key, string value, TimeSpan? expiry = null)
        => _database.StringSetAsync(key, value, expiry);

    public Task<bool> KeyExistsAsync(string key)
        => _database.KeyExistsAsync(key);
}