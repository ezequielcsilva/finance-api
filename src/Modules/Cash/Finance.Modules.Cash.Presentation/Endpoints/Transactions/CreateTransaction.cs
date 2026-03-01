using Finance.Common.Application.Idempotency;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.Transactions.CreateTransaction;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.Transactions;

internal sealed class CreateTransaction : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("cash/transactions", async (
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
                string cacheKey = $"cash:transactions:{tenantId}:{idempotencyKey.Trim()}";
                IdempotencyResult<object>? cached = await idempotency.GetCachedAsync<object>(cacheKey, cancellationToken);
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
                    request.Notes,
                    request.TagIds),
                cancellationToken);

            if (result.IsSuccess)
            {
                object body = new { Id = result.Value };
                if (!string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    Guid tenantId = currentTenant.GetRequiredTenantId();
                    string cacheKey = $"cash:transactions:{tenantId}:{idempotencyKey.Trim()}";
                    await idempotency.SetCachedAsync(cacheKey, new IdempotencyResult<object>(201, body), cancellationToken);
                }
                return Results.Created(new Uri($"/api/v1/cash/transactions/{result.Value}", UriKind.Relative), body);
            }

            return ApiResults.Problem(result);
        })
        .WithName("CashCreateTransaction")
        .WithSummary("Record a transaction (Cash module)")
        .WithDescription("Creates a transaction (income or expense) in the specified account. Optional category and tags. Supports Idempotency-Key header.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        public Guid AccountId { get; init; }

        public decimal Amount { get; init; }

        public string Description { get; init; } = string.Empty;

        public DateTime OccurredAtUtc { get; init; }

        public Guid? CategoryId { get; init; }

        public string? Notes { get; init; }

        public IReadOnlyList<Guid>? TagIds { get; init; }
    }
}
