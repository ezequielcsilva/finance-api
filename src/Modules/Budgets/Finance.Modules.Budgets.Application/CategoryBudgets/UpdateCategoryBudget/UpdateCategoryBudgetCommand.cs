using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.UpdateCategoryBudget;

public sealed record UpdateCategoryBudgetCommand(
    Guid Id,
    decimal? Amount,
    string? Notes) : ICommand;
