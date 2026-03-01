namespace Finance.Modules.Tenancy.Application.Entitlements;

public interface IEntitlementsProvider
{
    Task<EntitlementsResult?> GetEntitlementsAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
