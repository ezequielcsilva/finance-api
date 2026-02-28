using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Ledgers.GetLedgers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Ledgers;

internal sealed class GetLedgers : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("ledgers", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<LedgerResponse>> result = await sender.Send(new GetLedgersQuery(), cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetLedgers")
        .WithSummary("List ledgers")
        .WithDescription("Returns all ledgers for the tenant (PF and PJ).")
        .Produces<IReadOnlyList<LedgerResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
