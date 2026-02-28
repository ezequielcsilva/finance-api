using Finance.Common.Application.Clock;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Accounts;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;

public sealed class CreateInstallmentPlanHandler : ICommandHandler<CreateInstallmentPlanCommand, Guid>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IDateTimeProvider dateTimeProvider)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _dateTimeProvider = dateTimeProvider;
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

        DateOnly effectivePurchaseDate = request.PurchaseDate ?? DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        DateOnly effectiveFirstInstallmentDate = request.FirstInstallmentDate
            ?? CalculateFirstInstallmentDate(account, request.Kind, effectivePurchaseDate);

        if (request.FirstInstallmentDate is null && request.Kind == InstallmentPlanKind.CreditCardPurchase &&
            (!account.ClosingDay.HasValue || !account.DueDay.HasValue))
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.CreditCardRequiresClosingDueDay",
                "Credit card account must have ClosingDay and DueDay to auto-calculate first installment date. Provide FirstInstallmentDate explicitly or configure the account."));
        }

        if (effectiveFirstInstallmentDate < effectivePurchaseDate)
        {
            return Result.Failure<Guid>(Error.Validation(
                "InstallmentPlan.InvalidDates",
                "First installment date must be on or after purchase date"));
        }

        if (request.TotalAmount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Total amount must be greater than zero"));
        }

        if (request.Kind == InstallmentPlanKind.CreditCardPurchase && request.InstallmentCount < 1)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Credit card purchase installment count must be at least 1"));
        }

        if (request.Kind == InstallmentPlanKind.DebtFinancing && request.InstallmentCount < 2)
        {
            return Result.Failure<Guid>(Error.Validation("InstallmentPlan.Invalid", "Debt financing installment count must be at least 2"));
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
            effectivePurchaseDate,
            effectiveFirstInstallmentDate);

        await _installmentPlanRepository.AddAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(plan.Id);
    }

    /// <summary>
    /// Calculates FirstInstallmentDate when not provided. For CreditCardPurchase: uses ClosingDay/DueDay.
    /// Rule: if PurchaseDate.Day &lt;= ClosingDay, first due this month; else next month.
    /// </summary>
    private static DateOnly CalculateFirstInstallmentDate(Account account, InstallmentPlanKind kind, DateOnly purchaseDate)
    {
        if (kind != InstallmentPlanKind.CreditCardPurchase || account.AccountType != AccountType.CreditCard ||
            !account.ClosingDay.HasValue || !account.DueDay.HasValue)
        {
            return purchaseDate;
        }

        int closingDay = Math.Clamp(account.ClosingDay!.Value, 1, 31);
        int dueDay = Math.Clamp(account.DueDay!.Value, 1, 31);
        int year = purchaseDate.Year;
        int month = purchaseDate.Month;

        if (purchaseDate.Day <= closingDay)
        {
            int day = Math.Min(dueDay, DateTime.DaysInMonth(year, month));
            var firstDue = new DateOnly(year, month, day);
            if (firstDue >= purchaseDate)
            {
                return firstDue;
            }
            var nextMonth = purchaseDate.AddMonths(1);
            return new DateOnly(nextMonth.Year, nextMonth.Month, Math.Min(dueDay, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month)));
        }
        else
        {
            var nextMonth = purchaseDate.AddMonths(1);
            int day = Math.Min(dueDay, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
            return new DateOnly(nextMonth.Year, nextMonth.Month, day);
        }
    }
}
