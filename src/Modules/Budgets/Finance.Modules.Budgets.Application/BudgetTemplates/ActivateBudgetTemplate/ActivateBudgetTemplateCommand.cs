using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.ActivateBudgetTemplate;

public sealed record ActivateBudgetTemplateCommand(Guid Id) : ICommand;
