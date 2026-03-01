using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Domain.BudgetTemplates;

namespace Finance.Modules.Budgets.Application.BudgetTemplates.ActivateBudgetTemplate;

public sealed class ActivateBudgetTemplateHandler(
    IBudgetTemplateRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<ActivateBudgetTemplateCommand>
{
    public async Task<Result> Handle(ActivateBudgetTemplateCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        BudgetTemplate? template = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Budgets.TemplateNotFound", "Budget template not found"));
        }

        template.Activate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
