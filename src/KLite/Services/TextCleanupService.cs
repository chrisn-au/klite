using System.Text.RegularExpressions;

namespace KLite.Services;

public static partial class TextCleanupService
{
    public static string Clean(string text, bool keepLineBreaks)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Normalize Unicode whitespace characters to regular spaces
        text = UnicodeWhitespace().Replace(text, " ");

        if (!keepLineBreaks)
        {
            // Collapse all whitespace (including newlines) into single spaces
            text = AllWhitespace().Replace(text, " ");
        }
        else
        {
            // Normalize line endings
            text = text.Replace("\r\n", "\n").Replace("\r", "\n");
            // Collapse 3+ blank lines into double newline
            text = ExcessiveNewlines().Replace(text, "\n\n");
            // Collapse runs of spaces/tabs within lines
            text = InlineWhitespace().Replace(text, " ");
        }

        return text.Trim();
    }

    [GeneratedRegex(@"[\u00A0\u2000-\u200B\u202F\u205F\u3000]")]
    private static partial Regex UnicodeWhitespace();

    [GeneratedRegex(@"\s+")]
    private static partial Regex AllWhitespace();

    [GeneratedRegex(@"\n{3,}")]
    private static partial Regex ExcessiveNewlines();

    [GeneratedRegex(@"[^\S\n]+")]
    private static partial Regex InlineWhitespace();
}
