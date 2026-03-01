using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Domain;
using Finance.Modules.Budgets.Domain.BudgetTemplates;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.CreateBudgetTemplate;

public sealed class CreateBudgetTemplateHandler(
    IBudgetTemplateRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant,
    ICategoryExistenceValidator categoryValidator,
    ILedgerExistenceValidator ledgerValidator)
    : ICommandHandler<CreateBudgetTemplateCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateBudgetTemplateCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidAmount", "Amount must be positive"));
        }

        if (request.StartMonth is < 1 or > 12)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidMonth", "StartMonth must be between 1 and 12"));
        }

        if (request.EndMonth.HasValue && request.EndMonth.Value is < 1 or > 12)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.InvalidMonth", "EndMonth must be between 1 and 12"));
        }

        bool categoryExists = await categoryValidator.ExistsAsync(tenantId, request.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.CategoryNotFound", "Category not found"));
        }

        if (request.LedgerId.HasValue && request.LedgerId.Value != Guid.Empty)
        {
            bool ledgerExists = await ledgerValidator.ExistsAsync(tenantId, request.LedgerId.Value, cancellationToken);
            if (!ledgerExists)
            {
                return Result.Failure<Guid>(Error.Validation("Budgets.LedgerNotFound", "Ledger not found"));
            }
        }

        RecurrenceType recurrenceType;
        switch (request.RecurrenceType.ToUpperInvariant())
        {
            case "MONTHLY":
                recurrenceType = RecurrenceType.Monthly;
                break;
            case "YEARLY":
                recurrenceType = RecurrenceType.Yearly;
                break;
            default:
                return Result.Failure<Guid>(Error.Validation("Budgets.InvalidRecurrenceType", "RecurrenceType must be Monthly or Yearly"));
        }

        string currencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "BRL" : request.CurrencyCode.Trim();

        try
        {
            var template = BudgetTemplate.Create(
                tenantId,
                request.LedgerId,
                request.CategoryId,
                request.Amount,
                currencyCode,
                recurrenceType,
                request.StartYear,
                request.StartMonth,
                request.EndYear,
                request.EndMonth,
                request.IsActive);

            await repository.AddAsync(template, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(template.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Budgets.Validation", ex.Message));
        }
    }
}
