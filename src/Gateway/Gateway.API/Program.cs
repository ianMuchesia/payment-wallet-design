using System.Threading.RateLimiting;
using Gateway.API.Common.Interfaces;
using Gateway.API.Middleware;
using Gateway.API.Options;
using Gateway.API.Services;
using Shared.Infrastructure.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromSeconds(1),
            QueueLimit = 0,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
        });
    });
});

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<RedisOptions>(builder.Configuration.GetSection(RedisOptions.SectionName));

var redisOptions = builder.Configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>();
if (redisOptions is null || string.IsNullOrWhiteSpace(redisOptions.ConnectionString))
{
    throw new InvalidOperationException("Redis connection string is not configured.");
}

builder.Services.AddRedisConnection(redisOptions.ConnectionString);
builder.Services.AddSingleton<RedisCacheService>();
builder.Services.AddSingleton<ITokenValidatorCache, TokenValidatorCache>();

var app = builder.Build();

app.UseRateLimiter();
app.UseMiddleware<JwtAuthMiddleware>();

app.MapReverseProxy();

app.Run();
