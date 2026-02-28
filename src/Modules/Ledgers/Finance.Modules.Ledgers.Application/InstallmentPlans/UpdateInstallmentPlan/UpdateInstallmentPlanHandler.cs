using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.UpdateInstallmentPlan;

public sealed class UpdateInstallmentPlanHandler : ICommandHandler<UpdateInstallmentPlanCommand>
{
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateInstallmentPlanHandler(
        IInstallmentPlanRepository installmentPlanRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _installmentPlanRepository = installmentPlanRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateInstallmentPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, request.InstallmentPlanId, cancellationToken).ConfigureAwait(false);
        if (plan is null)
        {
            return Result.Failure(Error.NotFound("InstallmentPlan.NotFound", "Installment plan not found"));
        }

        if (request.Description is { } d && string.IsNullOrWhiteSpace(d))
        {
            return Result.Failure(Error.Validation(
                "InstallmentPlan.InvalidDescription",
                "Description cannot be empty"));
        }

        DateOnly purchaseDate = request.PurchaseDate ?? plan.PurchaseDate;
        DateOnly firstInstallmentDate = request.FirstInstallmentDate ?? plan.FirstInstallmentDate;

        if (firstInstallmentDate < purchaseDate)
        {
            return Result.Failure(Error.Validation(
                "InstallmentPlan.InvalidDates",
                "First installment date must be on or after purchase date"));
        }

        if (request.TotalAmount is { } totalAmount && totalAmount <= 0)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Total amount must be greater than zero"));
        }

        if (request.InstallmentCount is { } count && count < 2)
        {
            return Result.Failure(Error.Validation("InstallmentPlan.Invalid", "Installment count must be at least 2"));
        }

        if (request.CategoryId.HasValue)
        {
            var category = await _categoryRepository.FindByIdAsync(tenantId, request.CategoryId.Value, cancellationToken).ConfigureAwait(false);
            if (category is null)
            {
                return Result.Failure(Error.NotFound("Category.NotFound", "Category not found"));
            }

            if (category.IsArchived)
            {
                return Result.Failure(Error.Validation(
                    "Category.Archived",
                    "Cannot use an archived category for installment plan"));
            }
        }

        plan.Update(
            request.Description?.Trim(),
            request.CategoryId,
            request.TotalAmount,
            request.InstallmentCount,
            request.PurchaseDate,
            request.FirstInstallmentDate);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
