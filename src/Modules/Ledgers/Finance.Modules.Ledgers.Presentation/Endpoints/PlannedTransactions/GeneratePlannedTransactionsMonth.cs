using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateMonth;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.PlannedTransactions;

internal sealed class GeneratePlannedTransactionsMonth : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("planned-transactions/generate-month", async (int year, int month, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<GenerateMonthResponse> result = await sender.Send(
                new GenerateMonthCommand(year, month),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GeneratePlannedTransactionsMonth")
        .WithSummary("Generate planned transactions for month")
        .WithDescription("Generates planned transactions from bills, installment plans, transfer plans and goals for the given year/month. Idempotent.")
        .Produces<GenerateMonthResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
