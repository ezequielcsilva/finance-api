using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Ledgers.UpdateLedger;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Ledgers;

internal sealed class UpdateLedger : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("cash/ledgers/{ledgerId:guid}", async (Guid ledgerId, [FromBody] Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new UpdateLedgerCommand(ledgerId, request.Name), cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("CashUpdateLedger")
        .WithSummary("Update ledger")
        .WithDescription("Atualiza o nome do ledger.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
    }
}
