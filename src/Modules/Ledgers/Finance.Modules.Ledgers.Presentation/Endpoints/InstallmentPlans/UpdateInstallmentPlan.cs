using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.InstallmentPlans.UpdateInstallmentPlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.InstallmentPlans;

internal sealed class UpdateInstallmentPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("installment-plans/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateInstallmentPlanCommand(
                    id,
                    request.Description,
                    request.CategoryId,
                    request.TotalAmount,
                    request.InstallmentCount,
                    request.PurchaseDate,
                    request.FirstInstallmentDate),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateInstallmentPlan")
        .WithSummary("Update installment plan")
        .WithDescription("Updates installment plan properties (description, category, total amount, installment count, purchase date, first installment date). AccountId and Kind are immutable. The entity raises InstallmentPlanUpdatedDomainEvent; the outbox/Worker processes it and regenerates planned transactions (removes pending installments and recreates them according to the updated plan).")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public string? Description { get; init; }
        public Guid? CategoryId { get; init; }
        public decimal? TotalAmount { get; init; }
        public int? InstallmentCount { get; init; }
        public DateOnly? PurchaseDate { get; init; }
        public DateOnly? FirstInstallmentDate { get; init; }
    }
}
