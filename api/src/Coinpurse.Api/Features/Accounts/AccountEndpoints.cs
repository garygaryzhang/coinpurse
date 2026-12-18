using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Coinpurse.Api.Features.Accounts;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounts").WithTags("Accounts");

        group.MapGet("/", async (AccountRepository repo, CancellationToken ct) =>
            TypedResults.Ok(await repo.ListAsync(ct)));

        group.MapGet("/{id:long}", async Task<Results<Ok<Account>, NotFound>> (
            long id, AccountRepository repo, CancellationToken ct) =>
            await repo.GetAsync(id, ct) is { } account ? TypedResults.Ok(account) : TypedResults.NotFound())
            .WithName("GetAccount");

        group.MapPost("/", async Task<Results<CreatedAtRoute<Account>, ValidationProblem, Conflict<ProblemDetails>>> (
            CreateAccountRequest request, AccountRepository repo, CancellationToken ct) =>
        {
            var errors = request.Validate();
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var account = await repo.CreateAsync(request, ct);
            if (account is null)
            {
                return TypedResults.Conflict(new ProblemDetails
                {
                    Title = "Account already exists",
                    Detail = $"An account named '{request.Name!.Trim()}' already exists."
                });
            }

            return TypedResults.CreatedAtRoute(account, "GetAccount", new { id = account.Id });
        });

        return app;
    }
}
