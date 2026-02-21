using System.Globalization;
using Finance.Common.Application.Localization;

namespace Finance.Common.Resources;

internal sealed class CategoryLocalizationService : ICategoryLocalization
{
    public string GetDisplayGroup(string group, CultureInfo? culture = null)
    {
        var key = $"Group_{group}";
        var value = Categories.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        return value ?? group;
    }

    public string GetDisplayName(string group, string name, CultureInfo? culture = null)
    {
        var key = $"Name_{group}_{name}";
        var value = Categories.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        return value ?? name;
    }
}
