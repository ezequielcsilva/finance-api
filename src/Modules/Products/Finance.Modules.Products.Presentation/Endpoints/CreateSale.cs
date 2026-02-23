using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Products.Application.Sales.CreateSale;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Products.Presentation.Endpoints;

internal sealed class CreateSale : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("sales", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateSaleCommand(
                    request.CustomerId,
                    request.LedgerId,
                    request.OccurredAtUtc,
                    request.PaymentType,
                    request.Notes,
                    request.Items),
                cancellationToken);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateSale")
        .WithSummary("Create sale")
        .WithDescription("Registers a sale with items. Reduces product stock. For debt payment (PaymentType=1), creates a receivable automatically.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Sales);
    }

    internal sealed class Request
    {
        public Guid CustomerId { get; init; }
        public Guid LedgerId { get; init; }
        public DateTime OccurredAtUtc { get; init; }
        public int PaymentType { get; init; }
        public string? Notes { get; init; }
        public IReadOnlyList<SaleItemRequest> Items { get; init; } = [];
    }
}
