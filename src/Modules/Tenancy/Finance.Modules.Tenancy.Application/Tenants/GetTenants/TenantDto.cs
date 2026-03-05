namespace Finance.Modules.Tenancy.Application.Tenants.GetTenants;

public sealed record TenantDto(
    Guid Id,
    string Name,
    DateTime CreatedAtUtc);
