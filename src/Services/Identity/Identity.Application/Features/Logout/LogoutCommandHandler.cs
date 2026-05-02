using Identity.Application.Common.Interfaces;
using Identity.Domain;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.Logout;

public sealed class LogoutCommandHandler(IIdentityDbContext dbContext, IBlacklistCache blacklistCache, ITokenService tokenService)
    : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AccessToken))
        {
            return Result.Failure(DomainErrors.Token.AccessTokenRequired);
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

        var blacklistResult = await blacklistCache.RevokeToken(
            accessTokenJtiResult.Value,
            blacklistTtl,
            cancellationToken);

        if (blacklistResult.IsFailure)
        {
            return Result.Failure(blacklistResult.Error);
        }

        var accessTokenEmailResult = tokenService.GetAccessTokenEmail(request.AccessToken);
        if (accessTokenEmailResult.IsFailure)
        {
            return Result.Failure(accessTokenEmailResult.Error);
        }

        var userResult = await dbContext.GetUserByEmailAsync(accessTokenEmailResult.Value, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result.Failure(userResult.Error);
        }

        if (userResult.Value is null)
        {
            return Result.Failure(DomainErrors.User.NotFoundForToken);
        }

        var user = userResult.Value;
        foreach (var refreshToken in user.RefreshTokens.Where(x => !x.IsRevoked))
        {
            var revokeResult = refreshToken.Revoke();
            if (revokeResult.IsFailure)
            {
                return Result.Failure(revokeResult.Error);
            }
        }

        var updateResult = await dbContext.UpdateUserAsync(user, cancellationToken);
        if (updateResult.IsFailure)
        {
            return Result.Failure(updateResult.Error);
        }

        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
