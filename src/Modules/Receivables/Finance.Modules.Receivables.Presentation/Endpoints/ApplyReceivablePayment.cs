using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Receivables.Application.Receivables.ApplyReceivablePayment;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Receivables.Presentation.Endpoints;

internal sealed class ApplyReceivablePayment : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("receivables/{id:guid}/payments", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new ApplyReceivablePaymentCommand(
                    id,
                    request.Amount,
                    request.OccurredAtUtc,
                    request.DepositAccountId,
                    request.CreateLedgerTransaction),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                paymentId => Results.Ok(new { Id = paymentId }),
                ApiResults.Problem);
        })
        .WithName("ApplyReceivablePayment")
        .WithSummary("Apply payment to receivable")
        .WithDescription("Records a partial or full payment for a receivable. Optionally creates a ledger transaction.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Receivables);
    }

    internal sealed class Request
    {
        public decimal Amount { get; init; }
        public DateTime OccurredAtUtc { get; init; }
        public Guid DepositAccountId { get; init; }
        public bool CreateLedgerTransaction { get; init; } = true;
    }
}
