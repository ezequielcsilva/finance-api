using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.TransferPlans.DeleteTransferPlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.TransferPlans;

internal sealed class DeleteTransferPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("transfer-plans/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new DeleteTransferPlanCommand(id), cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("DeleteTransferPlan")
        .WithSummary("Delete transfer plan")
        .WithDescription("Deletes a transfer plan.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
