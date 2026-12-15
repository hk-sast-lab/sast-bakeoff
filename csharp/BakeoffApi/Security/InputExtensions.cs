using System.Text;

namespace BakeoffApi.Security;

public static class InputExtensions
{
    /// <summary>
    /// Keeps only letters, digits, hyphens and underscores; every other character is removed.
    /// </summary>
    public static string SanitiseInput(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        foreach (var c in value)
        {
            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }
}
