using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.ImportMappings.CreateImportMapping;

public sealed record CreateImportMappingCommand(
    string SourceKey,
    string? DateColumn,
    string? AmountColumn,
    string? DescriptionColumn) : ICommand<Guid>;
