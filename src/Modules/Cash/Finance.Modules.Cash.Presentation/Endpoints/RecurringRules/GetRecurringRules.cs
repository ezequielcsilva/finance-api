using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.RecurringRules;

internal sealed class GetRecurringRules : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/recurring-rules", async (Guid? accountId, Guid? creditCardId, bool? includeInactive, ISender sender, CancellationToken cancellationToken) =>
        {
            var query = new GetRecurringRulesQuery(accountId, creditCardId, includeInactive);
            Result<IReadOnlyList<RecurringRuleDto>> result = await sender.Send(query, cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("CashGetRecurringRules")
        .WithSummary("List recurring rules")
        .WithDescription("Returns recurring rules for the tenant. Use ?accountId or ?creditCardId to filter, ?includeInactive=true to include deactivated rules.")
        .Produces<IReadOnlyList<RecurringRuleDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }
}
