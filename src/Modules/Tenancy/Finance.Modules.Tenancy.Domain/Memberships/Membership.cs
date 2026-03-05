using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Memberships;

public sealed class Membership : Entity, ITenantEntity
{
    private Membership()
    {
    }

    private Membership(Guid id, Guid tenantId, Guid userId, string role)
    {
        Id = id;
        TenantId = tenantId;
        UserId = userId;
        Role = role;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid UserId { get; private set; }

    public string Role { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public static Membership Create(Guid tenantId, Guid userId, string role)
    {
        return new Membership(Guid.NewGuid(), tenantId, userId, role);
    }

    public void ChangeRole(string role)
    {
        Role = role;
    }
}
