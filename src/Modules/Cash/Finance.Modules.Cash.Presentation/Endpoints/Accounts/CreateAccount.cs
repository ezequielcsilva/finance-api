using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Accounts.CreateAccount;
using Finance.Modules.Cash.Domain.Accounts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Accounts;

internal sealed class CreateAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("cash/accounts", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateAccountCommand(
                    request.LedgerId,
                    request.Name,
                    request.AccountNumber,
                    request.AccountType,
                    request.BankId,
                    request.Agency,
                    request.InitialBalance),
                cancellationToken);

            return result.Match(
                id => Results.Created($"/api/v1/cash/accounts/{id}", new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CashCreateAccount")
        .WithSummary("Create an account (Cash module)")
        .WithDescription("Creates a cash account. AccountType: 0=Checking, 1=Savings, 2=Investment.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string AccountNumber { get; init; } = string.Empty;
        public AccountType AccountType { get; init; } = AccountType.Checking;
        public Guid? BankId { get; init; }
        public string? Agency { get; init; }
        public decimal? InitialBalance { get; init; }
    }
}
