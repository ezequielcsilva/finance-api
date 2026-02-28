using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.TransferPlans.CreateTransferPlan;
using Finance.Modules.Ledgers.Domain.TransferPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.TransferPlans;

internal sealed class CreateTransferPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("transfer-plans", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateTransferPlanCommand(
                    request.FromLedgerId,
                    request.ToLedgerId,
                    TransferPlanRuleType.DayOfMonth,
                    request.DayOfMonth,
                    TransferPlanAmountType.Fixed,
                    request.FixedAmount,
                    request.TransferKind,
                    request.IsEnabled),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateTransferPlan")
        .WithSummary("Create transfer plan")
        .WithDescription("Creates a recurring transfer plan from business to personal ledger.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid FromLedgerId { get; init; }
        public Guid ToLedgerId { get; init; }
        public int DayOfMonth { get; init; }
        public decimal FixedAmount { get; init; }
        public string TransferKind { get; init; } = string.Empty;
        public bool IsEnabled { get; init; } = true;
    }
}
