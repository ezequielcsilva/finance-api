using Finance.Common.Domain;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Analytics.Presentation.Endpoints;

internal sealed class GetDashboardSummary : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/summary", async (IGetDashboardSummaryHandler handler, CancellationToken cancellationToken) =>
        {
            Result<DashboardSummaryResponse> result = await handler.Handle(
                new GetDashboardSummaryQuery(),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetDashboardSummary")
        .WithSummary("Dashboard summary")
        .WithDescription("Returns aggregated tenant indicators: balance, income/expense totals, etc.")
        .Produces<DashboardSummaryResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization()
        .WithTags(Tags.Analytics);
    }
}
