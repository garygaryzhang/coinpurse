namespace Coinpurse.Api.Features.Accounts;

public static class AccountTypes
{
    public static readonly string[] All = ["checking", "savings", "credit_card", "cash"];
}

/// <summary>
/// A row from the accounts table. Dapper maps snake_case columns to these properties.
/// CreatedAt is a DateTime (Kind = Utc) rather than DateTimeOffset: Npgsql reads timestamptz as a UTC DateTime,
/// and Dapper will not convert that to DateTimeOffset when materializing a record's constructor.
/// </summary>
public sealed record Account(
    long Id,
    string Name,
    string Type,
    string Currency,
    decimal OpeningBalance,
    DateTime CreatedAt);

public sealed record CreateAccountRequest(string? Name, string? Type, string? Currency, decimal? OpeningBalance)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Name) || Name.Trim().Length > 100)
            errors[nameof(Name)] = ["Name is required and must be 100 characters or fewer."];

        if (Type is null || !AccountTypes.All.Contains(Type))
            errors[nameof(Type)] = [$"Type must be one of: {string.Join(", ", AccountTypes.All)}."];

        if (Currency is not null && (Currency.Length != 3 || !Currency.All(char.IsAsciiLetter)))
            errors[nameof(Currency)] = ["Currency must be a 3-letter ISO code, such as USD."];

        return errors;
    }
}
