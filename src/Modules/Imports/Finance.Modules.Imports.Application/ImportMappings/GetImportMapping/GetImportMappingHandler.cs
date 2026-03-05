using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.ImportMappings.GetImportMapping;

internal sealed class GetImportMappingHandler(
    IImportMappingRepository repository,
    ICurrentTenant currentTenant) : IQueryHandler<GetImportMappingQuery, ImportMappingDto?>
{
    public async Task<Result<ImportMappingDto?>> Handle(GetImportMappingQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        ImportMapping? mapping = await repository.GetByIdAsync(tenantId, request.MappingId, cancellationToken);

        if (mapping is null)
        {
            return Result.Success<ImportMappingDto?>(null);
        }

        ImportMappingDto dto = new(
            mapping.Id,
            mapping.SourceKey,
            string.IsNullOrEmpty(mapping.DateColumn) ? null : mapping.DateColumn,
            string.IsNullOrEmpty(mapping.AmountColumn) ? null : mapping.AmountColumn,
            string.IsNullOrEmpty(mapping.DescriptionColumn) ? null : mapping.DescriptionColumn,
            mapping.CreatedAtUtc);

        return Result.Success<ImportMappingDto?>(dto);
    }
}
