using Shared.Kernel;

namespace Identity.Domain.ValueObjects;

public sealed class Password : ValueObject
{
    public string HashedValue { get; private set; }

    private Password()
    {
        HashedValue = string.Empty;
    }

    private Password(string hashedValue)
    {
        HashedValue = hashedValue;
    }

    public static Result<Password> Create(string hashedValue)
    {
        if (string.IsNullOrWhiteSpace(hashedValue))
        {
            return Result<Password>.Failure(DomainErrors.Password.HashRequired);
        }

        if (hashedValue.Length < 16)
        {
            return Result<Password>.Failure(DomainErrors.Password.HashInvalid);
        }

        return Result<Password>.Success(new Password(hashedValue.Trim()));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return HashedValue;
    }
}
