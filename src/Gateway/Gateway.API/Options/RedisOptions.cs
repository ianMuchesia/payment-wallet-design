namespace Gateway.API.Options;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public required string ConnectionString { get; init; }
    public string KeyPrefix { get; init; } = "gateway:blacklist";
}