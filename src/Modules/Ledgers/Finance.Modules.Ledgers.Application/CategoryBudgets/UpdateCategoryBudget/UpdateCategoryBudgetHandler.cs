using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets.UpdateCategoryBudget;

public sealed class UpdateCategoryBudgetHandler : ICommandHandler<UpdateCategoryBudgetCommand>
{
    private readonly ICategoryBudgetRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateCategoryBudgetHandler(
        ICategoryBudgetRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateCategoryBudgetCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        CategoryBudget? budget = await _repository.FindByIdAsync(tenantId, request.CategoryBudgetId, cancellationToken).ConfigureAwait(false);
        if (budget is null)
        {
            return Result.Failure(Error.NotFound("CategoryBudget.NotFound", "Category budget not found"));
        }

        budget.UpdateAmount(request.AmountPlanned);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
