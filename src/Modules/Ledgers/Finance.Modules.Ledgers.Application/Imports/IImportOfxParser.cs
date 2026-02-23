namespace Finance.Modules.Ledgers.Application.Imports;

public interface IImportOfxParser
{
    IReadOnlyList<ImportTransactionDraft> Parse(byte[] fileContent);
}
