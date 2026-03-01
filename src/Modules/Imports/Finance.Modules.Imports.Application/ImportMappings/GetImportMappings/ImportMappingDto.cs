namespace Finance.Modules.Imports.Application.ImportMappings.GetImportMappings;

public sealed record ImportMappingDto(
    Guid Id,
    string SourceKey,
    string? DateColumn,
    string? AmountColumn,
    string? DescriptionColumn,
    DateTime CreatedAtUtc);
