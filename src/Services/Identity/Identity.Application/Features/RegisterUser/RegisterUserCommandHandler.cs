using Identity.Application.Common.Interfaces;
using Identity.Domain;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.RegisterUser;

public sealed class RegisterUserCommandHandler(IIdentityDbContext dbContext, IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterUserCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existsResult = await dbContext.UserExistsByEmailAsync(request.Email, cancellationToken);
        if (existsResult.IsFailure)
        {
            return Result<Guid>.Failure(existsResult.Error);
        }

        if (existsResult.Value)
        {
            return Result<Guid>.Failure(DomainErrors.User.DuplicateEmail);
        }

        var hashedPasswordResult = passwordHasher.Hash(request.Password);
        if (hashedPasswordResult.IsFailure)
        {
            return Result<Guid>.Failure(hashedPasswordResult.Error);
        }

        var passwordResult = Password.Create(hashedPasswordResult.Value);
        if (passwordResult.IsFailure)
        {
            return Result<Guid>.Failure(passwordResult.Error);
        }

        var userResult = User.Register(request.Email, request.Phone, passwordResult.Value);
        if (userResult.IsFailure)
        {
            return Result<Guid>.Failure(userResult.Error);
        }

        var addResult = await dbContext.AddUserAsync(userResult.Value, cancellationToken);
        if (addResult.IsFailure)
        {
            return Result<Guid>.Failure(addResult.Error);
        }

        var saveResult = await dbContext.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
        {
            return Result<Guid>.Failure(saveResult.Error);
        }

        return Result<Guid>.Success(userResult.Value.Id);
    }
}
