using System.Globalization;

namespace Finance.Common.Application.Localization;

public interface ICategoryLocalization
{
    string GetDisplayGroup(string group, CultureInfo? culture = null);
    string GetDisplayName(string group, string name, CultureInfo? culture = null);
}
