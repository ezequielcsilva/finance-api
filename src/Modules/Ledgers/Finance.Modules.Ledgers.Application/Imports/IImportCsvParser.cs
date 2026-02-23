namespace Finance.Modules.Ledgers.Application.Imports;

public interface IImportCsvParser
{
    IReadOnlyList<ImportTransactionDraft> Parse(byte[] fileContent, CsvColumnMapping? columnMapping = null);
}
