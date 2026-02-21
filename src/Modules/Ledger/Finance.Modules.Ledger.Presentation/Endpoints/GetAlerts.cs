using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledger.Application.FinancialInsights.GetAlerts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledger.Presentation.Endpoints;

internal sealed class GetAlerts : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("alerts", async (IGetAlertsHandler handler, CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(new GetAlertsQuery(), cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetAlerts")
        .WithSummary("Get active alerts")
        .WithDescription("Returns deterministic financial alerts for the current tenant.")
        .Produces<GetAlertsResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization()
        .WithTags(Tags.Ledger);
    }
}
