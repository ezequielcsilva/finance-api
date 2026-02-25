using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;

public sealed class CreateInstallmentPlanHandler : ICommandHandler<CreateInstallmentPlanCommand, Guid>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateInstallmentPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        if (account.AccountType != AccountType.CreditCard)
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.AccountTypeInvalid",
                "Installment plans are only allowed for credit card accounts"));
        }

        if (request.TotalAmount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Total amount must be greater than zero"));
        }

        if (request.InstallmentCount < 2)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Installment count must be at least 2"));
        }

        var plan = InstallmentPlan.Create(
            tenantId,
            request.AccountId,
            request.TotalAmount,
            request.InstallmentCount);

        await _installmentPlanRepository.AddAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(plan.Id);
    }
}
