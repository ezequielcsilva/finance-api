using Finance.Common.Domain;

namespace Finance.Modules.Imports.Domain;

public sealed class ImportMapping : Entity, ITenantEntity
{
    private ImportMapping() { }

    public ImportMapping(
        Guid id,
        Guid tenantId,
        string sourceKey,
        string? dateColumn,
        string? amountColumn,
        string? descriptionColumn)
    {
        Id = id;
        TenantId = tenantId;
        SourceKey = sourceKey;
        DateColumn = dateColumn ?? string.Empty;
        AmountColumn = amountColumn ?? string.Empty;
        DescriptionColumn = descriptionColumn ?? string.Empty;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string SourceKey { get; private set; } = string.Empty;
    public string DateColumn { get; private set; } = string.Empty;
    public string AmountColumn { get; private set; } = string.Empty;
    public string DescriptionColumn { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public void Update(string? dateColumn, string? amountColumn, string? descriptionColumn)
    {
        if (dateColumn is not null)
        {
            DateColumn = dateColumn;
        }

        if (amountColumn is not null)
        {
            AmountColumn = amountColumn;
        }

        if (descriptionColumn is not null)
        {
            DescriptionColumn = descriptionColumn;
        }
    }
}
