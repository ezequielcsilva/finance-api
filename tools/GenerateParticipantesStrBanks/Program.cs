using System.Globalization;
using System.Security.Cryptography;
using System.Text;

string csvPath = args.Length > 0 ? args[0] : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "ParticipantesSTR.csv");
if (!File.Exists(csvPath))
{
    Console.Error.WriteLine($"CSV não encontrado: {csvPath}");
    Console.Error.WriteLine("Uso: dotnet run -- <caminho-do-csv>");
    Environment.Exit(1);
}

string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
string outputPath = args.Length > 1 ? args[1] : Path.Combine(repoRoot, "src", "Modules", "Cash", "Finance.Modules.Cash.Domain", "Banks", "ParticipantesStrBanks.generated.cs");

var entries = ParseCsv(csvPath);
string csContent = GenerateCSharpFile(entries);
string fullOutputPath = Path.GetFullPath(outputPath);
Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath)!);
await File.WriteAllTextAsync(fullOutputPath, csContent);
Console.WriteLine($"Gerado: {fullOutputPath} ({entries.Count} bancos)");

static List<(string Code, string Name)> ParseCsv(string path)
{
    var result = new List<(string, string)>();
    string[] lines = File.ReadAllLines(path, Encoding.UTF8);
    if (lines.Length < 2)
        return result;

    int nomeCol = -1, codigoCol = -1;
    string[] headers = SplitCsvLine(lines[0]);
    for (int i = 0; i < headers.Length; i++)
    {
        string h = headers[i].Trim();
        if (h.Equals("Nome_Reduzido", StringComparison.OrdinalIgnoreCase))
            nomeCol = i;
        else if (h.Equals("Número_Código", StringComparison.OrdinalIgnoreCase))
            codigoCol = i;
    }
    if (nomeCol < 0 || codigoCol < 0)
        return result;

    var byCode = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    for (int row = 1; row < lines.Length; row++)
    {
        string[] values = SplitCsvLine(lines[row]);
        if (values.Length <= Math.Max(nomeCol, codigoCol))
            continue;
        string codigo = values[codigoCol].Trim();
        if (string.IsNullOrEmpty(codigo) || codigo.Equals("n/a", StringComparison.OrdinalIgnoreCase))
            continue;
        string nome = Normalize(values[nomeCol].Trim());
        if (string.IsNullOrWhiteSpace(nome))
            nome = values[nomeCol].Trim();
        byCode[codigo] = nome;
    }
    return byCode.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => (x.Key, x.Value)).ToList();
}

static string[] SplitCsvLine(string line)
{
    var result = new List<string>();
    var current = new StringBuilder();
    bool inQuotes = false;
    for (int i = 0; i < line.Length; i++)
    {
        char c = line[i];
        if (c == '"')
            inQuotes = !inQuotes;
        else if (inQuotes)
            current.Append(c);
        else if (c == ',')
        {
            result.Add(current.ToString());
            current.Clear();
        }
        else
            current.Append(c);
    }
    result.Add(current.ToString());
    return result.ToArray();
}

static string Normalize(string s)
{
    if (string.IsNullOrWhiteSpace(s))
        return string.Empty;
    s = s.Trim();
    string[] suffixes = [".", " S.A.", " S/A", " LTDA", " ME", " EPP"];
    foreach (string suffix in suffixes)
    {
        if (s.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            s = s[..^suffix.Length].TrimEnd();
    }
    s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*-\s*CFI\s*$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*-\s*BM\s*$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*,?\s*S\.?A\.?\s*$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    var abbrevs = new (string, string)[]
    {
        (@"\bBCO\b", "Banco"), (@"\bBANCO\b", "Banco"), (@"\bCOOP\b", "Cooperativa"),
        (@"\bCCR\b", "Cooperativa de Crédito"), (@"\bCC\b", "Cooperativa de Crédito"),
        (@"\bCECM\b", "Cooperativa de Economia e Crédito Mútuo"), (@"\bFDO\b", "Fundo"),
        (@"\bINTL\b", "Internacional"), (@"\bCIP\b", "Câmara Interbancária"),
        (@"\bDTVM\b", ""), (@"\bCCTVM\b", ""), (@"\bCFI\b", ""), (@"\bSCFI\b", ""),
        (@"\bSCD\b", ""), (@"\bSCM\b", ""), (@"\bSCMEPP\b", ""), (@"\bIP\b", ""), (@"\bBM\b", ""), (@"\bCV\b", "")
    };
    foreach (var (pat, repl) in abbrevs)
        s = System.Text.RegularExpressions.Regex.Replace(s, pat, repl, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    s = System.Text.RegularExpressions.Regex.Replace(s, @"\s{2,}", " ");
    s = s.Trim();
    s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*-\s*$", "").Trim();
    if (s.Length > 200)
        s = s[..200];
    return ToTitleCase(s);
}

static string ToTitleCase(string value)
{
    if (string.IsNullOrEmpty(value))
        return value;
    string[] low = ["de", "da", "do", "dos", "das", "e", "o", "a"];
    var parts = value.Split(' ');
    var sb = new StringBuilder();
    for (int i = 0; i < parts.Length; i++)
    {
        string w = parts[i];
        if (i > 0 && low.Contains(w.ToLowerInvariant()))
            sb.Append(' ').Append(w.ToLowerInvariant());
        else if (w.Length > 0)
            sb.Append(i > 0 ? " " : "").Append(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(w.ToLowerInvariant()));
    }
    return sb.ToString();
}

static string GuidFromCode(string code)
{
    byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(code));
    var guidBytes = new byte[16];
    Array.Copy(hash, guidBytes, 16);
    return new Guid(guidBytes).ToString();
}

static string GenerateCSharpFile(List<(string Code, string Name)> entries)
{
    var sb = new StringBuilder();
    sb.AppendLine("// <auto-generated />");
    sb.AppendLine("// Gerado por tools/GenerateParticipantesStrBanks a partir de ParticipantesSTR.csv");
    sb.AppendLine("// Colunas: Número_Código, Nome_Reduzido (normalizado)");
    sb.AppendLine();
    sb.AppendLine("namespace Finance.Modules.Cash.Domain.Banks;");
    sb.AppendLine();
    sb.AppendLine("/// <summary>");
    sb.AppendLine("/// Bancos do ParticipantesSTR (BCB) — seed fixo gerado do CSV.");
    sb.AppendLine("/// </summary>");
    sb.AppendLine("public static class ParticipantesStrBanks");
    sb.AppendLine("{");
    sb.AppendLine("    public static readonly IReadOnlyList<ParticipantesStrBankEntry> All =");
    sb.AppendLine("    [");
    foreach (var (code, name) in entries)
    {
        string guid = GuidFromCode(code);
        string escaped = name.Replace("\\", "\\\\").Replace("\"", "\\\"");
        sb.AppendLine($"        new(Guid.Parse(\"{guid}\"), \"{code}\", \"{escaped}\"),");
    }
    sb.AppendLine("    ];");
    sb.AppendLine("}");
    sb.AppendLine();
    sb.AppendLine("public sealed record ParticipantesStrBankEntry(Guid Id, string Code, string Name);");
    return sb.ToString();
}
