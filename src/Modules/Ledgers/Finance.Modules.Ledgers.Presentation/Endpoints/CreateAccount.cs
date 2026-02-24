using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class CreateAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("accounts", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateAccountCommand(
                    request.LedgerId,
                    request.Name,
                    request.AccountNumber,
                    request.Bank,
                    request.Agency,
                    request.InitialBalance),
                cancellationToken);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateAccount")
        .WithSummary("Create an account")
        .WithDescription("Creates an account linked to an existing ledger. Optional: bank (banco), agency (agência), initialBalance (saldo inicial).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }

        public string Name { get; init; } = string.Empty;

        public string AccountNumber { get; init; } = string.Empty;

        public string? Bank { get; init; }

        public string? Agency { get; init; }

        public decimal? InitialBalance { get; init; }
    }
}
