using System.Text.RegularExpressions;

namespace BakeoffApi.Security;

public static class QueryText
{
    public static string SanitiseForSql(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Trim().ToLowerInvariant();
    }

    public static string Normalise(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return Regex.Replace(value, "[^A-Za-z0-9_-]", string.Empty);
    }
}
