using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Gateway.API.Common.Interfaces;
using Gateway.API.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Gateway.API.Middleware;

public sealed class JwtAuthMiddleware
{
    private static readonly string[] AnonymousPaths =
    [
        "/api/auth/register",
        "/api/auth/login",
        "/api/auth/refresh"
    ];

    private readonly RequestDelegate _next;
    private readonly ITokenValidatorCache _tokenValidatorCache;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();
    private readonly TokenValidationParameters _validationParameters;

    public JwtAuthMiddleware(RequestDelegate next, ITokenValidatorCache tokenValidatorCache, IOptions<JwtOptions> jwtOptions)
    {
        _next = next;
        _tokenValidatorCache = tokenValidatorCache;

        var options = jwtOptions.Value;
        if (string.IsNullOrWhiteSpace(options.PublicKeyPem))
        {
            throw new InvalidOperationException("JWT public key is not configured.");
        }

        var rsa = RSA.Create();
        rsa.ImportFromPem(options.PublicKeyPem);
        var signingKey = new RsaSecurityKey(rsa);

        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = !string.IsNullOrWhiteSpace(options.Issuer),
            ValidIssuer = options.Issuer,
            ValidateAudience = !string.IsNullOrWhiteSpace(options.Audience),
            ValidAudience = options.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsAnonymousRequest(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Missing Authorization header.");
            return;
        }

        var tokenValue = authHeader.ToString();
        if (tokenValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            tokenValue = tokenValue[7..].Trim();
        }

        if (string.IsNullOrWhiteSpace(tokenValue))
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Bearer token is required.");
            return;
        }

        ClaimsPrincipal principal;
        try
        {
            principal = _tokenHandler.ValidateToken(tokenValue, _validationParameters, out _);
        }
        catch (SecurityTokenException)
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Access token is invalid.");
            return;
        }

        var jti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti) ?? principal.FindFirstValue("jti");
        if (string.IsNullOrWhiteSpace(jti))
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Access token is missing jti.");
            return;
        }

        var blacklistResult = await _tokenValidatorCache.IsTokenBlacklisted(jti, context.RequestAborted);
        if (blacklistResult.IsFailure)
        {
            await RejectAsync(context, StatusCodes.Status503ServiceUnavailable, blacklistResult.Error.Description);
            return;
        }

        if (blacklistResult.Value)
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Access token has been revoked.");
            return;
        }

        var userId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Access token is missing user id.");
            return;
        }

        var userTier = principal.FindFirstValue("userTier")
            ?? principal.FindFirstValue("tier")
            ?? "unknown";

        context.Request.Headers["X-User-Id"] = userId;
        context.Request.Headers["X-User-Tier"] = userTier;
        context.User = principal;

        await _next(context);
    }

    private static bool IsAnonymousRequest(PathString path)
    {
        if (!path.HasValue)
        {
            return false;
        }

        return AnonymousPaths.Any(p => path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task RejectAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(message);
    }
}