using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

public sealed class Alert : Entity, ITenantEntity
{
    private Alert()
    {
    }

    private Alert(
        Guid id,
        Guid tenantId,
        DateTime createdAtUtc,
        string snapshotHash,
        bool isActive,
        string severity,
        string code,
        string messageTemplateKey,
        string data,
        string suggestedActions)
    {
        Id = id;
        TenantId = tenantId;
        CreatedAtUtc = createdAtUtc;
        SnapshotHash = snapshotHash;
        IsActive = isActive;
        Severity = severity;
        Code = code;
        MessageTemplateKey = messageTemplateKey;
        Data = data;
        SuggestedActions = suggestedActions;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public string SnapshotHash { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public string Severity { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string MessageTemplateKey { get; private set; } = string.Empty;

    public string Data { get; private set; } = "{}";

    public string SuggestedActions { get; private set; } = "[]";

    public static Alert Create(
        Guid tenantId,
        string snapshotHash,
        string severity,
        string code,
        string messageTemplateKey,
        string data = "{}",
        string suggestedActions = "[]")
    {
        return new Alert(
            Guid.NewGuid(),
            tenantId,
            DateTime.UtcNow,
            snapshotHash,
            true,
            severity,
            code,
            messageTemplateKey,
            data,
            suggestedActions);
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
