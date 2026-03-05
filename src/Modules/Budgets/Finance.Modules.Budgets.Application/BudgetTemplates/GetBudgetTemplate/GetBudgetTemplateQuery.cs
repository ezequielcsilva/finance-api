using Finance.Common.Application.Messaging;
using Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplate;

public sealed record GetBudgetTemplateQuery(Guid TemplateId) : IQuery<BudgetTemplateDto?>;
