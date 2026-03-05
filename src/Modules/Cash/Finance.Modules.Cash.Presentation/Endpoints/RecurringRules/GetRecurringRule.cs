using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.RecurringRules.GetRecurringRule;
using Finance.Modules.Cash.Application.RecurringRules.GetRecurringRules;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.RecurringRules;

internal sealed class GetRecurringRule : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/recurring-rules/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<RecurringRuleDto?> result = await sender.Send(new GetRecurringRuleQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("CashGetRecurringRule")
        .WithSummary("Get recurring rule by id")
        .WithDescription("Retorna detalhes da regra de recorrência (id, accountId, creditCardId, amount, description, frequency, startDateUtc, endDateUtc, dayOfWeek, dayOfMonth, monthOfYear, categoryId, notes, isActive, nextOccurrenceUtc).")
        .Produces<RecurringRuleDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }
}
