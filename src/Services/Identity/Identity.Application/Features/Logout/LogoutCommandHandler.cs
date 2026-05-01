using Identity.Application.Abstractions;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.Logout;

public sealed class LogoutCommandHandler(IIdentityDbContext dbContext, IBitcoinCache bitcoinCache, ITokenService tokenService)
    : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AccessToken))
        {
            return Result.Failure("Access token is required.");
        }

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result.Failure("Refresh token is required.");
        }

        var userResult = await dbContext.GetUserByRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result.Failure(userResult.Error);
        }

        if (userResult.Value is null)
        {
            return Result.Failure("Refresh token is invalid.");
        }

        var user = userResult.Value;
        var refreshToken = user.RefreshTokens.FirstOrDefault(x =>
            x.Token.Equals(request.RefreshToken, StringComparison.Ordinal));

        if (refreshToken is null)
        {
            return Result.Failure("Refresh token is invalid.");
        }

        var revokeResult = refreshToken.Revoke();
        if (revokeResult.IsFailure)
        {
            return Result.Failure(revokeResult.Error);
        }

        var accessTokenExpiryResult = tokenService.GetAccessTokenExpiryUtc(request.AccessToken);
        if (accessTokenExpiryResult.IsFailure)
        {
            return Result.Failure(accessTokenExpiryResult.Error);
        }

        var accessTokenJtiResult = tokenService.GetAccessTokenJti(request.AccessToken);
        if (accessTokenJtiResult.IsFailure)
        {
            return Result.Failure(accessTokenJtiResult.Error);
        }

        var blacklistTtl = accessTokenExpiryResult.Value - DateTime.UtcNow;
        if (blacklistTtl <= TimeSpan.Zero)
        {
            blacklistTtl = TimeSpan.FromSeconds(1);
        }

        var blacklistResult = await bitcoinCache.BlacklistToken(
            accessTokenJtiResult.Value,
            blacklistTtl,
            cancellationToken);

        if (blacklistResult.IsFailure)
        {
            return Result.Failure(blacklistResult.Error);
        }

        var updateResult = await dbContext.UpdateUserAsync(user, cancellationToken);
        if (updateResult.IsFailure)
        {
            return Result.Failure(updateResult.Error);
        }

        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
