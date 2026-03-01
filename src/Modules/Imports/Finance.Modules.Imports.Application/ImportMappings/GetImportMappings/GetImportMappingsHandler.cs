using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Domain;

namespace Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;

internal sealed class GetImportMappingsHandler(IImportMappingRepository repository, ICurrentTenant currentTenant)
    : IQueryHandler<GetImportMappingsQuery, IReadOnlyList<ImportMappingDto>>
{
    public async Task<Result<IReadOnlyList<ImportMappingDto>>> Handle(GetImportMappingsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        IReadOnlyList<ImportMapping> mappings = await repository.GetAllByTenantAsync(tenantId, cancellationToken);

        IReadOnlyList<ImportMappingDto> dtos = mappings
            .Select(m => new ImportMappingDto(
                m.Id,
                m.SourceKey,
                string.IsNullOrEmpty(m.DateColumn) ? null : m.DateColumn,
                string.IsNullOrEmpty(m.AmountColumn) ? null : m.AmountColumn,
                string.IsNullOrEmpty(m.DescriptionColumn) ? null : m.DescriptionColumn,
                m.CreatedAtUtc))
            .ToList();

        return Result.Success(dtos);
    }
}
