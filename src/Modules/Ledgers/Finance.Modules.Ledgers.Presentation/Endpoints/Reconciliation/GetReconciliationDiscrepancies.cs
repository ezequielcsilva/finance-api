using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Reconciliation;

internal sealed class GetReconciliationDiscrepancies : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("reconciliation/discrepancies", async (
            ReconciliationDiscrepancyStatus? status,
            Guid? accountId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<ReconciliationDiscrepancyResponse>> result = await sender.Send(
                new GetReconciliationDiscrepanciesQuery(status, accountId),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetReconciliationDiscrepancies")
        .WithSummary("List reconciliation discrepancies")
        .WithDescription("Returns potential duplicates and other discrepancies detected by the reconciliation job.")
        .Produces<IReadOnlyList<ReconciliationDiscrepancyResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
