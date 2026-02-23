using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Finance.Modules.Ledgers.Application.Imports;

namespace Finance.Modules.Ledgers.Infrastructure.Imports;

internal sealed class ImportOfxParser : IImportOfxParser
{
    public IReadOnlyList<ImportTransactionDraft> Parse(byte[] fileContent)
    {
        string content = Encoding.UTF8.GetString(fileContent);

        if (content.Contains("<?xml", StringComparison.OrdinalIgnoreCase) ||
            content.Contains("<OFX>", StringComparison.OrdinalIgnoreCase))
        {
            return ParseOfxXml(content);
        }

        return ParseOfxSgml(content);
    }

    private static List<ImportTransactionDraft> ParseOfxXml(string content)
    {
        var result = new List<ImportTransactionDraft>();

        try
        {
            var doc = XDocument.Parse(content);
            foreach (XElement stmt in doc.Descendants()
                .Where(e => e.Name.LocalName.Equals("STMTTRN", StringComparison.OrdinalIgnoreCase)))
            {
                if (TryParseStmtTrn(stmt, out ImportTransactionDraft? draft) && draft is not null)
                {
                    result.Add(draft);
                }
            }
        }
        catch
        {
            return [];
        }

        return result;
    }

    private static bool TryParseStmtTrn(XElement stmt, out ImportTransactionDraft? draft)
    {
        draft = null;

        string? rawDate = GetChildValue(stmt, "DTPOSTED");
        string? rawAmount = GetChildValue(stmt, "TRNAMT");
        string? name = GetChildValue(stmt, "NAME") ?? GetChildValue(stmt, "PAYEE");
        string? memo = GetChildValue(stmt, "MEMO");

        if (string.IsNullOrWhiteSpace(rawDate) || string.IsNullOrWhiteSpace(rawAmount))
        {
            return false;
        }

        if (!TryParseOfxDate(rawDate, out DateTime occurredAtUtc))
        {
            return false;
        }

        if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            return false;
        }

        string description = string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(memo)
            ? "Imported transaction"
            : string.Join(" — ", new[] { name, memo }.Where(s => !string.IsNullOrWhiteSpace(s))!);

        draft = new ImportTransactionDraft(occurredAtUtc, amount, description.Trim(), null);
        return true;
    }

    private static string? GetChildValue(XElement parent, string tagName)
    {
        XElement? child = parent.Elements().FirstOrDefault(e =>
            e.Name.LocalName.Equals(tagName, StringComparison.OrdinalIgnoreCase));
        return child?.Value?.Trim();
    }

    private static List<ImportTransactionDraft> ParseOfxSgml(string content)
    {
        var result = new List<ImportTransactionDraft>();

        MatchCollection matches = Regex.Matches(
            content,
            @"<STMTTRN>(.*?)</STMTTRN>",
            RegexOptions.Singleline | RegexOptions.IgnoreCase);

        foreach (Match match in matches)
        {
            if (match.Success && match.Groups.Count > 1)
            {
                string block = match.Groups[1].Value;
                if (TryParseSgmlBlock(block, out ImportTransactionDraft? draft) && draft is not null)
                {
                    result.Add(draft);
                }
            }
        }

        if (result.Count > 0)
        {
            return result;
        }

        matches = Regex.Matches(
            content,
            @"<STMTTRN>\s*([\s\S]*?)(?=<STMTTRN>|</BANKTRANLIST>|$)",
            RegexOptions.IgnoreCase);

        foreach (Match match in matches)
        {
            if (match.Success && match.Groups.Count > 1)
            {
                string block = match.Groups[1].Value;
                if (TryParseSgmlBlock(block, out ImportTransactionDraft? draft) && draft is not null)
                {
                    result.Add(draft);
                }
            }
        }

        return result;
    }

    private static bool TryParseSgmlBlock(string block, out ImportTransactionDraft? draft)
    {
        draft = null;

        string? rawDate = GetSgmlTagValue(block, "DTPOSTED");
        string? rawAmount = GetSgmlTagValue(block, "TRNAMT");
        string? name = GetSgmlTagValue(block, "NAME") ?? GetSgmlTagValue(block, "PAYEE");
        string? memo = GetSgmlTagValue(block, "MEMO");

        if (string.IsNullOrWhiteSpace(rawDate) || string.IsNullOrWhiteSpace(rawAmount))
        {
            return false;
        }

        if (!TryParseOfxDate(rawDate, out DateTime occurredAtUtc))
        {
            return false;
        }

        if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            return false;
        }

        string description = string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(memo)
            ? "Imported transaction"
            : string.Join(" — ", new[] { name, memo }.Where(s => !string.IsNullOrWhiteSpace(s))!);

        draft = new ImportTransactionDraft(occurredAtUtc, amount, description.Trim(), null);
        return true;
    }

    private static string? GetSgmlTagValue(string block, string tagName)
    {
        Match m = Regex.Match(block, $"<{tagName}>\\s*(.+?)\\s*(?=<|$)", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    private static bool TryParseOfxDate(string value, out DateTime occurredAtUtc)
    {
        occurredAtUtc = default;

        string s = value.Trim();
        if (s.Length < 8)
        {
            return false;
        }

        string datePart = s[..8];
        if (!DateTime.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTime parsed))
        {
            return false;
        }

        if (s.Length >= 14 &&
            int.TryParse(s.AsSpan(8, 2), out int h) &&
            int.TryParse(s.AsSpan(10, 2), out int min) &&
            int.TryParse(s.AsSpan(12, 2), out int sec))
        {
            parsed = parsed.AddHours(h).AddMinutes(min).AddSeconds(sec);
        }

        occurredAtUtc = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        return true;
    }
}
