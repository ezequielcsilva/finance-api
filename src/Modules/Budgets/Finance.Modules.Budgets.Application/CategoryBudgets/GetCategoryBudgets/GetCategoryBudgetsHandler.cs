using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.GetCategoryBudgets;

public sealed class GetCategoryBudgetsHandler(
    ICategoryBudgetRepository repository,
    ICurrentTenant currentTenant)
    : IQueryHandler<GetCategoryBudgetsQuery, IReadOnlyList<CategoryBudgetDto>>
{
    public async Task<Result<IReadOnlyList<CategoryBudgetDto>>> Handle(
        GetCategoryBudgetsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure<IReadOnlyList<CategoryBudgetDto>>(
                Error.Validation("Budgets.InvalidMonth", "Month must be between 1 and 12"));
        }

        IReadOnlyList<CategoryBudget> budgets = await repository.GetByPeriodAsync(
            tenantId,
            request.Year,
            request.Month,
            request.LedgerId,
            cancellationToken);

        var dtos = budgets.Select(b => new CategoryBudgetDto(
            b.Id,
            b.LedgerId,
            b.CategoryId,
            b.Amount,
            b.CurrencyCode,
            b.Notes,
            b.PeriodYear,
            b.PeriodMonth)).ToList();

        return Result.Success<IReadOnlyList<CategoryBudgetDto>>(dtos);
    }
}
