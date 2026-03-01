using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.CategoryBudgets.GetCategoryBudgets;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class GetCategoryBudgetsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("budgets/category-budgets", async (
            [FromQuery] int year,
            [FromQuery] int month,
            [FromQuery] Guid? ledgerId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new GetCategoryBudgetsQuery(year, month, ledgerId),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetCategoryBudgets")
        .WithSummary("List category budgets for a month")
        .Produces<IReadOnlyList<CategoryBudgetDto>>()
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}
