using Finance.Common.Domain;

namespace Finance.Modules.Reminders.Domain;

public sealed class Reminder : Entity, ITenantEntity
{
    private Reminder() { }

    public Reminder(
        Guid id,
        Guid tenantId,
        string ownerType,
        Guid ownerId,
        DateTime remindAtUtc,
        string? message)
    {
        Id = id;
        TenantId = tenantId;
        OwnerType = ownerType;
        OwnerId = ownerId;
        RemindAtUtc = remindAtUtc;
        Message = message ?? string.Empty;
        Status = Statuses.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string OwnerType { get; private set; } = string.Empty;
    public Guid OwnerId { get; private set; }
    public DateTime RemindAtUtc { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? TriggeredAtUtc { get; private set; }

    public void MarkTriggered()
    {
        Status = Statuses.Triggered;
        TriggeredAtUtc = DateTime.UtcNow;
    }

    public static class OwnerTypes
    {
        public const string Transaction = "Transaction";
        public const string Charge = "Charge";
    }

    public static class Statuses
    {
        public const string Pending = "Pending";
        public const string Triggered = "Triggered";
    }
}
