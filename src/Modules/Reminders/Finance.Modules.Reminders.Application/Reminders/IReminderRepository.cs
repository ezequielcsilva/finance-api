using Finance.Modules.Reminders.Domain;

namespace Finance.Modules.Reminders.Application.Reminders;

public interface IReminderRepository
{
    Task AddAsync(Reminder reminder, CancellationToken cancellationToken = default);

    Task<Reminder?> FindByIdAsync(Guid tenantId, Guid reminderId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reminder>> ListByOwnerAsync(Guid tenantId, string ownerType, Guid ownerId, CancellationToken cancellationToken = default);

    Task RemoveAsync(Reminder reminder, CancellationToken cancellationToken = default);
}
