using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.FinancialInsights.GetFinancialSummary;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.FinancialInsights;

internal sealed class GetFinancialSummary : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("financial-insights/summary", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<FinancialSummaryResponse?> result = await sender.Send(new GetFinancialSummaryQuery(), cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => response is null ? Results.NotFound() : Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetFinancialSummary")
        .WithSummary("Financial summary")
        .WithDescription(
            "Returns financial summary for dashboard. " +
            "totalBalance = saldo acumulado até hoje (todas as contas). " +
            "monthlyIncome = renda mensal = todas as entradas do mês corrente (exclui transferências). " +
            "totalBalanceProjected = saldo + receitas planejadas 30d - obrigações 30d. " +
            "projectedFreeCash30d = caixa livre projetada (já desconsidera cartões).")
        .Produces<FinancialSummaryResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
