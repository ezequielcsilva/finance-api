using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.CostCenters.GetCostCenters;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.CostCenters;

internal sealed class GetCostCenters : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cost-centers", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<CostCenterResponse>> result = await sender.Send(new GetCostCentersQuery(), cancellationToken).ConfigureAwait(false);
            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetCostCenters")
        .WithSummary("List cost centers")
        .WithDescription("Returns all cost centers for the tenant. Used for classification of transactions.")
        .Produces<IReadOnlyList<CostCenterResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
