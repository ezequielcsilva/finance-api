using System.Globalization;
using System.Text;
using System.Text.Json;
using Finance.Modules.Imports.Application.Imports;

namespace Finance.Modules.Imports.Infrastructure.Imports;

internal sealed class CsvParser : ICsvParser
{
    public IReadOnlyList<CsvRow> Parse(Stream stream, CsvMapping mapping)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);

        string? headerLine = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(headerLine))
        {
            return [];
        }

        string[] headers = SplitCsvLine(headerLine);
        int dateCol = ResolveColumnIndex(headers, mapping.DateColumn, "date");
        int amountCol = ResolveColumnIndex(headers, mapping.AmountColumn, "amount", "valor");
        int descCol = ResolveColumnIndex(headers, mapping.DescriptionColumn, "description", "descrição", "descricao");

        var rows = new List<CsvRow>();
        int rowIndex = 0;

        while (reader.ReadLine() is { } line)
        {
            rowIndex++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] values = SplitCsvLine(line);
            if (values.Length == 0)
            {
                continue;
            }

            DateTime date = ParseDate(GetValue(values, dateCol));
            decimal amount = ParseAmount(GetValue(values, amountCol));
            string description = GetValue(values, descCol).Trim();

            string rawJson = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["row"] = rowIndex.ToString(CultureInfo.InvariantCulture),
                ["line"] = line,
                ["values"] = JsonSerializer.Serialize(values)
            });

            rows.Add(new CsvRow(rowIndex, date, amount, description, rawJson));
        }

        return rows;
    }

    private static string[] SplitCsvLine(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString());
        return result.ToArray();
    }

    private static int ResolveColumnIndex(string[] headers, string? mappedName, params string[] fallbacks)
    {
        if (!string.IsNullOrWhiteSpace(mappedName))
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (string.Equals(headers[i].Trim(), mappedName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
        }

        foreach (string fallback in fallbacks)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (string.Equals(headers[i].Trim(), fallback, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
        }

        return 0;
    }

    private static string GetValue(string[] values, int index)
    {
        return index >= 0 && index < values.Length ? values[index].Trim().Trim('"') : string.Empty;
    }

    private static DateTime ParseDate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DateTime.UtcNow.Date;
        }

        string[] formats =
        [
            "yyyy-MM-dd",
            "dd/MM/yyyy",
            "dd-MM-yyyy",
            "MM/dd/yyyy",
            "yyyy/MM/dd"
        ];

        foreach (string format in formats)
        {
            if (DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                return result.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(result, DateTimeKind.Utc) : result;
            }
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
        {
            return parsed.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(parsed, DateTimeKind.Utc) : parsed;
        }

        return DateTime.UtcNow.Date;
    }

    private static decimal ParseAmount(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0;
        }

        string normalized = value
            .Replace("R$", "", StringComparison.OrdinalIgnoreCase)
            .Replace(" ", "")
            .Trim();

        normalized = normalized.Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);

        return decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result)
            ? result
            : 0;
    }
}
