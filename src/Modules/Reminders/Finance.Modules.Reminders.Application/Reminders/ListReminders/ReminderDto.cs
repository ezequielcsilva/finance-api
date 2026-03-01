namespace Finance.Modules.Reminders.Application.Reminders.ListReminders;

public sealed record ReminderDto(
    Guid Id,
    DateTime RemindAtUtc,
    string Message,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? TriggeredAtUtc);
