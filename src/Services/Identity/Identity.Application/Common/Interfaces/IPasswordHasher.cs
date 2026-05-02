using Shared.Kernel;

namespace Identity.Application.Common.Interfaces;

public interface IPasswordHasher
{
    Result<string> Hash(string rawPassword);
    Result<bool> Verify(string rawPassword, string hashedPassword);
}