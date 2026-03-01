using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reporting.Presentation.Endpoints;

internal sealed class GetBudgetVsActual : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/budget-vs-actual", async (
            int year,
            int month,
            Guid? ledgerId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<BudgetVsActualResponse> result = await sender.Send(
                new GetBudgetVsActualQuery(year, month, ledgerId),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetBudgetVsActual")
        .WithSummary("Budget vs actual by category")
        .WithDescription("Returns budget vs actual spending per category for the given month. Combines budgets and expense transactions.")
        .Produces<BudgetVsActualResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Reporting);
    }
}
