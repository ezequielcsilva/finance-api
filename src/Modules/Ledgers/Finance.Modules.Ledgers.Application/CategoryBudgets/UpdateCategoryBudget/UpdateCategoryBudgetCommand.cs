using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.UpdateCategoryBudget;

public sealed record UpdateCategoryBudgetCommand(Guid CategoryBudgetId, decimal AmountPlanned) : ICommand;
