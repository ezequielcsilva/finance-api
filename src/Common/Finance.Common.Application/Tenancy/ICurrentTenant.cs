namespace Finance.Common.Application.Tenancy;

public interface ICurrentTenant
{
    Guid? TenantId { get; }

    Guid GetRequiredTenantId();
}
