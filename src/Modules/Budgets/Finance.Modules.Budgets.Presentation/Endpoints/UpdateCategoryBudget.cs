using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.CategoryBudgets.UpdateCategoryBudget;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class UpdateCategoryBudgetEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("budgets/category-budgets/{id:guid}", async (
            Guid id,
            UpdateCategoryBudgetRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new UpdateCategoryBudgetCommand(
                id,
                request.Amount,
                request.Notes),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("UpdateCategoryBudget")
        .WithSummary("Update category budget")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}

internal sealed record UpdateCategoryBudgetRequest(decimal? Amount, string? Notes);
