using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;

public sealed class GeneratePlannedTransactionsForInstallmentPlanHandler
    : ICommandHandler<GeneratePlannedTransactionsForInstallmentPlanCommand, GeneratePlannedTransactionsForInstallmentPlanResponse>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public GeneratePlannedTransactionsForInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IInstallmentSettlementRepository settlementRepository,
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _settlementRepository = settlementRepository;
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GeneratePlannedTransactionsForInstallmentPlanResponse>> Handle(
        GeneratePlannedTransactionsForInstallmentPlanCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, request.InstallmentPlanId, cancellationToken);
        if (plan is null)
        {
            return Result.Failure<GeneratePlannedTransactionsForInstallmentPlanResponse>(
                Error.NotFound("InstallmentPlan.NotFound", "Installment plan not found"));
        }

        int generatedCount = 0;
        decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(plan.Id, cancellationToken);

        for (int i = 0; i < plan.InstallmentCount; i++)
        {
            DateOnly installmentDateBase = plan.FirstInstallmentDate.AddMonths(i);
            int year = installmentDateBase.Year;
            int month = installmentDateBase.Month;

            if (!plan.IsActiveForMonth(year, month))
            {
                continue;
            }

            if (plan.IsFullySettled(totalSettled))
            {
                break;
            }

            DateOnly installmentDate = plan.GetInstallmentDateForMonth(year, month);
            if (await _plannedTransactionRepository.ExistsBySourceLedgerAndDateAsync(
                    tenantId,
                    PlannedTransactionSourceType.InstallmentPlan,
                    plan.Id,
                    plan.LedgerId,
                    installmentDate,
                    cancellationToken))
            {
                continue;
            }

            decimal regularAmount = plan.GetInstallmentAmountForMonth(year, month);
            decimal remainingBalance = plan.GetRemainingBalance(totalSettled);
            decimal installmentAmount = Math.Min(regularAmount, remainingBalance);

            var plannedInstallment = PlannedTransaction.Create(
                tenantId,
                plan.LedgerId,
                -installmentAmount,
                installmentDate,
                PlannedTransactionSourceType.InstallmentPlan,
                plan.Id);

            await _plannedTransactionRepository.AddAsync(plannedInstallment, cancellationToken);
            generatedCount++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new GeneratePlannedTransactionsForInstallmentPlanResponse(generatedCount));
    }
}
