using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.GetCategoryBudgets;

public sealed record GetCategoryBudgetsQuery(int Year, int Month) : IQuery<IReadOnlyList<CategoryBudgetResponse>>;
