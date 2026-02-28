using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Bills.CreateBill;
using Finance.Modules.Ledgers.Domain.Bills;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Bills;

internal sealed class CreateBill : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bills", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateBillCommand(
                    request.LedgerId,
                    request.Name,
                    request.Amount,
                    request.DueDay,
                    BillFrequency.Monthly,
                    request.Category,
                    request.IsEssential,
                    request.PaymentAccountId),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateBill")
        .WithSummary("Create a bill")
        .WithDescription("Creates a recurring bill (obligation) with due day and payment account.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public int DueDay { get; init; }
        public string Category { get; init; } = string.Empty;
        public bool IsEssential { get; init; }
        public Guid PaymentAccountId { get; init; }
    }
}
