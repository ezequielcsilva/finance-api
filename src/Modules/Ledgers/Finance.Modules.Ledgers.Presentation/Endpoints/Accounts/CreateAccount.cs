using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Domain.Accounts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Accounts;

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
                    request.AccountType,
                    request.BankId,
                    request.Agency,
                    request.InitialBalance,
                    request.ClosingDay,
                    request.DueDay,
                    request.PaymentAccountId,
                    request.CreditLimit),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateAccount")
        .WithSummary("Create an account")
        .WithDescription("Creates an account linked to an existing ledger. accountType: 0=Checking, 1=CreditCard, 2=Savings, 3=Investment (default 0). " +
            "When accountType=1, closingDay, dueDay and paymentAccountId are required. Optional: bankId, agency, initialBalance (non-credit-card only), creditLimit (credit-card only).")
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
        /// <summary>0=Checking, 1=CreditCard, 2=Savings, 3=Investment. Default: 0.</summary>
        public AccountType AccountType { get; init; } = AccountType.Checking;
        public Guid? BankId { get; init; }
        public string? Agency { get; init; }
        public decimal? InitialBalance { get; init; }
        public int? ClosingDay { get; init; }
        public int? DueDay { get; init; }
        public Guid? PaymentAccountId { get; init; }
        public decimal? CreditLimit { get; init; }
    }
}
