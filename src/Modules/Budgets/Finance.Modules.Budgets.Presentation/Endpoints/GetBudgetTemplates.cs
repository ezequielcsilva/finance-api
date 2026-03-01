using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Budgets.Presentation.Endpoints;

internal sealed class GetBudgetTemplatesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("budgets/templates", async (
            [FromQuery] Guid? ledgerId,
            [FromQuery] bool? active,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new GetBudgetTemplatesQuery(ledgerId, active),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithName("GetBudgetTemplates")
        .WithSummary("List budget templates")
        .Produces<IReadOnlyList<BudgetTemplateDto>>()
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Budgets);
    }
}
