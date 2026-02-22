using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Transfers.CreateTransferPjToPf;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints;

internal sealed class CreateTransferPjToPf : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("transfers/pj-to-pf", async (Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await sender.Send(
                new CreateTransferPjToPfCommand(
                    request.PjAccountId,
                    request.PfAccountId,
                    request.Amount,
                    request.Description,
                    request.OccurredAtUtc,
                    request.TransferKind),
                cancellationToken);

            return result.Match(
                transferGroupId => Results.Ok(new { TransferGroupId = transferGroupId }),
                ApiResults.Problem);
        })
        .WithName("CreateTransferPjToPf")
        .WithSummary("Create transfer from business to personal account")
        .WithDescription("Records a transfer between a business account and a personal account. Creates entries in both accounts.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid PjAccountId { get; init; }

        public Guid PfAccountId { get; init; }

        public decimal Amount { get; init; }

        public string Description { get; init; } = string.Empty;

        public DateTime OccurredAtUtc { get; init; }

        public string TransferKind { get; init; } = string.Empty;
    }
}
