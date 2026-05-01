using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Identity.Application.Abstractions;
using Identity.Application.Contracts;
using Identity.Domain.Entities;
using Identity.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Kernel;

namespace Identity.Infrastructure.Services;

public sealed class JwtTokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public Result<string> GenerateAccessToken(User user)
    {
        if (user is null)
        {
            return Result<string>.Failure("User is required.");
        }

        var signingKeyResult = BuildSigningKey();
        if (signingKeyResult.IsFailure)
        {
            return Result<string>.Failure(signingKeyResult.Error);
        }

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(_jwtOptions.AccessTokenLifetimeMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        var credentials = new SigningCredentials(signingKeyResult.Value, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
        return Result<string>.Success(tokenValue);
    }

    public Result<RefreshTokenPayload> GenerateRefreshToken()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(tokenBytes);
        var expiry = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenLifetimeDays);

        return Result<RefreshTokenPayload>.Success(new RefreshTokenPayload(token, expiry));
    }

    public Result<DateTime> GetAccessTokenExpiryUtc(string accessToken)
    {
        var tokenResult = ReadJwtToken(accessToken);
        if (tokenResult.IsFailure)
        {
            return Result<DateTime>.Failure(tokenResult.Error);
        }

        var expiresUnix = tokenResult.Value.Payload.Expiration;
        if (!expiresUnix.HasValue)
        {
            return Result<DateTime>.Failure("JWT expiry claim is missing.");
        }

        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresUnix.Value).UtcDateTime;
        return Result<DateTime>.Success(expiresAt);
    }

    public Result<string> GetAccessTokenJti(string accessToken)
    {
        var tokenResult = ReadJwtToken(accessToken);
        if (tokenResult.IsFailure)
        {
            return Result<string>.Failure(tokenResult.Error);
        }

        var jti = tokenResult.Value.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;
        if (string.IsNullOrWhiteSpace(jti))
        {
            return Result<string>.Failure("JWT jti claim is missing.");
        }

        return Result<string>.Success(jti);
    }

    private Result<SymmetricSecurityKey> BuildSigningKey()
    {
        if (string.IsNullOrWhiteSpace(_jwtOptions.SigningKey))
        {
            return Result<SymmetricSecurityKey>.Failure("JWT signing key is not configured.");
        }

        var keyBytes = Encoding.UTF8.GetBytes(_jwtOptions.SigningKey);
        if (keyBytes.Length < 32)
        {
            return Result<SymmetricSecurityKey>.Failure("JWT signing key must be at least 32 bytes.");
        }

        return Result<SymmetricSecurityKey>.Success(new SymmetricSecurityKey(keyBytes));
    }

    private static Result<JwtSecurityToken> ReadJwtToken(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return Result<JwtSecurityToken>.Failure("Access token is required.");
        }

        var tokenValue = accessToken.Trim();

        if (tokenValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            tokenValue = tokenValue[7..].Trim();
        }

        var handler = new JwtSecurityTokenHandler();
        if (!handler.CanReadToken(tokenValue))
        {
            return Result<JwtSecurityToken>.Failure("Access token is invalid.");
        }

        var token = handler.ReadJwtToken(tokenValue);
        return Result<JwtSecurityToken>.Success(token);
    }
}
