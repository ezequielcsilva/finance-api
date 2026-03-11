using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Http;

namespace Finance.Api.Middleware;

internal sealed class LedgerContextMiddleware
{
    public const string LedgerIdHeaderName = "X-Ledger-Id";
    private readonly RequestDelegate _next;

    public LedgerContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IScopedLedgerContext scopedLedgerContext,
        ICurrentTenant currentTenant,
        ILedgerExistenceValidator ledgerValidator)
    {
        Endpoint? endpoint = context.GetEndpoint();

        bool requireLedger = endpoint?.Metadata.GetMetadata<RequireLedgerAttribute>()?.RequireLedger == true;

        if (!requireLedger)
        {
            if (context.Request.Headers.TryGetValue(LedgerIdHeaderName, out Microsoft.Extensions.Primitives.StringValues value) &&
                Guid.TryParse(value, out Guid parsedLedgerId))
            {
                Guid? tenantId = currentTenant.TenantId;
                if (tenantId.HasValue && await ledgerValidator.ExistsAsync(tenantId.Value, parsedLedgerId, context.RequestAborted))
                {
                    scopedLedgerContext.Set(parsedLedgerId);
                }
            }

            await _next(context);
            return;
        }

        if (currentTenant.TenantId is not Guid tenantGuid)
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(LedgerIdHeaderName, out Microsoft.Extensions.Primitives.StringValues ledgerIdHeader) ||
            !Guid.TryParse(ledgerIdHeader, out Guid ledgerId))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                Title = "Ledger required",
                Status = StatusCodes.Status403Forbidden,
                Detail = $"Header '{LedgerIdHeaderName}' is required and must be a valid GUID"
            });
            return;
        }

        bool ledgerExists = await ledgerValidator.ExistsAsync(tenantGuid, ledgerId, context.RequestAborted);
        if (!ledgerExists)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = "Ledger not found or does not belong to this tenant"
            });
            return;
        }

        scopedLedgerContext.Set(ledgerId);
        await _next(context);
    }
}
