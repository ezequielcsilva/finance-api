using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.DeleteCategoryBudget;

public sealed record DeleteCategoryBudgetCommand(Guid Id) : ICommand;
