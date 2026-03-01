using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Pockets.Application.Pockets;
using Finance.Modules.Pockets.Application.Pockets.GetPocketTransactions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Pockets.Presentation.Endpoints;

internal sealed class GetPocketTransactionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("pockets/{id:guid}/transactions", async (
            Guid id,
            DateOnly? from,
            DateOnly? to,
            int? page,
            int? pageSize,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Result<AccountTransactionsResult> result = await sender.Send(
                new GetPocketTransactionsQuery(id, from, to, page ?? 1, pageSize ?? 50),
                cancellationToken);

            return result.Match(response => Results.Ok(response), ApiResults.Problem);
        })
        .WithName("GetPocketTransactions")
        .WithSummary("List pocket transactions")
        .WithDescription("Returns transactions of the pocket's underlying account. Same shape as GET /cash/accounts/{id}/transactions.")
        .Produces<AccountTransactionsResult>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Pockets);
    }
}
