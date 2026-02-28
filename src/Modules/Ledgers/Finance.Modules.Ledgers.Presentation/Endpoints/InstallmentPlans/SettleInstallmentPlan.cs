using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.InstallmentPlans;

internal sealed class SettleInstallmentPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("installment-plans/{id:guid}/settlements", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new SettleInstallmentPlanCommand(
                    id,
                    request.AccountId,
                    request.SettledAmount,
                    request.DiscountAmount,
                    request.OccurredAtUtc,
                    request.InstallmentNumber),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("SettleInstallmentPlan")
        .WithSummary("Settle installment")
        .WithDescription("Records a settlement (payment) for an installment plan parcel.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid AccountId { get; init; }
        public decimal SettledAmount { get; init; }
        public decimal DiscountAmount { get; init; }
        public DateTime? OccurredAtUtc { get; init; }
        /// <summary>
        /// Número da parcela (1-based). Se omitido, registra amortização extraordinária.
        /// </summary>
        public int? InstallmentNumber { get; init; }
    }
}
