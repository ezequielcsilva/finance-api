using Finance.Common.Application.Authorization;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.LedgerPeriods.CloseLedgerPeriod;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.LedgerPeriods;

internal sealed class CloseLedgerPeriod : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("ledgers/{ledgerId:guid}/periods/{year:int}/{month:int}/close", async (
            Guid ledgerId,
            int year,
            int month,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new CloseLedgerPeriodCommand(ledgerId, year, month), cancellationToken).ConfigureAwait(false);
            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("CloseLedgerPeriod")
        .WithSummary("Close ledger period")
        .WithDescription("Locks a ledger period (year/month). No new transactions can be added until reopened. Requires tenant-admin.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .RequireAuthorization(Permissions.PeriodsClose)
        .WithTags(Tags.Ledger);
    }
}
