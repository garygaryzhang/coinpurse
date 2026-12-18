using Coinpurse.Api.Data;
using Coinpurse.Api.Features.Accounts;
using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

// Map snake_case columns (opening_balance) to PascalCase properties (OpeningBalance).
DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

DatabaseMigrator.Migrate(connectionString, app.Logger);

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json
}

app.MapGet("/health", async (NpgsqlDataSource db, CancellationToken ct) =>
{
    await using var conn = await db.OpenConnectionAsync(ct);
    var dbTime = await conn.ExecuteScalarAsync<DateTime>(new CommandDefinition("SELECT now()", cancellationToken: ct));
    return TypedResults.Ok(new { status = "healthy", database = "up", dbTime });
}).WithTags("Health");

app.MapAccountEndpoints();

app.Run();

// Lets the integration tests reference this assembly through WebApplicationFactory<Program>.
public partial class Program;
