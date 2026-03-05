using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Tenants;

public sealed class Tenant : Entity
{
    private Tenant()
    {
    }

    private Tenant(Guid id, string name)
    {
        Id = id;
        Name = name;
        CreatedAtUtc = DateTime.UtcNow;
        Raise(new TenantCreatedDomainEvent(Id, Name));
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public static Tenant Create(string name)
    {
        return new Tenant(Guid.NewGuid(), name);
    }

    public void UpdateName(string name)
    {
        Name = name.Trim();
    }
}
