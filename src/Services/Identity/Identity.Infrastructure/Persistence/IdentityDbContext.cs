using Identity.Application.Common.Interfaces;
using Identity.Domain;
using Identity.Domain.Entities;
using Identity.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel;

namespace Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : DbContext(options), IIdentityDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    public async Task<Result<bool>> UserExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<bool>.Failure(DomainErrors.Validation.EmailRequired);
        }

        var normalizedEmail = email.Trim();
        var exists = await Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        return Result<bool>.Success(exists);
    }

    public async Task<Result<User?>> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<User?>.Failure(DomainErrors.Validation.EmailRequired);
        }

        var normalizedEmail = email.Trim();
        var user = await Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        return Result<User?>.Success(user);
    }

    public async Task<Result<User?>> GetUserByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Result<User?>.Failure(DomainErrors.Validation.RefreshTokenRequired);
        }

        var token = refreshToken.Trim();

        var user = await Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.RefreshTokens.Any(rt => rt.Token == token), cancellationToken);

        return Result<User?>.Success(user);
    }

    public Task<Result> AddUserAsync(User user, CancellationToken cancellationToken)
    {
        if (user is null)
        {
            return Task.FromResult(Result.Failure(DomainErrors.Validation.UserRequired));
        }

        Users.Add(user);
        return Task.FromResult(Result.Success());
    }

    public Task<Result> UpdateUserAsync(User user, CancellationToken cancellationToken)
    {
        if (user is null)
        {
            return Task.FromResult(Result.Failure(DomainErrors.Validation.UserRequired));
        }

        Users.Update(user);
        return Task.FromResult(Result.Success());
    }

    public new async Task<Result> SaveChangesAsync(CancellationToken cancellationToken)
    {
        await base.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
