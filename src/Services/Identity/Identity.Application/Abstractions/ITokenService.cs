using Identity.Application.Contracts;
using Identity.Domain.Entities;
using Shared.Kernel;

namespace Identity.Application.Abstractions;

public interface ITokenService
{
    Result<string> GenerateAccessToken(User user);
    Result<RefreshTokenPayload> GenerateRefreshToken();
    Result<DateTime> GetAccessTokenExpiryUtc(string accessToken);
    Result<string> GetAccessTokenJti(string accessToken);
}
