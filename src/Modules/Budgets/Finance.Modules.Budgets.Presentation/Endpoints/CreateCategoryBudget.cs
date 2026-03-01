using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.CategoryBudgets.CreateCategoryBudget;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class CreateCategoryBudgetEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("budgets/category-budgets", async (
            CreateCategoryBudgetRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new CreateCategoryBudgetCommand(
                request.LedgerId,
                request.CategoryId,
                request.Year,
                request.Month,
                request.Amount,
                request.CurrencyCode ?? "BRL",
                request.Notes,
                request.Replicate == null ? null : new ReplicateRequest(request.Replicate.Type, request.Replicate.Count)),
                cancellationToken);

            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }
            return Results.Created($"/api/v1/budgets/category-budgets/{result.Value}", new { Id = result.Value });
        })
        .WithName("CreateCategoryBudget")
        .WithSummary("Create category budget with optional replication")
        .Produces(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}

internal sealed record CreateCategoryBudgetRequest(
    Guid? LedgerId,
    Guid CategoryId,
    int Year,
    int Month,
    decimal Amount,
    string? CurrencyCode,
    string? Notes,
    ReplicateRequestDto? Replicate);

internal sealed record ReplicateRequestDto(string Type, int? Count);
