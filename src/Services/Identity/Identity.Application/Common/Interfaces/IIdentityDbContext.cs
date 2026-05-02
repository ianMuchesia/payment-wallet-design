using Identity.Domain.Entities;
using Shared.Kernel;

namespace Identity.Application.Common.Interfaces;

public interface IIdentityDbContext
{
    Task<Result<bool>> UserExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<Result<User?>> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
    Task<Result<User?>> GetUserByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
    Task<Result> AddUserAsync(User user, CancellationToken cancellationToken);
    Task<Result> UpdateUserAsync(User user, CancellationToken cancellationToken);
    Task<Result> SaveChangesAsync(CancellationToken cancellationToken);
}