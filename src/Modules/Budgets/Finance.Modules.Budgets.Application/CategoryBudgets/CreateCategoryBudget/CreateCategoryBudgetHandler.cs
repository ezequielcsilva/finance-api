using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain;
using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.CreateCategoryBudget;

public sealed class CreateCategoryBudgetHandler(
    ICategoryBudgetRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant,
    ICategoryExistenceValidator categoryValidator,
    ILedgerExistenceValidator ledgerValidator)
    : ICommandHandler<CreateCategoryBudgetCommand, Guid>
{
    private const int DefaultMonthlyCount = 11;
    private const int DefaultYearlyCount = 2;

    public async Task<Result<Guid>> Handle(
        CreateCategoryBudgetCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidAmount", "Amount must be positive"));
        }

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidMonth", "Month must be between 1 and 12"));
        }

        if (request.Year is < 2000 or > 2100)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidYear", "Year must be between 2000 and 2100"));
        }

        bool categoryExists = await categoryValidator.ExistsAsync(tenantId, request.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.CategoryNotFound", "Category not found"));
        }

        if (request.LedgerId.HasValue && request.LedgerId.Value != Guid.Empty)
        {
            bool ledgerExists = await ledgerValidator.ExistsAsync(tenantId, request.LedgerId.Value, cancellationToken);
            if (!ledgerExists)
            {
                return Result.Failure<Guid>(Error.Validation("Budgets.LedgerNotFound", "Ledger not found"));
            }
        }

        string currencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "BRL" : request.CurrencyCode.Trim();

        var budget = CategoryBudget.Create(
            tenantId,
            request.LedgerId,
            request.CategoryId,
            request.Year,
            request.Month,
            request.Amount,
            currencyCode,
            request.Notes);

        await repository.AddOrUpdateAsync(budget, cancellationToken);

        ReplicateRequest? replicate = request.Replicate;
        if (replicate is not null && !string.Equals(replicate.Type, "None", StringComparison.OrdinalIgnoreCase))
        {
            int count = replicate.Count ?? (string.Equals(replicate.Type, "Yearly", StringComparison.OrdinalIgnoreCase) ? DefaultYearlyCount : DefaultMonthlyCount);

            if (string.Equals(replicate.Type, "Monthly", StringComparison.OrdinalIgnoreCase) && count > 0)
            {
                for (int i = 1; i <= count; i++)
                {
                    (int y, int m) = AddMonths(request.Year, request.Month, i);
                    var future = CategoryBudget.Create(
                        tenantId,
                        request.LedgerId,
                        request.CategoryId,
                        y,
                        m,
                        request.Amount,
                        currencyCode,
                        request.Notes);
                    await repository.AddOrUpdateAsync(future, cancellationToken);
                }
            }
            else if (string.Equals(replicate.Type, "Yearly", StringComparison.OrdinalIgnoreCase) && count > 0)
            {
                for (int i = 1; i <= count; i++)
                {
                    int y = request.Year + i;
                    var future = CategoryBudget.Create(
                        tenantId,
                        request.LedgerId,
                        request.CategoryId,
                        y,
                        request.Month,
                        request.Amount,
                        currencyCode,
                        request.Notes);
                    await repository.AddOrUpdateAsync(future, cancellationToken);
                }
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(budget.Id);
    }

    private static (int Year, int Month) AddMonths(int year, int month, int count)
    {
        int totalMonths = year * 12 + month + count;
        int zeroBased = totalMonths - 1;
        int newYear = zeroBased / 12;
        int newMonth = zeroBased % 12 + 1;
        return (newYear, newMonth);
    }
}
