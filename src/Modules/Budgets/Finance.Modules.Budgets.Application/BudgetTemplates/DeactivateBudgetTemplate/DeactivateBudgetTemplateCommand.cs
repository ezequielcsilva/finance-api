using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.DeactivateBudgetTemplate;

public sealed record DeactivateBudgetTemplateCommand(Guid Id) : ICommand;
