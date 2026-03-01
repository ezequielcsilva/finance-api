using Finance.Common.Domain;

namespace Finance.Modules.Imports.Domain;

public sealed class ImportJob : Entity, ITenantEntity
{
    private ImportJob() { }

    public ImportJob(
        Guid id,
        Guid tenantId,
        string fileName,
        Guid? accountId,
        Guid? cardId,
        Guid? mappingId,
        string sourceKey,
        string originalFileHash,
        string status)
    {
        Id = id;
        TenantId = tenantId;
        FileName = fileName;
        AccountId = accountId;
        CardId = cardId;
        MappingId = mappingId;
        SourceKey = sourceKey;
        OriginalFileHash = originalFileHash;
        Status = status;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public Guid? AccountId { get; private set; }
    public Guid? CardId { get; private set; }
    public Guid? MappingId { get; private set; }
    public string SourceKey { get; private set; } = string.Empty;
    public string OriginalFileHash { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public Guid DestinationId => AccountId ?? CardId ?? Guid.Empty;
    public bool IsAccount => AccountId.HasValue;

    public void Complete()
    {
        Status = "Completed";
        CompletedAtUtc = DateTime.UtcNow;
    }

    public static class Statuses
    {
        public const string Staging = "Staging";
        public const string Completed = "Completed";
        public const string Failed = "Failed";
    }
}
