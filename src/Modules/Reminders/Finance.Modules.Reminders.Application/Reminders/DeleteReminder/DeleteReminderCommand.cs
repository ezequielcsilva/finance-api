using Finance.Common.Application.Messaging;

namespace Finance.Modules.Reminders.Application.Reminders.DeleteReminder;

public sealed record DeleteReminderCommand(Guid ReminderId) : ICommand;
