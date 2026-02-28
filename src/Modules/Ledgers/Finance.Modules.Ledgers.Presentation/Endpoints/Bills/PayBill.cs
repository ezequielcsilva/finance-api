using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Bills.PayBill;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Bills;

internal sealed class PayBill : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bills/{id:guid}/pay", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new PayBillCommand(id, request.Amount, request.AccountId, request.CategoryId, request.OccurredAtUtc),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("PayBill")
        .WithSummary("Pay bill")
        .WithDescription("Records a bill payment. For checking accounts: creates a real transaction (CategoryId optional). For credit card accounts: creates a planned transaction (CategoryId required); the charge will appear when the planned is executed.")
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
        public Guid? CategoryId { get; init; }
        public DateTime? OccurredAtUtc { get; init; }
    }
}
