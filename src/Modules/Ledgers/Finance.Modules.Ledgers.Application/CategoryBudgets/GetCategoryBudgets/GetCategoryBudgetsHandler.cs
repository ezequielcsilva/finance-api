using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.GetCategoryBudgets;

public sealed class GetCategoryBudgetsHandler : IQueryHandler<GetCategoryBudgetsQuery, IReadOnlyList<CategoryBudgetResponse>>
{
    private readonly ICategoryBudgetRepository _repository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetCategoryBudgetsHandler(
        ICategoryBudgetRepository repository,
        ITransactionRepository transactionRepository,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _transactionRepository = transactionRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CategoryBudgetResponse>>> Handle(GetCategoryBudgetsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Year is < 2000 or > 2100 || request.Month is < 1 or > 12)
        {
            return Result.Failure<IReadOnlyList<CategoryBudgetResponse>>(
                Error.Validation("CategoryBudget.InvalidPeriod", "Year and month must be valid"));
        }

        IReadOnlyList<CategoryBudget> budgets = await _repository.GetByTenantYearMonthAsync(tenantId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);

        var response = new List<CategoryBudgetResponse>();
        foreach (CategoryBudget b in budgets)
        {
            decimal amountSpent = await _transactionRepository.GetSpentByCategoryInPeriodAsync(
                tenantId, b.CategoryId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);

            decimal remaining = b.AmountPlanned - amountSpent;
            decimal? percentageUsed = b.AmountPlanned > 0
                ? Math.Round(amountSpent / b.AmountPlanned * 100, 2)
                : null;

            response.Add(new CategoryBudgetResponse(
                b.Id,
                b.CategoryId,
                b.Year,
                b.Month,
                b.AmountPlanned,
                amountSpent,
                remaining,
                percentageUsed));
        }

        return Result.Success<IReadOnlyList<CategoryBudgetResponse>>(response);
    }
}
