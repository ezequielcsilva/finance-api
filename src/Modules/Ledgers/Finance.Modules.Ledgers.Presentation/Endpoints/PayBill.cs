using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Bills.PayBill;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class PayBill : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bills/{id:guid}/pay", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new PayBillCommand(id, request.Amount, request.AccountId, request.OccurredAtUtc),
                cancellationToken);

            return result.Match(
                transactionId => Results.Ok(new { TransactionId = transactionId }),
                ApiResults.Problem);
        })
        .WithName("PayBill")
        .WithSummary("Pay bill")
        .WithDescription("Records a bill payment by creating a transaction in the specified account.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public decimal Amount { get; init; }
        public Guid AccountId { get; init; }
        public DateTime? OccurredAtUtc { get; init; }
    }
}
