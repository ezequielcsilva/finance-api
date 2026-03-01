using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.RecurringRules.UpdateRecurringRule;
using Finance.Modules.Cash.Domain.Recurring;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.RecurringRules;

internal sealed class UpdateRecurringRule : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("cash/recurring-rules/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateRecurringRuleCommand(
                    id,
                    request.Amount,
                    request.Description,
                    request.Frequency,
                    request.EndDateUtc,
                    request.DayOfWeek,
                    request.DayOfMonth,
                    request.MonthOfYear,
                    request.CategoryId,
                    request.Notes,
                    request.IsActive),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("CashUpdateRecurringRule")
        .WithSummary("Update recurring rule")
        .WithDescription("Updates a recurring rule. All fields are optional; only provided fields are updated.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public decimal? Amount { get; init; }
        public string? Description { get; init; }
        public RecurrenceFrequency? Frequency { get; init; }
        public DateTime? EndDateUtc { get; init; }
        public int? DayOfWeek { get; init; }
        public int? DayOfMonth { get; init; }
        public int? MonthOfYear { get; init; }
        public Guid? CategoryId { get; init; }
        public string? Notes { get; init; }
        public bool? IsActive { get; init; }
    }
}
