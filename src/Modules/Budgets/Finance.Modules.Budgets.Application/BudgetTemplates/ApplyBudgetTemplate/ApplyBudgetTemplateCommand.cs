using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.ApplyBudgetTemplate;

public sealed record ApplyBudgetTemplateCommand(
    Guid TemplateId,
    int Year,
    int Month,
    int MonthsAhead,
    int YearsAhead) : ICommand;
