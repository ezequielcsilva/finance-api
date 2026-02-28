using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.TransferPlans.GetTransferPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.TransferPlans;

internal sealed class GetTransferPlans : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("transfer-plans", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<TransferPlanResponse>> result = await sender.Send(
                new GetTransferPlansQuery(),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetTransferPlans")
        .WithSummary("List transfer plans")
        .WithDescription("Returns all transfer plans for the tenant.")
        .Produces<IReadOnlyList<TransferPlanResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
