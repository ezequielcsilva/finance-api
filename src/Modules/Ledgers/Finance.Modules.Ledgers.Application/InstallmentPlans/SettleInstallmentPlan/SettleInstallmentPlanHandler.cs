using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using MediatR;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;

public sealed class SettleInstallmentPlanHandler : ICommandHandler<SettleInstallmentPlanCommand>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IInstallmentSettlementRepository _settlementRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public SettleInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IInstallmentSettlementRepository settlementRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _settlementRepository = settlementRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _sender = sender;
    }

    public async Task<Result> Handle(SettleInstallmentPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, request.InstallmentPlanId, cancellationToken).ConfigureAwait(false);
        if (plan is null)
        {
            return Result.Failure(Error.NotFound("InstallmentPlan.NotFound", "Installment plan not found"));
        }

        Account? planAccount = await _accountRepository.FindByIdAsync(tenantId, plan.AccountId, cancellationToken).ConfigureAwait(false);
        if (planAccount is null)
        {
            return Result.Failure(Error.NotFound("Account.NotFound", "Plan account not found"));
        }

        Account? paymentAccount = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (paymentAccount is null)
        {
            return Result.Failure(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (paymentAccount.LedgerId != planAccount.LedgerId)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Payment account must belong to the same ledger as the installment plan"));
        }

        if (request.SettledAmount <= 0)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Settled amount must be greater than zero"));
        }

        if (request.DiscountAmount < 0)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Discount amount cannot be negative"));
        }

        SettlementKind kind;
        int? installmentNumber = request.InstallmentNumber;

        if (installmentNumber.HasValue)
        {
            if (installmentNumber.Value < 1 || installmentNumber.Value > plan.InstallmentCount)
            {
                return Result.Failure(Error.Validation("InstallmentPlan.Invalid", $"Installment number must be between 1 and {plan.InstallmentCount}"));
            }

            decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(plan.Id, cancellationToken).ConfigureAwait(false);
            if (plan.IsFullySettled(totalSettled))
            {
                return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Plan is already fully settled"));
            }

            kind = SettlementKind.ByInstallment;
        }
        else
        {
            decimal totalSettled = await _settlementRepository.GetTotalSettledNetAmountByPlanAsync(plan.Id, cancellationToken).ConfigureAwait(false);
            if (plan.IsFullySettled(totalSettled))
            {
                return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Plan is already fully settled"));
            }

            kind = SettlementKind.Extraordinary;
        }

        var settlement = InstallmentSettlement.Create(
            request.InstallmentPlanId,
            request.SettledAmount,
            request.DiscountAmount,
            kind,
            installmentNumber);

        await _settlementRepository.AddAsync(settlement, cancellationToken).ConfigureAwait(false);

        decimal transactionAmount = -(request.SettledAmount - request.DiscountAmount);
        string description = kind == SettlementKind.ByInstallment
            ? $"Parcela {installmentNumber}/{plan.InstallmentCount} - {plan.Description}"
            : $"Amortização extraordinária - {plan.Description}";

        DateTime occurredAt = request.OccurredAtUtc ?? DateTime.UtcNow;

        Result<Guid> createResult = await _sender.Send(
            new CreateTransactionCommand(
                request.AccountId,
                transactionAmount,
                description,
                occurredAt,
                CategoryId: plan.CategoryId,
                CostCenterId: null,
                Tags: null),
            cancellationToken).ConfigureAwait(false);

        if (createResult.IsFailure)
        {
            return Result.Failure(createResult.Error);
        }

        settlement.LinkTransaction(createResult.Value);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
