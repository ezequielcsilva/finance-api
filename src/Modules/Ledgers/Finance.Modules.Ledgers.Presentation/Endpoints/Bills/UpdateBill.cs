using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Bills.UpdateBill;
using Finance.Modules.Ledgers.Domain.Bills;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Bills;

internal sealed class UpdateBill : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("bills/{id:guid}", async (Guid id, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result result = await sender.Send(
                new UpdateBillCommand(
                    id,
                    request.Name,
                    request.Amount,
                    request.DueDay,
                    request.Frequency,
                    request.Category,
                    request.IsEssential,
                    request.PaymentAccountId),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpdateBill")
        .WithSummary("Update bill")
        .WithDescription("Updates bill properties.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public decimal? Amount { get; init; }
        public int? DueDay { get; init; }
        public BillFrequency? Frequency { get; init; }
        public string? Category { get; init; }
        public bool? IsEssential { get; init; }
        public Guid? PaymentAccountId { get; init; }
    }
}
