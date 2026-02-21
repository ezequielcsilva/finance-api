using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Application.PlannedTransactions;
using Finance.Modules.Ledger.Application.TransferPlans;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.PlannedTransactions.GenerateMonth;

public sealed class GenerateMonthHandler : ICommandHandler<GenerateMonthCommand, GenerateMonthResponse>
{
    private readonly IBillRepository _billRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public GenerateMonthHandler(
        IBillRepository billRepository,
        ITransferPlanRepository transferPlanRepository,
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _billRepository = billRepository;
        _transferPlanRepository = transferPlanRepository;
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GenerateMonthResponse>> Handle(GenerateMonthCommand request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure<GenerateMonthResponse>(Error.Failure("GenerateMonth.InvalidMonth", "Month must be between 1 and 12"));
        }

        var daysInMonth = DateTime.DaysInMonth(request.Year, request.Month);
        var generatedCount = 0;

        var bills = await _billRepository.GetByTenantAndLedgerAsync(tenantId, null, cancellationToken);
        foreach (var bill in bills)
        {
            var dueDay = Math.Min(bill.DueDay, daysInMonth);
            var plannedDate = new DateOnly(request.Year, request.Month, dueDay);

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.Bill, bill.Id, bill.LedgerId, plannedDate, cancellationToken))
            {
                continue;
            }

            var planned = PlannedTransaction.Create(
                tenantId,
                bill.LedgerId,
                -bill.Amount,
                plannedDate,
                PlannedTransactionSourceType.Bill,
                bill.Id);

            await _plannedTransactionRepository.AddAsync(planned, cancellationToken);
            generatedCount++;
        }

        var transferPlans = await _transferPlanRepository.GetEnabledByTenantAsync(tenantId, cancellationToken);
        foreach (var plan in transferPlans)
        {
            var day = Math.Min(plan.DayOfMonth, daysInMonth);
            var plannedDate = new DateOnly(request.Year, request.Month, day);

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.TransferPlan, plan.Id, plan.FromLedgerId, plannedDate, cancellationToken))
            {
                continue;
            }

            var fromPlanned = PlannedTransaction.Create(
                tenantId,
                plan.FromLedgerId,
                -plan.FixedAmount,
                plannedDate,
                PlannedTransactionSourceType.TransferPlan,
                plan.Id);
            await _plannedTransactionRepository.AddAsync(fromPlanned, cancellationToken);
            generatedCount++;

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.TransferPlan, plan.Id, plan.ToLedgerId, plannedDate, cancellationToken))
            {
                continue;
            }

            var toPlanned = PlannedTransaction.Create(
                tenantId,
                plan.ToLedgerId,
                plan.FixedAmount,
                plannedDate,
                PlannedTransactionSourceType.TransferPlan,
                plan.Id);
            await _plannedTransactionRepository.AddAsync(toPlanned, cancellationToken);
            generatedCount++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new GenerateMonthResponse(generatedCount));
    }
}
