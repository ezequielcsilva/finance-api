using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Banks.GetBanks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Banks;

internal sealed class GetBanks : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("banks", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<BankResponse>> result = await sender.Send(new GetBanksQuery(), cancellationToken).ConfigureAwait(false);
            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetBanks")
        .WithSummary("List banks")
        .WithDescription("Returns active banks from the global catalog (not tenant-scoped).")
        .Produces<IReadOnlyList<BankResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
