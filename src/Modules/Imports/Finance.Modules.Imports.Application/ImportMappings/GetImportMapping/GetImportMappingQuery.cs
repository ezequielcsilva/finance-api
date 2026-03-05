using Finance.Common.Application.Messaging;
using Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;

namespace Finance.Modules.Imports.Application.ImportMappings.GetImportMapping;

public sealed record GetImportMappingQuery(Guid MappingId) : IQuery<ImportMappingDto?>;
