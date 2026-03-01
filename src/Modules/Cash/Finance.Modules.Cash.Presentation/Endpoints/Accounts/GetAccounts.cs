using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Accounts.GetAccounts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Accounts;

internal sealed class GetAccounts : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/accounts", async (Guid? ledgerId, bool? includePockets, ISender sender, CancellationToken cancellationToken) =>
        {
            var query = new GetAccountsQuery(ledgerId, includePockets ?? false);
            Result<IReadOnlyList<AccountWithBalanceDto>> result = await sender.Send(query, cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("CashGetAccounts")
        .WithSummary("List accounts with balances (Cash module)")
        .WithDescription("Returns accounts for the tenant with current balance. By default excludes Pocket accounts. Use ?includePockets=true to include them. Optional ?ledgerId to filter by ledger.")
        .Produces<IReadOnlyList<AccountWithBalanceDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }
}
