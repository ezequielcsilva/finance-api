using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class GetAccounts : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("accounts", async (Guid? ledgerId, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<AccountWithBalanceDto>> result = await sender.Send(new GetAccountsQuery(ledgerId), cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetAccounts")
        .WithSummary("List accounts with balances")
        .WithDescription("Returns all accounts (checking and credit cards) for the tenant with current balance, optionally filtered by ledger. " +
            "balanceProjected = saldo atual + impacto de transações planejadas nos próximos 30 dias (somente contas correntes/poupança; null para cartões). " +
            "For credit cards: creditLimit = limite total; committedLimit = fatura atual + parcelas pendentes; availableLimit = limite disponível.")
        .Produces<IReadOnlyList<AccountWithBalanceDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
