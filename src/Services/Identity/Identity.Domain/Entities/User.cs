using Identity.Domain.Events;
using Identity.Domain.ValueObjects;
using Shared.Kernel;

namespace Identity.Domain.Entities;

public sealed class User : BaseEntity
{
    private readonly List<RefreshToken> _refreshTokens = [];

    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public Password Password { get; private set; }
    public bool IsActive { get; private set; }
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    private User()
    {
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Password = null!;
    }

    private User(Guid id, string email, string phoneNumber, Password password) : base(id)
    {
        Email = email;
        PhoneNumber = phoneNumber;
        Password = password;
        IsActive = true;
    }

    public static Result<User> Register(string email, string phoneNumber, Password password)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<User>.Failure("Email is required.");
        }

        if (!email.Contains('@'))
        {
            return Result<User>.Failure("Email format is invalid.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return Result<User>.Failure("Phone number is required.");
        }

        if (password is null)
        {
            return Result<User>.Failure("Password is required.");
        }

        var user = new User(Guid.NewGuid(), email.Trim(), phoneNumber.Trim(), password);
        user.AddDomainEvent(new UserRegistered(user.Id, user.Email, DateTime.UtcNow));

        return Result<User>.Success(user);
    }

    public Result AddRefreshToken(string token, DateTime expiry)
    {
        if (!IsActive)
        {
            return Result.Failure("Cannot issue refresh tokens for an inactive user.");
        }

        if (_refreshTokens.Any(x => !x.IsRevoked && x.Token.Equals(token, StringComparison.Ordinal)))
        {
            return Result.Failure("A matching active refresh token already exists.");
        }

        var refreshTokenResult = RefreshToken.Create(token, expiry);
        if (refreshTokenResult.IsFailure)
        {
            return Result.Failure(refreshTokenResult.Error);
        }

        _refreshTokens.Add(refreshTokenResult.Value);
        return Result.Success();
    }

    public Result MarkLoggedIn()
    {
        if (!IsActive)
        {
            return Result.Failure("Inactive user cannot log in.");
        }

        AddDomainEvent(new UserLoggedIn(Id, DateTime.UtcNow));
        return Result.Success();
    }
}
