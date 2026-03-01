using Finance.Common.Application.Messaging;

namespace Finance.Modules.Reminders.Application.Reminders.CreateReminder;

public sealed record CreateReminderCommand(
    string OwnerType,
    Guid OwnerId,
    DateTime RemindAtUtc,
    string? Message) : ICommand<Guid>;
