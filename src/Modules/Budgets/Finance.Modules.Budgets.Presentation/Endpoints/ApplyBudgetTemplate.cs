using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.BudgetTemplates.ApplyBudgetTemplate;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class ApplyBudgetTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("budgets/templates/{id:guid}/apply", async (
            Guid id,
            ApplyBudgetTemplateRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new ApplyBudgetTemplateCommand(
                id,
                request.Year,
                request.Month,
                request.MonthsAhead,
                request.YearsAhead),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("ApplyBudgetTemplate")
        .WithSummary("Apply template to generate budgets for a period")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}

internal sealed record ApplyBudgetTemplateRequest(int Year, int Month, int MonthsAhead = 0, int YearsAhead = 0);
