using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Goals.CreateGoal;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Goals;

internal sealed class CreateGoal : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("goals", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateGoalCommand(
                    request.LedgerId,
                    request.Name,
                    request.MonthlyContribution,
                    request.TargetAmount,
                    request.TargetDate,
                    request.IsActive,
                    request.ReserveAccountId,
                    request.DayOfMonth),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateGoal")
        .WithSummary("Create a goal")
        .WithDescription("Creates a financial goal with monthly contribution.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal MonthlyContribution { get; init; }
        public decimal? TargetAmount { get; init; }
        public DateOnly? TargetDate { get; init; }
        public bool IsActive { get; init; } = true;
        public Guid? ReserveAccountId { get; init; }
        public int? DayOfMonth { get; init; }
    }
}
