using System.Text.RegularExpressions;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Replaces the few characters the engine emits that a reader may not have a glyph for.
/// Every string the report draws passes through <see cref="Clean"/>.
/// </summary>
public static class Typeset
{
    private static readonly Regex Congruence = new(@"≡\s*0\s*\(mod\s+(\d+)\)", RegexOptions.Compiled);

    /// <summary>Returns <paramref name="text"/> with congruence and arrow symbols written as words.</summary>
    public static string Clean(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var s = Congruence.Replace(text, m => $"divisible by {m.Groups[1].Value}");
        return s.Replace("≡", "congruent to", StringComparison.Ordinal)
                .Replace("→", "to", StringComparison.Ordinal);
    }
}
