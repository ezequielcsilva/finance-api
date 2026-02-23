namespace Finance.Modules.Ledgers.Application.Imports;

/// <summary>
/// Optional column mapping for CSV import. When null, default column names are used.
/// </summary>
public sealed record CsvColumnMapping(
    string? DateColumn = null,
    string? AmountColumn = null,
    string? DescriptionColumn = null);
