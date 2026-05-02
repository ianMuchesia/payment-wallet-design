using Identity.Application.Common.Interfaces;
using Identity.Application.Contracts;
using Identity.Domain;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.Login;

public sealed class LoginCommandHandler(IIdentityDbContext dbContext, IPasswordHasher passwordHasher, ITokenService tokenService)
    : IRequestHandler<LoginCommand, Result<AuthTokens>>
{
    public async Task<Result<AuthTokens>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userResult = await dbContext.GetUserByEmailAsync(request.Email, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(userResult.Error);
        }

        if (userResult.Value is null)
        {
            return Result<AuthTokens>.Failure(DomainErrors.User.InvalidCredentials);
        }

        var user = userResult.Value;

        var verifyPasswordResult = passwordHasher.Verify(request.Password, user.Password.HashedValue);
        if (verifyPasswordResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(verifyPasswordResult.Error);
        }

        if (!verifyPasswordResult.Value)
        {
            return Result<AuthTokens>.Failure(DomainErrors.User.InvalidCredentials);
        }

        var loggedInResult = user.MarkLoggedIn();
        if (loggedInResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(loggedInResult.Error);
        }

        var accessTokenResult = tokenService.GenerateAccessToken(user);
        if (accessTokenResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(accessTokenResult.Error);
        }

        var refreshTokenResult = tokenService.GenerateRefreshToken();
        if (refreshTokenResult.IsFailure)
        {
            return Result<AuthTokens>.Failure(refreshTokenResult.Error);
        }

        var addRefreshTokenResult = user.AddRefreshToken(
            refreshTokenResult.Value.Token,
            refreshTokenResult.Value.ExpiresAtUtc);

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
            refreshTokenResult.Value.Token,
            refreshTokenResult.Value.ExpiresAtUtc);

        return Result<AuthTokens>.Success(tokens);
    }
}
