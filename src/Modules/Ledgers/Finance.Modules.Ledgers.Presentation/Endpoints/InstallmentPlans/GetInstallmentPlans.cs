using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.InstallmentPlans;

internal sealed class GetInstallmentPlans : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("installment-plans", async (ISender sender, CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<InstallmentPlanResponse>> result = await sender.Send(
                new GetInstallmentPlansQuery(),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetInstallmentPlans")
        .WithSummary("List installment plans")
        .WithDescription("Returns all installment plans for the tenant.")
        .Produces<IReadOnlyList<InstallmentPlanResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }
}
