using Identity.Application.Abstractions;
using Identity.Application.Contracts;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.RefreshToken;

public sealed class RefreshTokenCommandHandler(IIdentityDbContext dbContext, ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, Result<AuthTokens>>
{
    public async Task<Result<AuthTokens>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result<AuthTokens>.Failure("Refresh token is required.");
        }

        var userResult = await dbContext.GetUserByRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(userResult.Error);
        }

        if (userResult.Value is null)
        {
            return Result<AuthTokens>.Failure("Refresh token is invalid.");
        }

        var user = userResult.Value;
        var currentRefreshToken = user.RefreshTokens.FirstOrDefault(x =>
            x.Token.Equals(request.RefreshToken, StringComparison.Ordinal));

        if (currentRefreshToken is null)
        {
            return Result<AuthTokens>.Failure("Refresh token is invalid.");
        }

        if (currentRefreshToken.IsRevoked)
        {
            return Result<AuthTokens>.Failure("Refresh token has been revoked.");
        }

        if (currentRefreshToken.Expiry <= DateTime.UtcNow)
        {
            return Result<AuthTokens>.Failure("Refresh token has expired.");
        }

        var revokeResult = currentRefreshToken.Revoke();
        if (revokeResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(revokeResult.Error);
        }

        var accessTokenResult = tokenService.GenerateAccessToken(user);
        if (accessTokenResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(accessTokenResult.Error);
        }

        var newRefreshTokenResult = tokenService.GenerateRefreshToken();
        if (newRefreshTokenResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(newRefreshTokenResult.Error);
        }

        var addRefreshTokenResult = user.AddRefreshToken(
            newRefreshTokenResult.Value.Token,
            newRefreshTokenResult.Value.ExpiresAtUtc);

        if (addRefreshTokenResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(addRefreshTokenResult.Error);
        }

        var updateResult = await dbContext.UpdateUserAsync(user, cancellationToken);
        if (updateResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(updateResult.Error);
        }

        var saveResult = await dbContext.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(saveResult.Error);
        }

        var tokens = new AuthTokens(
            accessTokenResult.Value,
            newRefreshTokenResult.Value.Token,
            newRefreshTokenResult.Value.ExpiresAtUtc);

        return Result<AuthTokens>.Success(tokens);
    }
}
