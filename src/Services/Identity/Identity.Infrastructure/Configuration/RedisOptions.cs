namespace Identity.Infrastructure.Configuration;

public sealed class RedisOptions
{
    public const string SectionName = "Identity:Redis";

    public string ConnectionString { get; init; } = "localhost:6379";
    public string KeyPrefix { get; init; } = "identity:blacklist";
}
