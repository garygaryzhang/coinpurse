using System.Net;
using System.Net.Http.Json;
using Coinpurse.Api.Features.Accounts;

namespace Coinpurse.Api.Tests;

public sealed class AccountsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_reports_database_up()
    {
        var response = await _client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
        Assert.Contains("\"database\":\"up\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Created_account_can_be_fetched_and_listed()
    {
        var create = await _client.PostAsJsonAsync("/api/accounts",
            new { name = "  Everyday Checking ", type = "checking", currency = "usd", openingBalance = 1250.50m });

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<Account>();
        Assert.NotNull(created);
        Assert.Equal("Everyday Checking", created.Name);
        Assert.Equal("USD", created.Currency);
        Assert.Equal(1250.50m, created.OpeningBalance);

        var fetched = await _client.GetFromJsonAsync<Account>(create.Headers.Location);
        Assert.Equal(created, fetched);

        var all = await _client.GetFromJsonAsync<List<Account>>("/api/accounts");
        Assert.Contains(all!, a => a.Id == created.Id);
    }

    [Fact]
    public async Task Invalid_account_returns_validation_problem()
    {
        var response = await _client.PostAsJsonAsync("/api/accounts", new { name = "", type = "piggy_bank" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Name", body);
        Assert.Contains("Type", body);
    }

    [Fact]
    public async Task Duplicate_name_returns_conflict()
    {
        await _client.PostAsJsonAsync("/api/accounts", new { name = "Wallet", type = "cash" });
        var second = await _client.PostAsJsonAsync("/api/accounts", new { name = "WALLET", type = "cash" });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Unknown_account_returns_404()
    {
        var response = await _client.GetAsync("/api/accounts/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
