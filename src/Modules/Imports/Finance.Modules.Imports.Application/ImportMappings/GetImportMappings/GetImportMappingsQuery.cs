using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;

public sealed record GetImportMappingsQuery : IQuery<IReadOnlyList<ImportMappingDto>>;
