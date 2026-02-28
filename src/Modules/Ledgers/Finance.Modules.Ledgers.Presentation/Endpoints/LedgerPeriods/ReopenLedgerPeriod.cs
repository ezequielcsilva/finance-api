using Finance.Common.Application.Authorization;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.LedgerPeriods.ReopenLedgerPeriod;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.LedgerPeriods;

internal sealed class ReopenLedgerPeriod : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("ledgers/{ledgerId:guid}/periods/{year:int}/{month:int}/reopen", async (
            Guid ledgerId,
            int year,
            int month,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new ReopenLedgerPeriodCommand(ledgerId, year, month), cancellationToken).ConfigureAwait(false);
            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("ReopenLedgerPeriod")
        .WithSummary("Reopen ledger period")
        .WithDescription("Reopens a closed ledger period. New transactions can be added again. Requires tenant-admin.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .RequireAuthorization(Permissions.PeriodsReopen)
        .WithTags(Tags.Ledger);
    }
}
