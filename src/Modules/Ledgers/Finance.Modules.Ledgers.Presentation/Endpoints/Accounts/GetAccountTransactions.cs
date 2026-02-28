using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Transactions.GetAccountTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Accounts;

internal sealed class GetAccountTransactions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("accounts/{id:guid}/transactions", async (
            Guid id,
            DateOnly? from,
            DateOnly? to,
            int? page,
            int? pageSize,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<GetAccountTransactionsResponse> result = await sender.Send(
                new GetAccountTransactionsQuery(
                    id,
                    from,
                    to,
                    page ?? 1,
                    pageSize ?? 50),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetAccountTransactions")
        .WithSummary("List account transactions")
        .WithDescription("Returns paginated transactions for an account, optionally filtered by date range.")
        .Produces<GetAccountTransactionsResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
