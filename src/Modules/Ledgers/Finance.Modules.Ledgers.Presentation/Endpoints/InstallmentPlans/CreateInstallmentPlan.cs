using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.InstallmentPlans;

internal sealed class CreateInstallmentPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("installment-plans", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateInstallmentPlanCommand(
                    request.AccountId,
                    request.Kind,
                    request.Description,
                    request.CategoryId,
                    request.TotalAmount,
                    request.InstallmentCount,
                    request.PurchaseDate,
                    request.FirstInstallmentDate),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateInstallmentPlan")
        .WithSummary("Create installment plan")
        .WithDescription("Creates an installment plan (`CreditCardPurchase` or `DebtFinancing`). PurchaseDate and FirstInstallmentDate are optional: if omitted, PurchaseDate defaults to today and FirstInstallmentDate is calculated (for credit cards: from ClosingDay/DueDay; for others: same as PurchaseDate). These fields can be edited later. The entity raises InstallmentPlanCreatedDomainEvent; the outbox/Worker processes it and generates planned transactions (may be a short delay). For plans created before this, use POST installment-plans/{id}/generate-planned-transactions.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid AccountId { get; init; }
        public InstallmentPlanKind Kind { get; init; } = InstallmentPlanKind.CreditCardPurchase;
        public string Description { get; init; } = string.Empty;
        public Guid? CategoryId { get; init; }
        public decimal TotalAmount { get; init; }
        public int InstallmentCount { get; init; }
        public DateOnly? PurchaseDate { get; init; }
        public DateOnly? FirstInstallmentDate { get; init; }
    }
}
