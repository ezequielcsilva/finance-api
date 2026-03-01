using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.ImportMappings.CreateImportMapping;

internal sealed class CreateImportMappingHandler(
    IImportMappingRepository repository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant)
    : ICommandHandler<CreateImportMappingCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateImportMappingCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (string.IsNullOrWhiteSpace(request.SourceKey))
        {
            return Result.Failure<Guid>(Error.Validation("ImportMapping.SourceKeyRequired", "SourceKey is required."));
        }

        string sourceKey = request.SourceKey.Trim();
        ImportMapping? existing = await repository.GetBySourceKeyAsync(tenantId, sourceKey, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<Guid>(Error.Conflict("ImportMapping.DuplicateSourceKey", "A mapping with this SourceKey already exists for this tenant."));
        }

        var id = Guid.NewGuid();
        string? dateCol = string.IsNullOrWhiteSpace(request.DateColumn) ? null : request.DateColumn!.Trim();
        string? amountCol = string.IsNullOrWhiteSpace(request.AmountColumn) ? null : request.AmountColumn!.Trim();
        string? descCol = string.IsNullOrWhiteSpace(request.DescriptionColumn) ? null : request.DescriptionColumn!.Trim();
        var mapping = new ImportMapping(id, tenantId, sourceKey, dateCol, amountCol, descCol);

        await repository.AddAsync(mapping, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(id);
    }
}
