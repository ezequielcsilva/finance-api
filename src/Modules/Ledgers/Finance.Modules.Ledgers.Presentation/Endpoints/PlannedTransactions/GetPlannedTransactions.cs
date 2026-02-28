using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.PlannedTransactions;

internal sealed class GetPlannedTransactions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("planned-transactions", async (DateOnly? from, DateOnly? to, Guid? ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PlannedTransactionResponse>> result = await sender.Send(
                new GetPlannedTransactionsQuery(from, to, ledgerId),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetPlannedTransactions")
        .WithSummary("List planned transactions")
        .WithDescription("Returns planned transactions for the given date range (inclusive). Defaults to last month when from/to omitted. Optional ledger filter. Max range 365 days.")
        .Produces<IReadOnlyList<PlannedTransactionResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
