using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.FinancialInsights.GetAlerts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Alerts;

internal sealed class GetAlerts : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("alerts", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<GetAlertsResponse> result = await sender.Send(new GetAlertsQuery(), cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetAlerts")
        .WithSummary("Get active alerts")
        .WithDescription("Returns deterministic financial alerts for the current tenant.")
        .Produces<GetAlertsResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
