using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Goals.ReserveTransfers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Goals;

internal sealed class CreateGoalReserveTransfer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("goals/{goalId:guid}/reserve-transfers", async (
            Guid goalId,
            Request request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<CreateGoalReserveTransferResponse> result = await sender.Send(
                new CreateGoalReserveTransferCommand(
                    goalId,
                    request.FromAccountId,
                    request.Amount,
                    request.OccurredAtUtc,
                    request.Description),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Json(response, statusCode: StatusCodes.Status201Created),
                ApiResults.Problem);
        })
        .WithName("CreateGoalReserveTransfer")
        .WithSummary("Create reserve transfer (aporte) into goal")
        .WithDescription(
            "Registers an aporte (real transfer) into a goal's reserve account. Creates two transactions (debit from fromAccountId, credit to reserveAccountId) linked by transferGroupId with transferKind=GoalReserve. Both accounts must belong to the goal's ledger. The goal must have reserveAccountId configured.")
        .Produces<CreateGoalReserveTransferResponse>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid FromAccountId { get; init; }
        public decimal Amount { get; init; }
        public DateTime OccurredAtUtc { get; init; }
        public string? Description { get; init; }
    }
}
