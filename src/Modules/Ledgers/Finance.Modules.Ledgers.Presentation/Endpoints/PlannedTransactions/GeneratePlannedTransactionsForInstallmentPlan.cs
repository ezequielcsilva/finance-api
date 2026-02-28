using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.PlannedTransactions;

internal sealed class GeneratePlannedTransactionsForInstallmentPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("installment-plans/{id:guid}/generate-planned-transactions", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<GeneratePlannedTransactionsForInstallmentPlanResponse> result = await sender.Send(
                new GeneratePlannedTransactionsForInstallmentPlanCommand(id),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GeneratePlannedTransactionsForInstallmentPlan")
        .WithSummary("Generate planned transactions for installment plan")
        .WithDescription("Generates planned transactions for all installments of the plan. Use this for plans created before automatic generation was enabled, so they appear in lançamentos, dashboard and card limit.")
        .Produces<GeneratePlannedTransactionsForInstallmentPlanResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
