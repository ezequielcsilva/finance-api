using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Reminders.Domain;

namespace Finance.Modules.Reminders.Application.Reminders.ListReminders;

public sealed class ListRemindersHandler : IQueryHandler<ListRemindersQuery, IReadOnlyList<ReminderDto>>
{
    private readonly IReminderRepository _reminderRepository;
    private readonly ICurrentTenant _currentTenant;

    public ListRemindersHandler(IReminderRepository reminderRepository, ICurrentTenant currentTenant)
    {
        _reminderRepository = reminderRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<ReminderDto>>> Handle(ListRemindersQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Reminder> reminders = await _reminderRepository.ListByOwnerAsync(tenantId, request.OwnerType, request.OwnerId, cancellationToken);

        var dtos = reminders
            .Select(r => new ReminderDto(r.Id, r.RemindAtUtc, r.Message, r.Status, r.CreatedAtUtc, r.TriggeredAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<ReminderDto>>(dtos);
    }
}
