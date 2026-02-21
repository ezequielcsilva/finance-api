using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Application.TransferPlans;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.TransferPlans.CreateTransferPlan;

public sealed class CreateTransferPlanHandler : ICreateTransferPlanHandler
{
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateTransferPlanHandler(
        ITransferPlanRepository transferPlanRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _transferPlanRepository = transferPlanRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPlanCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var fromLedger = await _ledgerRepository.FindByIdAsync(tenantId, command.FromLedgerId, cancellationToken);
        if (fromLedger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "From ledger not found"));
        }

        var toLedger = await _ledgerRepository.FindByIdAsync(tenantId, command.ToLedgerId, cancellationToken);
        if (toLedger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "To ledger not found"));
        }

        if (command.DayOfMonth is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("TransferPlan.InvalidDay", "Day of month must be between 1 and 31"));
        }

        var transferPlan = TransferPlan.Create(
            tenantId,
            command.FromLedgerId,
            command.ToLedgerId,
            command.RuleType,
            command.DayOfMonth,
            command.AmountType,
            command.FixedAmount,
            command.TransferKind,
            command.IsEnabled);

        await _transferPlanRepository.AddAsync(transferPlan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(transferPlan.Id);
    }
}
