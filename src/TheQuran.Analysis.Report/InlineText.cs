using System.Text;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Splits text into maximal runs of one script, so that each Arabic run can be marked right-to-left in the Word
/// document. Words are never reordered here: the runs keep the order of the source string, and Word's bidi
/// algorithm orders them on screen. Neutral characters (spaces, digits, punctuation) stay with the Latin runs.
/// </summary>
public static class InlineText
{
    /// <summary>True when <paramref name="c"/> is in an Arabic-script block.</summary>
    public static bool IsArabic(char c) =>
        c is >= '\u0600' and <= '\u06FF'
          or >= '\u0750' and <= '\u077F'
          or >= '\u08A0' and <= '\u08FF'
          or >= '\uFB50' and <= '\uFDFF'
          or >= '\uFE70' and <= '\uFEFF';

    /// <summary>Splits <paramref name="text"/> into runs of one script each, in source order.</summary>
    public static IReadOnlyList<(string Text, InlineKind Kind)> Split(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var parts = new List<(string Text, InlineKind Kind)>();
        var buffer = new StringBuilder();
        InlineKind? current = null;
        foreach (var c in text)
        {
            var kind = IsArabic(c) ? InlineKind.Arabic : InlineKind.Latin;
            if (current is not null && kind != current)
            {
                parts.Add((buffer.ToString(), current.Value));
                buffer.Clear();
            }
            current = kind;
            buffer.Append(c);
        }
        if (current is not null)
            parts.Add((buffer.ToString(), current.Value));
        return parts;
    }
}
