using Identity.Application.Common.Interfaces;
using Identity.Application.Contracts;
using Identity.Domain;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.RefreshToken;

public sealed class RefreshTokenCommandHandler(IIdentityDbContext dbContext, ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, Result<AuthTokens>>
{
    public async Task<Result<AuthTokens>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Result<AuthTokens>.Failure(DomainErrors.Token.AccessTokenRequired);
        }

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result<AuthTokens>.Failure(DomainErrors.RefreshToken.TokenRequired);
        }

        var accessTokenExpiryResult = tokenService.GetAccessTokenExpiryUtc(request.Token);
        if (accessTokenExpiryResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(accessTokenExpiryResult.Error);
        }

        if (accessTokenExpiryResult.Value <= DateTime.UtcNow)
        {
            return Result<AuthTokens>.Failure(DomainErrors.Token.AccessTokenExpired);
        }

        var userResult = await dbContext.GetUserByRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(userResult.Error);
        }

        if (userResult.Value is null)
        {
            return Result<AuthTokens>.Failure(DomainErrors.RefreshToken.Invalid);
        }

        var user = userResult.Value;
        var accessTokenEmailResult = tokenService.GetAccessTokenEmail(request.Token);
        if (accessTokenEmailResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(accessTokenEmailResult.Error);
        }

        if (!string.Equals(user.Email, accessTokenEmailResult.Value, StringComparison.OrdinalIgnoreCase))
        {
            return Result<AuthTokens>.Failure(DomainErrors.Token.AccessTokenMismatch);
        }
        var currentRefreshToken = user.RefreshTokens.FirstOrDefault(x =>
            x.Token.Equals(request.RefreshToken, StringComparison.Ordinal));

        if (currentRefreshToken is null)
        {
            return Result<AuthTokens>.Failure(DomainErrors.RefreshToken.Invalid);
        }

        if (currentRefreshToken.IsRevoked)
        {
            return Result<AuthTokens>.Failure(DomainErrors.RefreshToken.Revoked);
        }

        if (currentRefreshToken.Expiry <= DateTime.UtcNow)
        {
            return Result<AuthTokens>.Failure(DomainErrors.RefreshToken.Expired);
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
