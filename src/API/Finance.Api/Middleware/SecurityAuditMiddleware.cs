using System.Diagnostics;
using Finance.Common.Application.EventLog;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;

namespace Finance.Api.Middleware;

/// <summary>
/// Audita respostas 401 e 403 para trilha de segurança.
/// </summary>
internal sealed class SecurityAuditMiddleware
{
    private static readonly int[] AuditedStatusCodes = [401, 403];
    private readonly RequestDelegate _next;

    public SecurityAuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IEventLogWriter eventLogWriter,
        ICurrentTenant currentTenant,
        ILogger<SecurityAuditMiddleware> logger)
    {
        await _next(context);

        if (!AuditedStatusCodes.Contains(context.Response.StatusCode))
        {
            return;
        }

        try
        {
            Guid tenantId = currentTenant.TenantId ?? Guid.Empty;
            string? userId = null;
            if (context.User.Identity?.IsAuthenticated == true)
            {
                try
                {
                    userId = context.User.GetUserId().ToString();
                }
                catch
                {
                    // User claims incomplete
                }
            }

            string path = context.Request.Path.Value ?? string.Empty;
            string method = context.Request.Method;
            string? ip = context.Connection.RemoteIpAddress?.ToString();
            string? correlationId = Activity.Current?.Id ?? context.TraceIdentifier;

            var data = new
            {
                Path = path,
                Method = method,
                IpAddress = ip,
                UserId = userId,
                context.Response.StatusCode
            };

            await eventLogWriter.AppendAsync(new Finance.Common.Application.EventLog.EventLogEntry
            {
                TenantId = tenantId,
                OccurredAtUtc = DateTimeOffset.UtcNow,
                EventType = context.Response.StatusCode == 401 ? "auth.401" : "auth.403",
                ActorUserId = userId,
                Severity = "warning",
                CorrelationId = correlationId,
                Data = data
            });

            logger.LogWarning(
                "Security audit: {StatusCode} {Method} {Path} TenantId={TenantId} UserId={UserId} Ip={Ip}",
                context.Response.StatusCode,
                method,
                path,
                tenantId,
                userId ?? "anon",
                ip);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to persist security audit for {StatusCode}", context.Response.StatusCode);
        }
    }
}
