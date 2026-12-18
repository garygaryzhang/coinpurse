using Dapper;
using Npgsql;

namespace Coinpurse.Api.Features.Accounts;

public sealed class AccountRepository(NpgsqlDataSource db)
{
    private const string SelectColumns = "id, name, type, currency, opening_balance, created_at";

    public async Task<IReadOnlyList<Account>> ListAsync(CancellationToken ct)
    {
        await using var conn = await db.OpenConnectionAsync(ct);
        var command = new CommandDefinition($"SELECT {SelectColumns} FROM accounts ORDER BY name", cancellationToken: ct);
        return (await conn.QueryAsync<Account>(command)).AsList();
    }

    public async Task<Account?> GetAsync(long id, CancellationToken ct)
    {
        await using var conn = await db.OpenConnectionAsync(ct);
        var command = new CommandDefinition(
            $"SELECT {SelectColumns} FROM accounts WHERE id = @id", new { id }, cancellationToken: ct);
        return await conn.QuerySingleOrDefaultAsync<Account>(command);
    }

    /// <returns>The new account, or null if an account with that name already exists.</returns>
    public async Task<Account?> CreateAsync(CreateAccountRequest request, CancellationToken ct)
    {
        await using var conn = await db.OpenConnectionAsync(ct);
        var command = new CommandDefinition(
            $"""
            INSERT INTO accounts (name, type, currency, opening_balance)
            VALUES (@Name, @Type, @Currency, @OpeningBalance)
            ON CONFLICT (lower(name)) DO NOTHING
            RETURNING {SelectColumns}
            """,
            new
            {
                Name = request.Name!.Trim(),
                request.Type,
                Currency = (request.Currency ?? "USD").ToUpperInvariant(),
                OpeningBalance = request.OpeningBalance ?? 0m
            },
            cancellationToken: ct);
        return await conn.QuerySingleOrDefaultAsync<Account>(command);
    }
}
