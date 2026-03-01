using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reporting.Presentation.Endpoints;

internal sealed class GetDashboardByCategory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/by-category", async (
            int? year,
            int? month,
            Guid? ledgerId,
            string? type,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<DashboardByCategoryResponse> result = await sender.Send(
                new GetDashboardByCategoryQuery(year, month, ledgerId, type),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetDashboardByCategory")
        .WithSummary("Dashboard by category")
        .WithDescription("Returns category aggregation. type=expense|income filters by amount sign.")
        .Produces<DashboardByCategoryResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Reporting);
    }
}
