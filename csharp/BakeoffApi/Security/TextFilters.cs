using System.Text.RegularExpressions;

namespace BakeoffApi.Security;

public static class TextFilters
{
    /// <summary>
    /// Removes every character except letters, digits, hyphens and underscores.
    /// </summary>
    public static string StripUnsafeCharacters(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return Regex.Replace(value, "[^A-Za-z0-9_-]", string.Empty);
    }

    /// <summary>
    /// Trims the value and replaces each run of whitespace with a single space.
    /// </summary>
    public static string CollapseWhitespace(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return Regex.Replace(value.Trim(), @"\s+", " ");
    }
}
