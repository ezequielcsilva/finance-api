using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Receivables.Application.Receivables.CreateReceivable;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Receivables.Presentation.Endpoints;

internal sealed class CreateReceivable : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("receivables", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateReceivableCommand(
                    request.LedgerId,
                    request.CustomerId,
                    request.Description,
                    request.Amount,
                    request.DueDate,
                    request.IssuedAtUtc),
                cancellationToken).ConfigureAwait(false);

            return result.Match(
                id => Results.Ok(new { Id = id }),
                ApiResults.Problem);
        })
        .WithName("CreateReceivable")
        .WithSummary("Create receivable")
        .WithDescription("Creates a new receivable (invoice) for the specified ledger.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Receivables);
    }

    internal sealed class Request
    {
        public Guid LedgerId { get; init; }
        public Guid CustomerId { get; init; }
        public string Description { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public DateOnly DueDate { get; init; }
        public DateTime IssuedAtUtc { get; init; }
    }
}
