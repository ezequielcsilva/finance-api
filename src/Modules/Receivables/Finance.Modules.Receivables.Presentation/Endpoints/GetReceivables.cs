using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Receivables.Application.Receivables.GetReceivables;
using Finance.Modules.Receivables.Domain.Receivables;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Receivables.Presentation.Endpoints;

internal sealed class GetReceivables : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("receivables", async (
            Guid? ledgerId,
            int? status,
            DateOnly? dueFrom,
            DateOnly? dueTo,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            ReceivableStatus? statusFilter = status.HasValue ? (ReceivableStatus?)status.Value : null;
            Result<IReadOnlyList<ReceivableResponse>> result = await sender.Send(
                new GetReceivablesQuery(ledgerId, statusFilter, dueFrom, dueTo),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                response => Results.Ok(response),
                ApiResults.Problem);
        })
        .WithName("GetReceivables")
        .WithSummary("List receivables")
        .WithDescription("Returns receivables filtered by ledger, status and due date range.")
        .Produces<IReadOnlyList<ReceivableResponse>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Receivables);
    }
}
