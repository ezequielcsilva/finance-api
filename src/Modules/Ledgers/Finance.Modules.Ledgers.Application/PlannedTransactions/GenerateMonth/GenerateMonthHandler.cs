using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateMonth;

public sealed class GenerateMonthHandler : ICommandHandler<GenerateMonthCommand, GenerateMonthResponse>
{
    private readonly IBillRepository _billRepository;
    private readonly IBillPaymentRepository _billPaymentRepository;
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public GenerateMonthHandler(
        IBillRepository billRepository,
        IBillPaymentRepository billPaymentRepository,
        IInstallmentPlanRepository installmentPlanRepository,
        IInstallmentSettlementRepository settlementRepository,
        ITransferPlanRepository transferPlanRepository,
        IGoalRepository goalRepository,
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _billRepository = billRepository;
        _billPaymentRepository = billPaymentRepository;
        _installmentPlanRepository = installmentPlanRepository;
        _settlementRepository = settlementRepository;
        _transferPlanRepository = transferPlanRepository;
        _goalRepository = goalRepository;
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GenerateMonthResponse>> Handle(GenerateMonthCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure<GenerateMonthResponse>(Error.Failure("GenerateMonth.InvalidMonth", "Month must be between 1 and 12"));
        }

        int daysInMonth = DateTime.DaysInMonth(request.Year, request.Month);
        int generatedCount = 0;

        IReadOnlyList<Bill> bills = await _billRepository.GetByTenantAndLedgerAsync(tenantId, null, cancellationToken).ConfigureAwait(false);
        foreach (Bill bill in bills)
        {
            int dueDay = Math.Min(bill.DueDay, daysInMonth);
            var plannedDate = new DateOnly(request.Year, request.Month, dueDay);

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.Bill, bill.Id, bill.LedgerId, plannedDate, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            if (await _billPaymentRepository.ExistsForBillAndDateAsync(tenantId, bill.Id, plannedDate, cancellationToken).ConfigureAwait(false))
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

            await _plannedTransactionRepository.AddAsync(planned, cancellationToken).ConfigureAwait(false);
            generatedCount++;
        }

        IReadOnlyList<InstallmentPlan> installmentPlans = await _installmentPlanRepository.GetByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        foreach (InstallmentPlan installmentPlan in installmentPlans)
        {
            if (!installmentPlan.IsActiveForMonth(request.Year, request.Month))
            {
                continue;
            }

            decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(installmentPlan.Id, cancellationToken).ConfigureAwait(false);
            if (installmentPlan.IsFullySettled(totalSettled))
            {
                continue;
            }

            DateOnly installmentDate = installmentPlan.GetInstallmentDateForMonth(request.Year, request.Month);
            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                    tenantId,
                    PlannedTransactionSourceType.InstallmentPlan,
                    installmentPlan.Id,
                    installmentPlan.LedgerId,
                    installmentDate,
                    cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            decimal regularAmount = installmentPlan.GetInstallmentAmountForMonth(request.Year, request.Month);
            decimal remainingBalance = installmentPlan.GetRemainingBalance(totalSettled);
            decimal installmentAmount = Math.Min(regularAmount, remainingBalance);
            var plannedInstallment = PlannedTransaction.Create(
                tenantId,
                installmentPlan.LedgerId,
                -installmentAmount,
                installmentDate,
                PlannedTransactionSourceType.InstallmentPlan,
                installmentPlan.Id);

            await _plannedTransactionRepository.AddAsync(plannedInstallment, cancellationToken).ConfigureAwait(false);
            generatedCount++;
        }

        IReadOnlyList<TransferPlan> transferPlans = await _transferPlanRepository.GetEnabledByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        foreach (TransferPlan plan in transferPlans)
        {
            int day = Math.Min(plan.DayOfMonth, daysInMonth);
            var plannedDate = new DateOnly(request.Year, request.Month, day);

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.TransferPlan, plan.Id, plan.FromLedgerId, plannedDate, cancellationToken).ConfigureAwait(false))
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
            await _plannedTransactionRepository.AddAsync(fromPlanned, cancellationToken).ConfigureAwait(false);
            generatedCount++;

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.TransferPlan, plan.Id, plan.ToLedgerId, plannedDate, cancellationToken).ConfigureAwait(false))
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
            await _plannedTransactionRepository.AddAsync(toPlanned, cancellationToken).ConfigureAwait(false);
            generatedCount++;
        }

        IReadOnlyList<Goal> goals = await _goalRepository.GetByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        foreach (Goal goal in goals.Where(g => g.IsActive && g.MonthlyContribution > 0))
        {
            int day = goal.DayOfMonth is >= 1 and <= 31
                ? Math.Min(goal.DayOfMonth.Value, daysInMonth)
                : 1;
            var plannedDate = new DateOnly(request.Year, request.Month, day);

            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(tenantId, PlannedTransactionSourceType.Goal, goal.Id, goal.LedgerId, plannedDate, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var goalPlanned = PlannedTransaction.Create(
                tenantId,
                goal.LedgerId,
                -goal.MonthlyContribution,
                plannedDate,
                PlannedTransactionSourceType.Goal,
                goal.Id);

            await _plannedTransactionRepository.AddAsync(goalPlanned, cancellationToken).ConfigureAwait(false);
            generatedCount++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(new GenerateMonthResponse(generatedCount));
    }
}
