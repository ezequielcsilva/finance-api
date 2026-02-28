using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.CategoryBudgets.GetCategoryBudgets;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.CategoryBudgets;

internal sealed class GetCategoryBudgets : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("category-budgets", async (int year, int month, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<CategoryBudgetResponse>> result = await sender.Send(
                new GetCategoryBudgetsQuery(year, month),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetCategoryBudgets")
        .WithSummary("List category budgets")
        .WithDescription("Returns category budgets for a given year and month.")
        .Produces<IReadOnlyList<CategoryBudgetResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
