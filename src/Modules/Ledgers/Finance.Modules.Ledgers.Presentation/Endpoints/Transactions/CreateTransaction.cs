using Finance.Common.Application.Idempotency;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Ledgers.Presentation.Endpoints.Transactions;

internal sealed class CreateTransaction : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("transactions", async (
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
                string cacheKey = $"transactions:{tenantId}:{idempotencyKey.Trim()}";
                IdempotencyResult<object>? cached = await idempotency.GetCachedAsync<object>(cacheKey, cancellationToken).ConfigureAwait(false);
                if (cached is not null)
                {
                    return Results.Json(cached.Body, statusCode: cached.StatusCode);
                }
            }

            Result<Guid> result = await sender.Send(
                new CreateTransactionCommand(
                    request.AccountId,
                    request.Amount,
                    request.Description,
                    request.OccurredAtUtc,
                    request.CategoryId,
                    request.CostCenterId,
                    request.Tags),
                cancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                object body = new { Id = result.Value };
                if (!string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    Guid tenantId = currentTenant.GetRequiredTenantId();
                    string cacheKey = $"transactions:{tenantId}:{idempotencyKey.Trim()}";
                    await idempotency.SetCachedAsync(cacheKey, new IdempotencyResult<object>(200, body), cancellationToken).ConfigureAwait(false);
                }
                return Results.Ok(body);
            }

            return ApiResults.Problem(result);
        })
        .WithName("CreateTransaction")
        .WithSummary("Record a transaction")
        .WithDescription("Creates a transaction (income or expense) in the specified account. Optional category. Supports Idempotency-Key header for safe retries.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Ledger);
    }

    internal sealed class Request
    {
        public Guid AccountId { get; init; }

        public decimal Amount { get; init; }

        public string Description { get; init; } = string.Empty;

        public DateTime OccurredAtUtc { get; init; }

        public Guid? CategoryId { get; init; }

        public Guid? CostCenterId { get; init; }

        public string? Tags { get; init; }
    }
}
