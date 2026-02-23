using System.Globalization;
using System.Text;
using Finance.Modules.Ledgers.Application.Imports;

namespace Finance.Modules.Ledgers.Infrastructure.Imports;

internal sealed class ImportCsvParser : IImportCsvParser
{
    public IReadOnlyList<ImportTransactionDraft> Parse(byte[] fileContent, CsvColumnMapping? columnMapping = null)
    {
        using var stream = new MemoryStream(fileContent);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var result = new List<ImportTransactionDraft>();
        string? headerLine = reader.ReadLine();

        if (string.IsNullOrWhiteSpace(headerLine))
        {
            return result;
        }

        char delimiter = headerLine.Contains(';') ? ';' : ',';
        string[] headers = Split(headerLine, delimiter);

        string[] dateCandidates = GetCandidates(columnMapping?.DateColumn, "date", "data", "occurredAtUtc", "occurred_at");
        string[] amountCandidates = GetCandidates(columnMapping?.AmountColumn, "amount", "valor");
        string[] descriptionCandidates = GetCandidates(columnMapping?.DescriptionColumn, "description", "descricao", "histórico", "historico");

        int dateIndex = IndexOf(headers, dateCandidates);
        int amountIndex = IndexOf(headers, amountCandidates);
        int descriptionIndex = IndexOf(headers, descriptionCandidates);

        if (dateIndex < 0 || amountIndex < 0 || descriptionIndex < 0)
        {
            return result;
        }

        while (!reader.EndOfStream)
        {
            string? line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] columns = Split(line, delimiter);
            if (columns.Length <= Math.Max(dateIndex, Math.Max(amountIndex, descriptionIndex)))
            {
                continue;
            }

            string rawDate = columns[dateIndex].Trim();
            string rawAmount = columns[amountIndex].Trim();
            string rawDescription = columns[descriptionIndex].Trim();

            if (!TryParseDate(rawDate, out DateTime occurredAtUtc))
            {
                continue;
            }

            if (!TryParseAmount(rawAmount, out decimal amount))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(rawDescription))
            {
                rawDescription = "Imported transaction";
            }

            result.Add(new ImportTransactionDraft(occurredAtUtc, amount, rawDescription, null));
        }

        return result;
    }

    private static string[] Split(string line, char delimiter)
    {
        return line.Split(delimiter).Select(value => value.Trim().Trim('"')).ToArray();
    }

    private static string[] GetCandidates(string? custom, params string[] defaults)
    {
        if (!string.IsNullOrWhiteSpace(custom))
        {
            return [custom.Trim(), .. defaults];
        }

        return defaults;
    }

    private static int IndexOf(string[] headers, params string[] candidates)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            string current = headers[i].Trim();
            if (candidates.Any(candidate => string.Equals(current, candidate, StringComparison.OrdinalIgnoreCase)))
            {
                return i;
            }
        }

        return -1;
    }

    private static bool TryParseDate(string value, out DateTime occurredAtUtc)
    {
        string[] formats =
        [
            "yyyy-MM-dd",
            "dd/MM/yyyy",
            "MM/dd/yyyy",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ssZ",
            "dd/MM/yyyy HH:mm:ss"
        ];

        if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTime parsedExact))
        {
            occurredAtUtc = DateTime.SpecifyKind(parsedExact, DateTimeKind.Utc);
            return true;
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTime parsed))
        {
            occurredAtUtc = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
            return true;
        }

        occurredAtUtc = default;
        return false;
    }

    private static bool TryParseAmount(string value, out decimal amount)
    {
        if (decimal.TryParse(value, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.InvariantCulture, out amount))
        {
            return true;
        }

        if (decimal.TryParse(value, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, new CultureInfo("pt-BR"), out amount))
        {
            return true;
        }

        amount = 0m;
        return false;
    }
}
