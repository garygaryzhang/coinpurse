using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;

namespace Coinpurse.Api.Tests;

/// <summary>
/// Boots the real API against a throwaway Postgres database, created per test run and dropped afterwards.
/// Point it at a server with COINPURSE_TEST_DB (defaults to the docker compose database).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _adminConnectionString =
        Environment.GetEnvironmentVariable("COINPURSE_TEST_DB")
        ?? "Host=localhost;Port=5432;Database=postgres;Username=coinpurse;Password=coinpurse";

    private readonly string _databaseName = $"coinpurse_test_{Guid.NewGuid():N}";

    private string TestConnectionString =>
        new NpgsqlConnectionStringBuilder(_adminConnectionString) { Database = _databaseName, Pooling = false }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Default", TestConnectionString);

    public Task InitializeAsync() => Task.CompletedTask; // DbUp creates the database on startup.

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        NpgsqlConnection.ClearAllPools();
        await using var conn = new NpgsqlConnection(_adminConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)", conn);
        await cmd.ExecuteNonQueryAsync();
    }
}
