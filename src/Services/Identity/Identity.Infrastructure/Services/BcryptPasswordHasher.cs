using BCrypt.Net;
using Identity.Application.Abstractions;
using Shared.Kernel;

namespace Identity.Infrastructure.Services;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public Result<string> Hash(string rawPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
        {
            return Result<string>.Failure("Password is required.");
        }

        var hash = BCrypt.Net.BCrypt.HashPassword(rawPassword);
        return Result<string>.Success(hash);
    }

    public Result<bool> Verify(string rawPassword, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
        {
            return Result<bool>.Failure("Password is required.");
        }

        if (string.IsNullOrWhiteSpace(hashedPassword))
        {
            return Result<bool>.Failure("Password hash is required.");
        }

        var matches = BCrypt.Net.BCrypt.Verify(rawPassword, hashedPassword);
        return Result<bool>.Success(matches);
    }
}
