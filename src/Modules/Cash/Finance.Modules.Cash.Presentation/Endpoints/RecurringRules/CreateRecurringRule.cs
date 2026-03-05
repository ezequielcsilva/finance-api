using Finance.Common.Application.Idempotency;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Cash.Application.RecurringRules.CreateRecurringRule;
using Finance.Modules.Cash.Domain.Recurring;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Cash.Presentation.Endpoints.RecurringRules;

internal sealed class CreateRecurringRule : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("cash/recurring-rules", async (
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
                string cacheKey = $"cash:recurring-rules:{tenantId}:{idempotencyKey.Trim()}";
                IdempotencyResult<object>? cached = await idempotency.GetCachedAsync<object>(cacheKey, cancellationToken);
                if (cached is not null)
                {
                    return Results.Json(cached.Body, statusCode: cached.StatusCode);
                }
            }

            Result<Guid> result = await sender.Send(
                new CreateRecurringRuleCommand(
                    request.AccountId,
                    request.CreditCardId,
                    request.Amount,
                    request.Description,
                    request.Frequency,
                    request.StartDateUtc,
                    request.EndDateUtc,
                    request.DayOfWeek,
                    request.DayOfMonth,
                    request.MonthOfYear,
                    request.CategoryId,
                    request.Notes),
                cancellationToken);

            if (result.IsSuccess)
            {
                object body = new { Id = result.Value };
                if (!string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    Guid tenantId = currentTenant.GetRequiredTenantId();
                    string cacheKey = $"cash:recurring-rules:{tenantId}:{idempotencyKey.Trim()}";
                    await idempotency.SetCachedAsync(cacheKey, new IdempotencyResult<object>(201, body), cancellationToken);
                }
                return Results.Created(new Uri($"/api/v1/cash/recurring-rules/{result.Value}", UriKind.Relative), body);
            }

            return ApiResults.Problem(result);
        })
        .WithName("CashCreateRecurringRule")
        .WithSummary("Create recurring rule")
        .WithDescription("Creates a recurring rule that generates transactions automatically. The job runs daily at 06:00 UTC. Supports Idempotency-Key header to avoid duplicates on retry.")
        .Produces<object>(StatusCodes.Status201Created, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Cash);
    }

    internal sealed class Request
    {
        /// <summary>Obrigatório para recorrência em conta. Use accountId OU creditCardId.</summary>
        public Guid? AccountId { get; init; }
        /// <summary>Obrigatório para recorrência em cartão de crédito. Use accountId OU creditCardId.</summary>
        public Guid? CreditCardId { get; init; }
        public decimal Amount { get; init; }
        public string Description { get; init; } = string.Empty;
        public RecurrenceFrequency Frequency { get; init; }
        public DateTime StartDateUtc { get; init; }
        public DateTime? EndDateUtc { get; init; }
        public int? DayOfWeek { get; init; }
        public int? DayOfMonth { get; init; }
        public int? MonthOfYear { get; init; }
        public Guid? CategoryId { get; init; }
        public string? Notes { get; init; }
    }
}
