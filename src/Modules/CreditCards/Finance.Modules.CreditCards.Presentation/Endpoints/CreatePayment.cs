using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Payments.PayCreditCard;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints;

internal sealed class CreatePaymentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards/{id:guid}/payments", async (
            Guid id,
            [FromBody] CreatePaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            PayCreditCardCommand command = new(
                id,
                request.PaymentAccountId,
                request.Amount,
                request.OccurredAtUtc,
                request.Description,
                idempotencyKey);

            Result<Guid> result = await sender.Send(command, cancellationToken);

            return result.Match(
                eventId => Results.Accepted($"/api/v1/credit-cards/{id}/payments", new { EventId = eventId }),
                ApiResults.Problem);
        })
        .WithName("CreateCreditCardPayment")
        .WithSummary("Pay credit card")
        .WithDescription("Publishes PaymentCreatedIntegrationEvent. Cash module creates the debit on paymentAccountId asynchronously.")
        .Produces<object>(StatusCodes.Status202Accepted)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }
}

internal sealed record CreatePaymentRequest(
    Guid PaymentAccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    string? Description);
