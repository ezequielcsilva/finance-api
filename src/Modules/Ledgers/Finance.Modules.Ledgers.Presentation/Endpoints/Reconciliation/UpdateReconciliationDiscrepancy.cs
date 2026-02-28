using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Reconciliation.UpdateReconciliationDiscrepancy;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Reconciliation;

internal sealed class UpdateReconciliationDiscrepancyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("reconciliation/discrepancies/{id:guid}", async (
            Guid id,
            [FromBody] Request request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (request.Status is not (ReconciliationDiscrepancyStatus.Reviewed or ReconciliationDiscrepancyStatus.Resolved))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["status"] = ["Status must be Reviewed (1) or Resolved (2)"]
                });
            }

            Result result = await sender.Send(new UpdateReconciliationDiscrepancyCommand(id, request.Status), cancellationToken).ConfigureAwait(false);
            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("UpdateReconciliationDiscrepancy")
        .WithSummary("Update reconciliation discrepancy status")
        .WithDescription("Marks a discrepancy as Reviewed or Resolved after manual review. Only Pending discrepancies can be updated.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public ReconciliationDiscrepancyStatus Status { get; init; }
    }
}
