using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain;
using Finance.Modules.Budgets.Domain.BudgetTemplates;
using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.ApplyBudgetTemplate;

public sealed class ApplyBudgetTemplateHandler(
    IBudgetTemplateRepository templateRepository,
    ICategoryBudgetRepository budgetRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<ApplyBudgetTemplateCommand>
{
    public async Task<Result> Handle(
        ApplyBudgetTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        BudgetTemplate? template = await templateRepository.FindByIdAsync(tenantId, request.TemplateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Budgets.TemplateNotFound", "Budget template not found"));
        }

        if (!template.IsActive)
        {
            return Result.Failure(Error.Validation("Budgets.TemplateInactive", "Cannot apply inactive template"));
        }

        if (request.Month is < 1 or > 12)
        {
            return Result.Failure(Error.Validation("Budgets.InvalidMonth", "Month must be between 1 and 12"));
        }

        int count = template.RecurrenceType == RecurrenceType.Monthly
            ? request.MonthsAhead
            : request.YearsAhead;

        if (count < 0)
        {
            return Result.Failure(Error.Validation("Budgets.InvalidCount", "MonthsAhead/YearsAhead must be non-negative"));
        }

        var budgetsToUpsert = new List<CategoryBudget>();

        if (template.RecurrenceType == RecurrenceType.Monthly)
        {
            for (int i = 0; i <= count; i++)
            {
                (int y, int m) = AddMonths(request.Year, request.Month, i);
                var budget = CategoryBudget.Create(
                    tenantId,
                    template.LedgerId,
                    template.CategoryId,
                    y,
                    m,
                    template.Amount,
                    template.CurrencyCode,
                    null);
                budgetsToUpsert.Add(budget);
            }
        }
        else
        {
            for (int i = 0; i <= count; i++)
            {
                int y = request.Year + i;
                var budget = CategoryBudget.Create(
                    tenantId,
                    template.LedgerId,
                    template.CategoryId,
                    y,
                    request.Month,
                    template.Amount,
                    template.CurrencyCode,
                    null);
                budgetsToUpsert.Add(budget);
            }
        }

        foreach (CategoryBudget budget in budgetsToUpsert)
        {
            await budgetRepository.AddOrUpdateAsync(budget, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static (int Year, int Month) AddMonths(int year, int month, int count)
    {
        int totalMonths = year * 12 + month + count;
        int zeroBased = totalMonths - 1;
        int newYear = zeroBased / 12;
        int newMonth = zeroBased % 12 + 1;
        return (newYear, newMonth);
    }
}
