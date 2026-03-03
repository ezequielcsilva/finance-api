using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Reporting.Application.Transactions.ListTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reporting.Presentation.Endpoints;

internal sealed class ListTransactions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/transactions", async (
            Guid? accountId,
            Guid? creditCardId,
            DateOnly? from,
            DateOnly? to,
            string? type,
            Guid? categoryId,
            int? page,
            int? pageSize,
            bool? includePlanned,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<ListTransactionsResponse> result = await sender.Send(
                new ListTransactionsQuery(
                    accountId,
                    creditCardId,
                    from,
                    to,
                    type,
                    categoryId,
                    page ?? 1,
                    pageSize ?? 20,
                    includePlanned ?? true),
                cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("ListDashboardTransactions")
        .WithSummary("Timeline de transações")
        .WithDescription("Retorna transações reais e planejadas (recorrências e faturas) ordenadas por data, com paginação. Filtros: ?type=Income|Outcome (tipo de lançamento), ?categoryId={guid}.")
        .Produces<ListTransactionsResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Reporting);
    }
}
