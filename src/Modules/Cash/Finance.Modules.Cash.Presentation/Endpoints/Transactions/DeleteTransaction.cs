using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Transactions.DeleteTransaction;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Transactions;

internal sealed class DeleteTransaction : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("cash/transactions/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(new DeleteTransactionCommand(id), cancellationToken);
            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("CashDeleteTransaction")
        .WithSummary("Delete transaction")
        .WithDescription("Permanently deletes a transaction. Associated tags are removed via cascade.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }
}
