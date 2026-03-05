using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Tenants.UpdateTenant;

internal sealed class UpdateTenantHandler(
    ITenantRepository tenantRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateTenantCommand>
{
    public async Task<Result> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        Domain.Tenants.Tenant? tenant = await tenantRepository.GetByIdAsync(request.TenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure(Error.NotFound("Tenant.NotFound", "Tenant não encontrado."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure(Error.Validation("Tenant.InvalidName", "Nome do tenant é obrigatório."));
        }

        tenant.UpdateName(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
