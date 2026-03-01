using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.BudgetTemplates.CreateBudgetTemplate;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class CreateBudgetTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("budgets/templates", async (
            CreateBudgetTemplateRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new CreateBudgetTemplateCommand(
                request.LedgerId,
                request.CategoryId,
                request.Amount,
                request.CurrencyCode ?? "BRL",
                request.RecurrenceType,
                request.StartYear,
                request.StartMonth,
                request.EndYear,
                request.EndMonth,
                request.IsActive),
                cancellationToken);

            if (result.IsFailure)
            {
                return ApiResults.Problem(result);
            }
            return Results.Created($"/api/v1/budgets/templates/{result.Value}", new { Id = result.Value });
        })
        .WithName("CreateBudgetTemplate")
        .WithSummary("Create budget template")
        .Produces(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}

internal sealed record CreateBudgetTemplateRequest(
    Guid? LedgerId,
    Guid CategoryId,
    decimal Amount,
    string? CurrencyCode,
    string RecurrenceType,
    int StartYear,
    int StartMonth,
    int? EndYear,
    int? EndMonth,
    bool IsActive = true);
