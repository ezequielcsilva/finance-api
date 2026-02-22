using System.Globalization;
using Finance.Common.Application.Localization;

namespace Finance.Common.Resources;

public sealed class CategoryLocalizationService : ICategoryLocalization
{
    public string GetDisplayGroup(string group, CultureInfo? culture = null)
    {
        string key = $"Group_{group}";
        string? value = Categories.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        return value ?? group;
    }

    public string GetDisplayName(string group, string name, CultureInfo? culture = null)
    {
        string key = $"Name_{group}_{name}";
        string? value = Categories.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        return value ?? name;
    }
}
