using System.Globalization;
using System.Resources;
using System.Collections;
using Finance.Common.Application.Localization;

namespace Finance.Common.Resources;

public sealed class CategoryLocalizationService : ICategoryLocalization
{
    private static readonly Lazy<Dictionary<string, string>> GroupKeyByPtValue =
        new(BuildGroupKeyByPtValue);

    private static readonly Lazy<Dictionary<string, string>> NameKeyByPtComposite =
        new(BuildNameKeyByPtComposite);

    public string GetDisplayGroup(string group, CultureInfo? culture = null)
    {
        string? resolvedKey = ResolveGroupKey(group);
        string? value = resolvedKey is null
            ? null
            : Categories.GetString(resolvedKey, culture ?? CultureInfo.CurrentUICulture);

        return value ?? group;
    }

    public string GetDisplayName(string group, string name, CultureInfo? culture = null)
    {
        string? resolvedGroupKey = ResolveGroupKey(group);
        string? resolvedNameKey = ResolveNameKey(group, name, resolvedGroupKey);
        string? value = resolvedNameKey is null
            ? null
            : Categories.GetString(resolvedNameKey, culture ?? CultureInfo.CurrentUICulture);

        return value ?? name;
    }

    private static string? ResolveGroupKey(string group)
    {
        string directKey = $"Group_{group}";
        if (Categories.GetString(directKey, new CultureInfo("pt-BR")) is not null)
        {
            return directKey;
        }

        return GroupKeyByPtValue.Value.TryGetValue(group, out string? mapped) ? mapped : null;
    }

    private static string? ResolveNameKey(string group, string name, string? resolvedGroupKey)
    {
        string directKey = $"Name_{group}_{name}";
        if (Categories.GetString(directKey, new CultureInfo("pt-BR")) is not null)
        {
            return directKey;
        }

        if (resolvedGroupKey is null)
        {
            return null;
        }

        string groupToken = resolvedGroupKey["Group_".Length..];
        string composite = $"{groupToken}|{name}";
        return NameKeyByPtComposite.Value.TryGetValue(composite, out string? mapped) ? mapped : null;
    }

    private static Dictionary<string, string> BuildGroupKeyByPtValue()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string key, string value) in ReadPtBrEntries())
        {
            if (!key.StartsWith("Group_", StringComparison.Ordinal))
            {
                continue;
            }

            map[value] = key;
        }

        return map;
    }

    private static Dictionary<string, string> BuildNameKeyByPtComposite()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string key, string value) in ReadPtBrEntries())
        {
            if (!key.StartsWith("Name_", StringComparison.Ordinal))
            {
                continue;
            }

            int separator = key.IndexOf('_', "Name_".Length);
            if (separator < 0 || separator + 1 >= key.Length)
            {
                continue;
            }

            string groupToken = key["Name_".Length..separator];
            string composite = $"{groupToken}|{value}";
            map[composite] = key;
        }

        return map;
    }

    private static IEnumerable<(string Key, string Value)> ReadPtBrEntries()
    {
        ResourceSet? resourceSet = Categories.ResourceManager.GetResourceSet(new CultureInfo("pt-BR"), createIfNotExists: true, tryParents: true);
        if (resourceSet is null)
        {
            yield break;
        }

        foreach (DictionaryEntry entry in resourceSet)
        {
            if (entry.Key is string key && entry.Value is string value)
            {
                yield return (key, value);
            }
        }
    }
}
