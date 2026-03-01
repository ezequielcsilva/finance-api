using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.UpdateCategoryBudget;

public sealed class UpdateCategoryBudgetHandler(
    ICategoryBudgetRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<UpdateCategoryBudgetCommand>
{
    public async Task<Result> Handle(UpdateCategoryBudgetCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        CategoryBudget? budget = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (budget is null)
        {
            return Result.Failure(Error.NotFound("Budgets.NotFound", "Category budget not found"));
        }

        if (request.Amount.HasValue && request.Amount.Value <= 0)
        {
            return Result.Failure(Error.Validation("Budgets.InvalidAmount", "Amount must be positive"));
        }

        try
        {
            budget.Update(
                request.Amount ?? budget.Amount,
                request.Notes ?? budget.Notes);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("Budgets.Validation", ex.Message));
        }
    }
}
