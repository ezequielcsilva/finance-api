using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledger.Application.TransferPlans.GetTransferPlans;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledger.Presentation.Endpoints;

internal sealed class GetTransferPlans : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("transfer-plans", async (IGetTransferPlansHandler handler, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<TransferPlanResponse>> result = await handler.Handle(
                new GetTransferPlansQuery(),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetTransferPlans")
        .WithSummary("List transfer plans")
        .WithDescription("Returns all transfer plans for the tenant.")
        .Produces<IReadOnlyList<TransferPlanResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization()
        .WithTags(Tags.Ledger);
    }
}
