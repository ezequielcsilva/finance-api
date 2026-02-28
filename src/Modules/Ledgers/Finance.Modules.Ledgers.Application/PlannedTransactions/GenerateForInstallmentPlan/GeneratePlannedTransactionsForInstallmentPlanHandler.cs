using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;

public sealed class GeneratePlannedTransactionsForInstallmentPlanHandler
    : ICommandHandler<GeneratePlannedTransactionsForInstallmentPlanCommand, GeneratePlannedTransactionsForInstallmentPlanResponse>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ILogger<GeneratePlannedTransactionsForInstallmentPlanHandler> _logger;

    public GeneratePlannedTransactionsForInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IInstallmentSettlementRepository settlementRepository,
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ILogger<GeneratePlannedTransactionsForInstallmentPlanHandler> logger)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _settlementRepository = settlementRepository;
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _logger = logger;
    }

    public async Task<Result<GeneratePlannedTransactionsForInstallmentPlanResponse>> Handle(
        GeneratePlannedTransactionsForInstallmentPlanCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, request.InstallmentPlanId, cancellationToken).ConfigureAwait(false);
        if (plan is null)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning(
                    "Installment plan not found for tenant {TenantId} and plan {InstallmentPlanId}",
                    tenantId,
                    request.InstallmentPlanId);
            }
            return Result.Failure<GeneratePlannedTransactionsForInstallmentPlanResponse>(
                Error.NotFound("InstallmentPlan.NotFound", "Installment plan not found"));
        }

        int generatedCount = 0;
        decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(plan.Id, cancellationToken).ConfigureAwait(false);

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
                    cancellationToken).ConfigureAwait(false))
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

            await _plannedTransactionRepository.AddAsync(plannedInstallment, cancellationToken).ConfigureAwait(false);
            generatedCount++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation(
                "Generated {GeneratedCount} planned transactions for installment plan {InstallmentPlanId} (tenant {TenantId})",
                generatedCount,
                request.InstallmentPlanId,
                tenantId);
        }

        return Result.Success(new GeneratePlannedTransactionsForInstallmentPlanResponse(generatedCount));
    }
}
