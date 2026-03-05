using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;
using Finance.Modules.Budgets.Domain.BudgetTemplates;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplate;

internal sealed class GetBudgetTemplateHandler(
    IBudgetTemplateRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetBudgetTemplateQuery, BudgetTemplateDto?>
{
    public async Task<Result<BudgetTemplateDto?>> Handle(GetBudgetTemplateQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        BudgetTemplate? template = await repository.FindByIdAsync(tenantId, request.TemplateId, cancellationToken);

        if (template is null)
        {
            return Result.Success<BudgetTemplateDto?>(null);
        }

        BudgetTemplateDto dto = new(
            template.Id,
            template.LedgerId,
            template.CategoryId,
            template.Amount,
            template.CurrencyCode,
            template.RecurrenceType.ToString(),
            template.StartYear,
            template.StartMonth,
            template.EndYear,
            template.EndMonth,
            template.IsActive);

        return Result.Success<BudgetTemplateDto?>(dto);
    }
}
