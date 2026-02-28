using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.PlannedTransactions.ExecutePlannedTransaction;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.PlannedTransactions;

internal sealed class ExecutePlannedTransaction : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("planned-transactions/{id:guid}/execute", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(new ExecutePlannedTransactionCommand(id), cancellationToken).ConfigureAwait(false);

            return result.Match(
                transactionId => Results.Ok(new { TransactionId = transactionId }),
                ApiResults.Problem);
        })
        .WithName("ExecutePlannedTransaction")
        .WithSummary("Execute planned transaction")
        .WithDescription("Executes a planned transaction by creating the corresponding ledger transaction and marking it as posted.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
