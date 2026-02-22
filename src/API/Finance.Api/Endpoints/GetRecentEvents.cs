using Finance.Common.Application.EventLog;
using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class GetRecentEvents : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("events/recent", async (
            IEventLogQuery query,
            ICurrentTenant currentTenant,
            int? limit,
            string? prefix,
            DateTimeOffset? sinceUtc,
            CancellationToken cancellationToken) =>
        {
            Guid tenantId = currentTenant.GetRequiredTenantId();
            int effectiveLimit = Math.Clamp(limit ?? 200, 1, 500);

            IReadOnlyList<EventLogEntry> events = await query.GetRecentAsync(
                tenantId,
                effectiveLimit,
                string.IsNullOrWhiteSpace(prefix) ? null : prefix.Trim(),
                sinceUtc,
                cancellationToken);

            return Results.Ok(events.Select(e => new
            {
                e.EventId,
                e.TenantId,
                e.OccurredAtUtc,
                e.EventType,
                e.AggregateType,
                e.AggregateId,
                e.ActorUserId,
                e.Severity,
                e.CorrelationId,
                e.Data
            }));
        })
        .WithName("GetRecentEvents")
        .WithSummary("List recent events")
        .WithDescription("Returns recent events for the current tenant. Supports filtering by prefix (e.g. ledger.) and sinceUtc.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags("Events");
    }
}
