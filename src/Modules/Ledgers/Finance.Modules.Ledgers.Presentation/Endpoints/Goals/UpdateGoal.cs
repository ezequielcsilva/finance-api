using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Goals.UpdateGoal;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Goals;

internal sealed class UpdateGoal : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("goals/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateGoalCommand(
                    id,
                    request.Name,
                    request.MonthlyContribution,
                    request.TargetAmount,
                    request.TargetDate,
                    request.IsActive,
                    request.ReserveAccountId,
                    request.DayOfMonth),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateGoal")
        .WithSummary("Update a goal")
        .WithDescription("Updates goal properties.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public decimal? MonthlyContribution { get; init; }
        public decimal? TargetAmount { get; init; }
        public DateOnly? TargetDate { get; init; }
        public bool? IsActive { get; init; }
        public Guid? ReserveAccountId { get; init; }
        public int? DayOfMonth { get; init; }
    }
}
