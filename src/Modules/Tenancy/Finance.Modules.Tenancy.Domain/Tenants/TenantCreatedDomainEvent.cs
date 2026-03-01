using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Tenants;

public sealed record TenantCreatedDomainEvent(Guid TenantId, string Name) : DomainEvent;
