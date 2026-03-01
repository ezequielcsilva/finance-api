using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Banks;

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

    public string? LogoUrl { get; init; }

    public string? LogoKey { get; init; }

    public string? BrandColor { get; init; }

    public string? CountryCode { get; init; }

    public string? DisplayName { get; init; }

    public DateTime CreatedAtUtc { get; private set; }
}
