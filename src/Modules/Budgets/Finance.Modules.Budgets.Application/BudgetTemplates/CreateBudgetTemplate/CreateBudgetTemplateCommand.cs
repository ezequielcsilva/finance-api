using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.CreateBudgetTemplate;

public sealed record CreateBudgetTemplateCommand(
    Guid? LedgerId,
    Guid CategoryId,
    decimal Amount,
    string CurrencyCode,
    string RecurrenceType,  // "Monthly" | "Yearly"
    int StartYear,
    int StartMonth,
    int? EndYear,
    int? EndMonth,
    bool IsActive) : ICommand<Guid>;
