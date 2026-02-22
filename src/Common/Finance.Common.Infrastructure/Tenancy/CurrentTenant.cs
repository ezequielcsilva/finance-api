using Finance.Common.Application.Exceptions;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;

namespace Finance.Common.Infrastructure.Tenancy;

internal sealed class CurrentTenant : ICurrentTenant
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IScopedTenantContext? _scopedTenantContext;

    public CurrentTenant(IHttpContextAccessor httpContextAccessor, IScopedTenantContext? scopedTenantContext = null)
    {
        _httpContextAccessor = httpContextAccessor;
        _scopedTenantContext = scopedTenantContext;
    }

    public Guid? TenantId => _scopedTenantContext?.TenantId ?? _httpContextAccessor.HttpContext?.User.GetTenantId();

    public Guid GetRequiredTenantId()
    {
        return TenantId ?? throw new FinanceException("Tenant.Required", "Tenant ID is required but not found in token");
    }
}
