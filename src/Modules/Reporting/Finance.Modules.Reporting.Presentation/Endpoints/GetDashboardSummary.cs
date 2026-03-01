using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reporting.Presentation.Endpoints;

internal sealed class GetDashboardSummary : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/monthly-summary", async (
            int? year,
            int? month,
            Guid? ledgerId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<DashboardSummaryResponse> result = await sender.Send(
                new GetDashboardSummaryQuery(year, month, ledgerId),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetDashboardMonthlySummary")
        .WithSummary("Dashboard monthly summary")
        .WithDescription("Returns aggregated tenant monthly indicators.")
        .Produces<DashboardSummaryResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Reporting);

        // Backward-compatible alias while clients migrate.
        app.MapGet("dashboard/summary", async (
            int? year,
            int? month,
            Guid? ledgerId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<DashboardSummaryResponse> result = await sender.Send(
                new GetDashboardSummaryQuery(year, month, ledgerId),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetDashboardSummaryLegacy")
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Reporting);
    }
}
