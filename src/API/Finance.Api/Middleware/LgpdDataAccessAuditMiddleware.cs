using System.Diagnostics;
using Finance.Common.Application.EventLog;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;

namespace Finance.Api.Middleware;

/// <summary>
/// Registra acesso bem-sucedido a dados sensíveis (LGPD) para trilha de auditoria.
/// Endpoints: customers, receivables, me/bootstrap (dados pessoais).
/// </summary>
internal sealed class LgpdDataAccessAuditMiddleware
{
    // PathBase vazio: /api/v1/...; PathBase=api: /v1/... (PathBase é removido do Path).
    private static readonly string[] SensitivePathPrefixes =
    [
        "/api/v1/customers", "/api/v1/receivables", "/api/v1/me",
        "/v1/customers", "/v1/receivables", "/v1/me"
    ];
    private readonly RequestDelegate _next;

    public LgpdDataAccessAuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IEventLogWriter eventLogWriter,
        ICurrentTenant currentTenant,
        ILogger<LgpdDataAccessAuditMiddleware> logger)
    {
        await _next(context);

        if (context.Response.StatusCode < 200 || context.Response.StatusCode >= 300)
        {
            return;
        }

        string path = context.Request.Path.Value ?? string.Empty;
        if (!IsSensitivePath(path))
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

            string method = context.Request.Method;
            string? ip = context.Connection.RemoteIpAddress?.ToString();
            string? correlationId = Activity.Current?.Id ?? context.TraceIdentifier;
            string resource = GetResourceFromPath(path);

            await eventLogWriter.AppendAsync(new Finance.Common.Application.EventLog.EventLogEntry
            {
                TenantId = tenantId,
                OccurredAtUtc = DateTimeOffset.UtcNow,
                EventType = "lgpd.data_access",
                AggregateType = resource,
                Severity = "Info",
                CorrelationId = correlationId,
                ActorUserId = userId,
                Data = new
                {
                    Path = path,
                    Method = method,
                    IpAddress = ip,
                    Resource = resource
                }
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to persist LGPD data access audit for {Path}", path);
        }
    }

    private static bool IsSensitivePath(string path)
    {
        return SensitivePathPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    private static string GetResourceFromPath(string path)
    {
        if (path.Contains("customers", StringComparison.OrdinalIgnoreCase))
        {
            return "customers";
        }

        if (path.Contains("receivables", StringComparison.OrdinalIgnoreCase))
        {
            return "receivables";
        }

        if (path.Contains("/me", StringComparison.OrdinalIgnoreCase))
        {
            return "user_profile";
        }

        return "sensitive_data";
    }
}
