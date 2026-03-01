using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Transactions.UpdateTransactionCategory;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Transactions;

internal sealed class UpdateTransactionCategory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("cash/transactions/{id:guid}/category", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateTransactionCategoryCommand(id, request.CategoryId),
                cancellationToken);

            return result.Match(() => Results.NoContent(), ApiResults.Problem);
        })
        .WithName("CashUpdateTransactionCategory")
        .WithSummary("Update transaction category")
        .WithDescription("Sets or clears the category of a transaction. Cannot reclassify transfer transactions.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public Guid? CategoryId { get; init; }
    }
}
