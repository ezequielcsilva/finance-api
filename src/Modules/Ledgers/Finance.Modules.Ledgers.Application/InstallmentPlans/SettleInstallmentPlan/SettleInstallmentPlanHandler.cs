using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;

public sealed class SettleInstallmentPlanHandler : ICommandHandler<SettleInstallmentPlanCommand>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public SettleInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IInstallmentSettlementRepository settlementRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _settlementRepository = settlementRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(SettleInstallmentPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, request.InstallmentPlanId, cancellationToken);
        if (plan is null)
        {
            return Result.Failure(Error.NotFound("InstallmentPlan.NotFound", "Installment plan not found"));
        }

        if (request.SettledAmount <= 0)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Settled amount must be greater than zero"));
        }

        if (request.DiscountAmount < 0)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Discount amount cannot be negative"));
        }

        var settlement = InstallmentSettlement.Create(
            request.InstallmentPlanId,
            request.SettledAmount,
            request.DiscountAmount);

        await _settlementRepository.AddAsync(settlement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
