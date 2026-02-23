using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.CreateCategoryBudget;

public sealed record CreateCategoryBudgetCommand(
    Guid CategoryId,
    int Year,
    int Month,
    decimal AmountPlanned) : ICommand<Guid>;
