using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Payments.GetPayments;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints;

internal sealed class GetPaymentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("credit-cards/{id:guid}/payments", async (
            Guid id,
            DateOnly? from,
            DateOnly? to,
            Guid? statementId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PaymentDto>> result = await sender.Send(
                new GetPaymentsQuery(id, from, to, statementId),
                cancellationToken);

            return result.Match(
                payments => Results.Ok(payments),
                ApiResults.Problem);
        })
        .WithName("GetCreditCardPayments")
        .WithSummary("List card payments")
        .WithDescription("Returns payments for the card. Optional: ?from, ?to (date range), ?statementId (filter by fatura). Default range: last 2 years.")
        .Produces<IReadOnlyList<PaymentDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }
}
