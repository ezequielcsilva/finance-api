using Finance.Common.Application.Tenancy;

namespace Finance.Common.Infrastructure.Tenancy;

internal sealed class ScopedTenantContext : IScopedTenantContext
{
    public Guid? TenantId { get; private set; }

    public void Set(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
