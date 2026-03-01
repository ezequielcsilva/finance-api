using Finance.Common.Domain;

namespace Finance.Modules.Attachments.Domain;

public sealed class Attachment : Entity, ITenantEntity
{
    private Attachment() { }

    public Attachment(
        Guid id,
        Guid tenantId,
        string ownerType,
        Guid ownerId,
        string fileName,
        string contentType,
        long sizeBytes,
        string storageProvider,
        string storageKey)
    {
        Id = id;
        TenantId = tenantId;
        OwnerType = ownerType;
        OwnerId = ownerId;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageProvider = storageProvider;
        StorageKey = storageKey;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string OwnerType { get; private set; } = string.Empty;
    public Guid OwnerId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string StorageProvider { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static class OwnerTypes
    {
        public const string Transaction = "Transaction";
        public const string Charge = "Charge";
    }

    public static class StorageProviders
    {
        public const string Local = "local";
        public const string S3 = "s3";
    }
}
