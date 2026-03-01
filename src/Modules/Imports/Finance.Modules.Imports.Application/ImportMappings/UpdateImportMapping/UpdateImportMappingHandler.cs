using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.ImportMappings.UpdateImportMapping;

internal sealed class UpdateImportMappingHandler(
    IImportMappingRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<UpdateImportMappingCommand>
{
    public async Task<Result> Handle(UpdateImportMappingCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        ImportMapping? mapping = await repository.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (mapping is null)
        {
            return Result.Failure(Error.NotFound("ImportMapping.NotFound", "Import mapping not found."));
        }

        string? dateCol = string.IsNullOrWhiteSpace(request.DateColumn) ? null : request.DateColumn!.Trim();
        string? amountCol = string.IsNullOrWhiteSpace(request.AmountColumn) ? null : request.AmountColumn!.Trim();
        string? descCol = string.IsNullOrWhiteSpace(request.DescriptionColumn) ? null : request.DescriptionColumn!.Trim();

        mapping.Update(dateCol, amountCol, descCol);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
