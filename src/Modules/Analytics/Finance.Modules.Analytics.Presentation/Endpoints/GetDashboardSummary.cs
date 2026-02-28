using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Analytics.Presentation.Endpoints;

internal sealed class GetDashboardSummary : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/summary", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<DashboardSummaryResponse> result = await sender.Send(
                new GetDashboardSummaryQuery(),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetDashboardSummary")
        .WithSummary("Dashboard summary")
        .WithDescription("Returns aggregated tenant indicators: balance, income/expense totals, etc.")
        .Produces<DashboardSummaryResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Analytics);
    }
}
