using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;

public sealed record GetBudgetTemplatesQuery(
    Guid? LedgerId,
    bool? ActiveOnly) : IQuery<IReadOnlyList<BudgetTemplateDto>>;

public sealed record BudgetTemplateDto(
    Guid Id,
    Guid? LedgerId,
    Guid CategoryId,
    decimal Amount,
    string CurrencyCode,
    string RecurrenceType,
    int StartYear,
    int StartMonth,
    int? EndYear,
    int? EndMonth,
    bool IsActive);
