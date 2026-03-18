namespace Finance.Modules.Tenancy.Application.Me;

public sealed record BootstrapResult(
    Guid TenantId,
    string Plan,
    string Role,
    IReadOnlyDictionary<string, bool> FeatureFlags);
