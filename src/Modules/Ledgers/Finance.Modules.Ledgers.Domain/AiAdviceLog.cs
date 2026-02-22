using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

public sealed class AiAdviceLog : Entity, ITenantEntity
{
    private AiAdviceLog()
    {
    }

    private AiAdviceLog(
        Guid id,
        Guid tenantId,
        string snapshotHash,
        string trigger,
        DateTime createdAtUtc,
        int? promptTokens,
        int? completionTokens,
        string? responseSummary)
    {
        Id = id;
        TenantId = tenantId;
        SnapshotHash = snapshotHash;
        Trigger = trigger;
        CreatedAtUtc = createdAtUtc;
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
        ResponseSummary = responseSummary ?? string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string SnapshotHash { get; private set; } = string.Empty;

    public string Trigger { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public int? PromptTokens { get; private set; }

    public int? CompletionTokens { get; private set; }

    public string ResponseSummary { get; private set; } = string.Empty;

    public static AiAdviceLog Create(
        Guid tenantId,
        string snapshotHash,
        string trigger,
        int? promptTokens = null,
        int? completionTokens = null,
        string? responseSummary = null)
    {
        return new AiAdviceLog(
            Guid.NewGuid(),
            tenantId,
            snapshotHash,
            trigger,
            DateTime.UtcNow,
            promptTokens,
            completionTokens,
            responseSummary);
    }
}
