using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Charges.CreateCharge;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Charges;

internal sealed class CreateChargeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards/{id:guid}/charges", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateChargeCommand(
                    id,
                    request.Amount,
                    request.Description,
                    request.OccurredAtUtc,
                    request.CategoryId,
                    request.Notes,
                    request.InstallmentGroupId,
                    request.InstallmentIndex,
                    request.InstallmentCount),
                cancellationToken);

            return result.Match(
                chargeId => Results.Created($"/api/v1/credit-cards/{id}/charges/{chargeId}", new { Id = chargeId }),
                ApiResults.Problem);
        })
        .WithName("CreditCardsCreateCharge")
        .WithSummary("Create a charge on a credit card")
        .WithDescription("Resolves statement by occurredAtUtc and creates charge. Amount must be <= 0.")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }

    internal sealed class Request
    {
        public decimal Amount { get; init; }
        public string? Description { get; init; }
        public DateTime OccurredAtUtc { get; init; }
        public Guid? CategoryId { get; init; }
        public string? Notes { get; init; }
        public Guid? InstallmentGroupId { get; init; }
        public int? InstallmentIndex { get; init; }
        public int? InstallmentCount { get; init; }
    }
}
