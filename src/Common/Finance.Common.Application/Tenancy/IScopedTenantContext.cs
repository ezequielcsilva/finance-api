namespace Finance.Common.Application.Tenancy;

/// <summary>
/// Optional tenant context for scopes without HTTP (e.g. background jobs processing Integration Events).
/// When set, ICurrentTenant implementations use this value instead of the HTTP claim.
/// </summary>
public interface IScopedTenantContext
{
    Guid? TenantId { get; }

    void Set(Guid tenantId);
}
