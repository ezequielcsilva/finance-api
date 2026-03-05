namespace Finance.Modules.Tenancy.Application.Tenants.GetTenant;

public sealed record TenantDetailDto(
    Guid Id,
    string Name,
    DateTime CreatedAtUtc,
    TenantSubscriptionDto? Subscription);

public sealed record TenantSubscriptionDto(
    string PlanCode,
    string PlanName,
    int Status,
    DateTime? CurrentPeriodStartUtc,
    DateTime? CurrentPeriodEndUtc,
    bool CancelAtPeriodEnd);
