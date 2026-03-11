using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Transactions.GetTransaction;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Transactions;

internal sealed class GetTransaction : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("cash/transactions/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<TransactionDetailDto?> result = await sender.Send(new GetTransactionQuery(id), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("CashGetTransaction")
        .WithSummary("Get transaction by id")
        .WithDescription("Retorna detalhes da transação (id, accountId, amount, description, occurredAtUtc, categoryId, transferGroupId, transferKind, notes, tagIds).")
        .Produces<TransactionDetailDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithMetadata(new RequireLedgerAttribute())
        .WithTags(Tags.Cash);
    }
}
