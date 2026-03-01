using Finance.Modules.Reminders.Application.Reminders;
using Finance.Modules.Reminders.Domain;
using Finance.Modules.Reminders.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Reminders.Infrastructure.Reminders;

internal sealed class ReminderRepository : IReminderRepository
{
    private readonly RemindersDbContext _dbContext;

    public ReminderRepository(RemindersDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Reminder reminder, CancellationToken cancellationToken = default)
    {
        await _dbContext.Reminders.AddAsync(reminder, cancellationToken);
    }

    public async Task<Reminder?> FindByIdAsync(Guid tenantId, Guid reminderId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reminders
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Id == reminderId, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Reminder>> ListByOwnerAsync(Guid tenantId, string ownerType, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reminders
            .Where(r => r.TenantId == tenantId && r.OwnerType == ownerType && r.OwnerId == ownerId)
            .OrderBy(r => r.RemindAtUtc)
            .ToListAsync(cancellationToken)
;
    }

    public Task RemoveAsync(Reminder reminder, CancellationToken cancellationToken = default)
    {
        _dbContext.Reminders.Remove(reminder);
        return Task.CompletedTask;
    }
}
