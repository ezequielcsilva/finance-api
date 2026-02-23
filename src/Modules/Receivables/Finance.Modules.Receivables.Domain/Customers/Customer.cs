using Finance.Common.Domain;

namespace Finance.Modules.Receivables.Domain.Customers;

public sealed class Customer : Entity, ITenantEntity
{
    private Customer()
    {
    }

    private Customer(Guid id, Guid tenantId, string name)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static Customer Create(Guid tenantId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Customer name is required", nameof(name));
        }

        return new Customer(Guid.NewGuid(), tenantId, name.Trim());
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Customer name is required", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Anonimiza dados pessoais do cliente (LGPD). Mantém o registro para integridade referencial.
    /// </summary>
    public void Anonymize() => Name = "Cliente anonimizado";
}
