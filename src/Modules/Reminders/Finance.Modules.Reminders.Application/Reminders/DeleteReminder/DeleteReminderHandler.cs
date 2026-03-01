using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Reminders.Application.Abstractions.Data;
using Finance.Modules.Reminders.Domain;

namespace Finance.Modules.Reminders.Application.Reminders.DeleteReminder;

public sealed class DeleteReminderHandler : ICommandHandler<DeleteReminderCommand>
{
    private readonly IReminderRepository _reminderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public DeleteReminderHandler(
        IReminderRepository reminderRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _reminderRepository = reminderRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(DeleteReminderCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Reminder? reminder = await _reminderRepository.FindByIdAsync(tenantId, request.ReminderId, cancellationToken);
        if (reminder is null)
        {
            return Result.Failure(Error.NotFound("Reminder.NotFound", "Reminder not found"));
        }

        await _reminderRepository.RemoveAsync(reminder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
