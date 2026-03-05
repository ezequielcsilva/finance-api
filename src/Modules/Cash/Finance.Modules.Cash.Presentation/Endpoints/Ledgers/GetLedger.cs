using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Ledgers.GetLedger;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Ledgers;

internal sealed class GetLedger : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/ledgers/{ledgerId:guid}", async (Guid ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<LedgerDetailDto?> result = await sender.Send(new GetLedgerQuery(ledgerId), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("CashGetLedger")
        .WithSummary("Get ledger by id")
        .WithDescription("Retorna detalhes do ledger (id, name, type, businessEntityId, createdAtUtc).")
        .Produces<LedgerDetailDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }
}
