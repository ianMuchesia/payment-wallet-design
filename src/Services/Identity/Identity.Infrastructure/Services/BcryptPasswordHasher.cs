using BCrypt.Net;
using Identity.Application.Common.Interfaces;
using Identity.Domain;
using Shared.Kernel;

namespace Identity.Infrastructure.Services;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public Result<string> Hash(string rawPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
        {
            return Result<string>.Failure(DomainErrors.Password.RawRequired);
        }

        var hash = BCrypt.Net.BCrypt.HashPassword(rawPassword);
        return Result<string>.Success(hash);
    }

    public Result<bool> Verify(string rawPassword, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
        {
            return Result<bool>.Failure(DomainErrors.Password.RawRequired);
        }

        if (string.IsNullOrWhiteSpace(hashedPassword))
        {
            return Result<bool>.Failure(DomainErrors.Password.HashRequired);
        }

        var matches = BCrypt.Net.BCrypt.Verify(rawPassword, hashedPassword);
        return Result<bool>.Success(matches);
    }
}
