using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Receivables.Presentation.Endpoints;

internal sealed class GetReceivablesAging : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("receivables/aging", async (Guid? ledgerId, DateOnly? asOf, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<ReceivablesAgingResponse> result = await sender.Send(new GetReceivablesAgingQuery(ledgerId, asOf), cancellationToken);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetReceivablesAging")
        .WithSummary("Receivables aging report")
        .WithDescription("Returns aging buckets (0-30, 31-60, 61-90, 90+ days overdue) for open receivables.")
        .Produces<ReceivablesAgingResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Receivables);
    }
}
