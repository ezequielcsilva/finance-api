using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.ImportMappings.UpdateImportMapping;

public sealed record UpdateImportMappingCommand(
    Guid Id,
    string? DateColumn,
    string? AmountColumn,
    string? DescriptionColumn) : ICommand;
