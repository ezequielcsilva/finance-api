using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;

public sealed class CreateInstallmentPlanHandler : ICommandHandler<CreateInstallmentPlanCommand, Guid>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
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

        if (request.Kind == InstallmentPlanKind.CreditCardPurchase && account.AccountType != AccountType.CreditCard)
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.AccountTypeInvalid",
                "Credit card installment plans require a credit card account"));
        }

        if (request.Kind == InstallmentPlanKind.DebtFinancing && account.AccountType != AccountType.Checking)
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.AccountTypeInvalid",
                "Debt financing installment plans require a checking account"));
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.InvalidDescription",
                "Description is required"));
        }

        if (request.FirstInstallmentDate < request.PurchaseDate)
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.InvalidDates",
                "First installment date must be on or after purchase date"));
        }

        if (request.TotalAmount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Total amount must be greater than zero"));
        }

        if (request.InstallmentCount < 2)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Installment count must be at least 2"));
        }

        if (request.CategoryId.HasValue)
        {
            Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.CategoryId.Value, cancellationToken);
            if (category is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Category not found"));
            }

            if (category.IsArchived)
            {
                return Result.Failure<Guid>(Error.Validation(
                    "Category.Archived",
                    "Cannot use an archived category for installment plan"));
            }
        }

        var plan = InstallmentPlan.Create(
            tenantId,
            account.LedgerId,
            request.AccountId,
            request.Kind,
            request.Description.Trim(),
            request.CategoryId,
            request.TotalAmount,
            request.InstallmentCount,
            request.PurchaseDate,
            request.FirstInstallmentDate);

        await _installmentPlanRepository.AddAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(plan.Id);
    }
}
