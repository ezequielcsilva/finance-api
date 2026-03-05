using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplate;
using Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class GetBudgetTemplateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("budgets/templates/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<BudgetTemplateDto?> result = await sender.Send(new GetBudgetTemplateQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("GetBudgetTemplate")
        .WithSummary("Get budget template by id")
        .WithDescription("Retorna detalhes do template de orçamento (id, ledgerId, categoryId, amount, currencyCode, recurrenceType, startYear, startMonth, endYear, endMonth, isActive).")
        .Produces<BudgetTemplateDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}
