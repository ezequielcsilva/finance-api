using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Accounts.CreateCreditCardAccount;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class CreateCreditCardAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("accounts/credit-card", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateCreditCardAccountCommand(
                    request.LedgerId,
                    request.Name,
                    request.AccountNumber,
                    request.ClosingDay,
                    request.DueDay,
                    request.PaymentAccountId,
                    request.CreditLimit,
                    request.BankId,
                    request.Agency),
                cancellationToken);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateCreditCardAccount")
        .WithSummary("Create credit card account")
        .WithDescription("Creates a credit card account with closing day, due day and payment account.")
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
        public int ClosingDay { get; init; }
        public int DueDay { get; init; }
        public Guid PaymentAccountId { get; init; }
        public decimal? CreditLimit { get; init; }
        public Guid? BankId { get; init; }
        public string? Agency { get; init; }
    }
}
