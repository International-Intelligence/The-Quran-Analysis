using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Builds the text runs of the Word report. Latin text gets Latin size and weight. Every Arabic run is marked
/// right-to-left (w:rtl), gets the complex-script font and a complex-script size three points above the Latin size,
/// and is tagged with Arabic as its complex-script language.
/// </summary>
internal static class WordRuns
{
    /// <summary>Complex-script font. Traditional Arabic ships with Office on Windows; the report does not embed fonts.</summary>
    public const string ComplexScriptFont = "Traditional Arabic";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>The runs of <paramref name="text"/>, in source order, one per script.</summary>
    /// <param name="text">Text to write. Empty text gives no runs.</param>
    /// <param name="format">The paragraph style the runs sit in; its size is used.</param>
    /// <param name="bold">True to make the runs bold, in addition to the style's weight.</param>
    /// <param name="color">Hex colour for the runs, or null for the style's colour.</param>
    public static IEnumerable<Run> For(string text, WordTextFormat format, bool bold, string? color)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(format);

        bool weight = bold || format.Bold;
        foreach (var (part, kind) in InlineText.Split(text))
        {
            yield return kind == InlineKind.Arabic
                ? ArabicRun(part, format, weight, color)
                : LatinRun(part, format, weight, color);
        }
    }

    private static Run LatinRun(string text, WordTextFormat format, bool bold, string? color)
    {
        var props = new RunProperties();
        if (bold) props.Append(new Bold());
        if (color is not null) props.Append(new Color { Val = color });
        props.Append(new FontSize { Val = format.HalfPoints.ToString(Inv) });
        return new Run(props, TextOf(text));
    }

    private static Run ArabicRun(string text, WordTextFormat format, bool bold, string? color)
    {
        var props = new RunProperties();
        props.Append(new RunFonts { ComplexScript = ComplexScriptFont });
        if (bold)
        {
            props.Append(new Bold());
            props.Append(new BoldComplexScript());
        }
        if (color is not null) props.Append(new Color { Val = color });
        props.Append(new FontSize { Val = format.HalfPoints.ToString(Inv) });
        props.Append(new FontSizeComplexScript { Val = format.ArabicHalfPoints.ToString(Inv) });
        props.Append(new RightToLeftText());
        props.Append(new ComplexScript());
        props.Append(new Languages { Bidi = "ar-SA" });
        return new Run(props, TextOf(text));
    }

    private static Text TextOf(string text) => new(text) { Space = SpaceProcessingModeValues.Preserve };
}
