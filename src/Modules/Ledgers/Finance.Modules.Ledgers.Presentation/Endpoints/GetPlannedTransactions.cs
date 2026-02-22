using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class GetPlannedTransactions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("planned-transactions", async (int year, int month, Guid? ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PlannedTransactionResponse>> result = await sender.Send(
                new GetPlannedTransactionsQuery(year, month, ledgerId),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetPlannedTransactions")
        .WithSummary("List planned transactions")
        .WithDescription("Returns planned transactions for the given year and month, optionally filtered by ledger.")
        .Produces<IReadOnlyList<PlannedTransactionResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
