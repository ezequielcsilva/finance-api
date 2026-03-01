using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.CreditCards.Application.Charges.CreateParceledCharge;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.CreditCards.Presentation.Endpoints.Charges;

internal sealed class CreateParceledChargeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-cards/{id:guid}/charges/parceled", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<CreateParceledChargeResult> result = await sender.Send(
                new CreateParceledChargeCommand(
                    id,
                    request.TotalAmount,
                    request.InstallmentCount,
                    request.Description,
                    request.FirstOccurredAtUtc,
                    request.CategoryId,
                    request.Notes),
                cancellationToken);

            return result.Match(
                data => Results.Created(
                    $"/api/v1/credit-cards/{id}/charges/parceled",
                    new { data.InstallmentGroupId, data.ChargeIds }),
                ApiResults.Problem);
        })
        .WithName("CreditCardsCreateParceledCharge")
        .WithSummary("Create a parceled charge on a credit card")
        .WithDescription("Creates multiple charges (one per installment) with the same InstallmentGroupId. Each installment is assigned to the statement of its corresponding month. Amount must be negative.")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.CreditCards);
    }

    internal sealed class Request
    {
        public decimal TotalAmount { get; init; }
        public int InstallmentCount { get; init; }
        public string? Description { get; init; }
        public DateTime FirstOccurredAtUtc { get; init; }
        public Guid? CategoryId { get; init; }
        public string? Notes { get; init; }
    }
}
