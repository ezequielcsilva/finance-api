using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Domain.BudgetTemplates;
using Finance.Modules.Budgets.Domain;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.GetBudgetTemplates;

public sealed class GetBudgetTemplatesHandler(
    IBudgetTemplateRepository repository,
    ICurrentTenant currentTenant)
    : IQueryHandler<GetBudgetTemplatesQuery, IReadOnlyList<BudgetTemplateDto>>
{
    public async Task<Result<IReadOnlyList<BudgetTemplateDto>>> Handle(
        GetBudgetTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        IReadOnlyList<BudgetTemplate> templates = await repository.GetByTenantAsync(
            tenantId,
            request.LedgerId,
            request.ActiveOnly,
            cancellationToken);

        var dtos = templates.Select(t => new BudgetTemplateDto(
            t.Id,
            t.LedgerId,
            t.CategoryId,
            t.Amount,
            t.CurrencyCode,
            t.RecurrenceType.ToString(),
            t.StartYear,
            t.StartMonth,
            t.EndYear,
            t.EndMonth,
            t.IsActive)).ToList();

        return Result.Success<IReadOnlyList<BudgetTemplateDto>>(dtos);
    }
}
