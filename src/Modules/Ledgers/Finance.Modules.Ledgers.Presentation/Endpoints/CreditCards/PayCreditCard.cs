using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.CreditCards.PayCreditCard;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.CreditCards;

internal sealed class PayCreditCard : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards/{id:guid}/payments", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new PayCreditCardCommand(id, request.Amount, request.OccurredAtUtc, request.Description ?? string.Empty, request.StatementDueDate),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                transferGroupId => Results.Ok(new { TransferGroupId = transferGroupId }),
                ApiResults.Problem);
        })
        .WithName("PayCreditCard")
        .WithSummary("Pay credit card")
        .WithDescription("Creates a payment from the configured payment account to the credit card. Generates two transactions (debit checking, credit card).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public decimal Amount { get; init; }
        public DateTime OccurredAtUtc { get; init; }
        public string? Description { get; init; }
        /// <summary>Fatura sendo paga (evita ambiguidade em pagamento adiantado/atrasado). Se omitido, calculado a partir de OccurredAtUtc e closing/due do cartão.</summary>
        public DateOnly? StatementDueDate { get; init; }
    }
}
