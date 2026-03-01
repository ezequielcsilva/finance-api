using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Reminders.Application.Abstractions.Data;
using Finance.Modules.Reminders.Domain;

namespace Finance.Modules.Reminders.Application.Reminders.CreateReminder;

public sealed class CreateReminderHandler : ICommandHandler<CreateReminderCommand, Guid>
{
    private readonly IReminderRepository _reminderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITransactionExistenceValidator _transactionValidator;
    private readonly IChargeExistenceValidator _chargeValidator;

    public CreateReminderHandler(
        IReminderRepository reminderRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ITransactionExistenceValidator transactionValidator,
        IChargeExistenceValidator chargeValidator)
    {
        _reminderRepository = reminderRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _transactionValidator = transactionValidator;
        _chargeValidator = chargeValidator;
    }

    public async Task<Result<Guid>> Handle(CreateReminderCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.OwnerType != Reminder.OwnerTypes.Transaction && request.OwnerType != Reminder.OwnerTypes.Charge)
        {
            return Result.Failure<Guid>(Error.Validation("Reminder.InvalidOwnerType", "OwnerType must be Transaction or Charge"));
        }

        bool ownerExists = request.OwnerType == Reminder.OwnerTypes.Transaction
            ? await _transactionValidator.ExistsAsync(tenantId, request.OwnerId, cancellationToken)            : await _chargeValidator.ExistsAsync(tenantId, request.OwnerId, cancellationToken);

        if (!ownerExists)
        {
            return Result.Failure<Guid>(Error.NotFound("Owner.NotFound", $"{request.OwnerType} not found"));
        }

        if (request.RemindAtUtc <= DateTime.UtcNow)
        {
            return Result.Failure<Guid>(Error.Validation("Reminder.InvalidRemindAt", "RemindAtUtc must be in the future"));
        }

        var reminderId = Guid.NewGuid();
        var reminder = new Reminder(
            reminderId,
            tenantId,
            request.OwnerType,
            request.OwnerId,
            request.RemindAtUtc,
            request.Message);

        await _reminderRepository.AddAsync(reminder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(reminderId);
    }
}
