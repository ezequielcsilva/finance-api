using Finance.Common.Application.Messaging;

namespace Finance.Modules.Reminders.Application.Reminders.ListReminders;

public sealed record ListRemindersQuery(string OwnerType, Guid OwnerId) : IQuery<IReadOnlyList<ReminderDto>>;
