namespace Finance.Modules.Imports.Application.Imports;

public interface ICsvParser
{
    IReadOnlyList<CsvRow> Parse(Stream stream, CsvMapping mapping);
}

public sealed record CsvMapping(string? DateColumn, string? AmountColumn, string? DescriptionColumn);

public sealed record CsvRow(int RowIndex, DateTime Date, decimal Amount, string Description, string RawLineJson);
