namespace Finance.Modules.Tenants.Application.Me;

public sealed record BootstrapResult(
    Guid TenantId,
    string Plan,
    IReadOnlyDictionary<string, bool> FeatureFlags);
