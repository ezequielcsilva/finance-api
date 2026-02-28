using Finance.Common.Application.Idempotency;
using Finance.Common.Application.Tenancy;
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

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Transfers;

internal sealed class CreateTransferPjToPf : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("transfers/pj-to-pf", async (
            Request request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            ISender sender,
            IIdempotencyService idempotency,
            ICurrentTenant currentTenant,
            CancellationToken cancellationToken) =>
        {
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
            {
                Guid tenantId = currentTenant.GetRequiredTenantId();
                string cacheKey = $"transfers:pj-to-pf:{tenantId}:{idempotencyKey.Trim()}";
                IdempotencyResult<object>? cached = await idempotency.GetCachedAsync<object>(cacheKey, cancellationToken).ConfigureAwait(false);
                if (cached is not null)
                {
                    return Results.Json(cached.Body, statusCode: cached.StatusCode);
                }
            }

            Result<Guid> result = await sender.Send(
                new CreateTransferPjToPfCommand(
                    request.PjAccountId,
                    request.PfAccountId,
                    request.Amount,
                    request.Description,
                    request.OccurredAtUtc,
                    request.TransferKind),
                cancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                object body = new { TransferGroupId = result.Value };
                if (!string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    Guid tenantId = currentTenant.GetRequiredTenantId();
                    string cacheKey = $"transfers:pj-to-pf:{tenantId}:{idempotencyKey.Trim()}";
                    await idempotency.SetCachedAsync(cacheKey, new IdempotencyResult<object>(200, body), cancellationToken).ConfigureAwait(false);
                }
                return Results.Ok(body);
            }

            return ApiResults.Problem(result);
        })
        .WithName("CreateTransferPjToPf")
        .WithSummary("Create transfer from business to personal account")
        .WithDescription("Records a transfer between a business account and a personal account. Supports Idempotency-Key header for safe retries.")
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
