using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.DeleteCategoryBudget;

public sealed class DeleteCategoryBudgetHandler(
    ICategoryBudgetRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<DeleteCategoryBudgetCommand>
{
    public async Task<Result> Handle(DeleteCategoryBudgetCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        CategoryBudget? budget = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (budget is null)
        {
            return Result.Failure(Error.NotFound("Budgets.NotFound", "Category budget not found"));
        }

        await repository.DeleteAsync(budget, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
