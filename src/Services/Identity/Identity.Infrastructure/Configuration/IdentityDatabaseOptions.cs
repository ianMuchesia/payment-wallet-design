namespace Identity.Infrastructure.Configuration;

public sealed class IdentityDatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string IdentityDb { get; init; } = string.Empty;
}
