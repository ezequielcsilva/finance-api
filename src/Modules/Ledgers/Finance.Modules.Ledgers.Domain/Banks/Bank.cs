using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Banks;

public sealed class Bank : Entity
{
    private Bank()
    {
    }

    public Bank(Guid id, string code, string name, bool isActive = true)
    {
        Id = id;
        Code = code;
        Name = name;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}
