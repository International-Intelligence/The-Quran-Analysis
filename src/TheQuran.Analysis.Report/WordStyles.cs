using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TheQuran.Analysis.Report;

/// <summary>
/// The paragraph styles of the Word report. Heading 1 and Heading 2 use Word's built-in names and carry outline
/// levels, so the navigation pane lists the sections. Latin text is Calibri, which ships with Office; the report
/// embeds no fonts. The document language is en-GB.
/// </summary>
internal static class WordStyles
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static readonly WordTextFormat Normal = new("Normal", 20, false, WordPalette.Ink);
    public static readonly WordTextFormat Title = new("Title", 52, true, WordPalette.Accent);
    public static readonly WordTextFormat Subtitle = new("Subtitle", 24, false, WordPalette.Muted);
    public static readonly WordTextFormat Heading1 = new("Heading1", 32, true, WordPalette.Accent);
    public static readonly WordTextFormat Heading2 = new("Heading2", 24, true, WordPalette.Accent);
    public static readonly WordTextFormat Headline = new("Headline", 28, true, WordPalette.Ink);
    public static readonly WordTextFormat TableText = new("TableText", 18, false, WordPalette.Ink);
    public static readonly WordTextFormat TableHeading = new("TableHeading", 18, true, WordPalette.White);
    public static readonly WordTextFormat VerseReference = new("VerseReference", 16, true, WordPalette.Accent);
    public static readonly WordTextFormat VerseArabic = new("VerseArabic", 32, false, WordPalette.ArabicInk);
    public static readonly WordTextFormat VerseTranslation = new("VerseTranslation", 19, false, WordPalette.Ink);
    public static readonly WordTextFormat Header = new("Header", 15, false, WordPalette.Muted);
    public static readonly WordTextFormat Footer = new("Footer", 15, false, WordPalette.Muted);

    /// <summary>The complete styles part: document defaults and every paragraph style the report uses.</summary>
    public static Styles Build()
    {
        var styles = new Styles();
        styles.Append(Defaults());
        styles.Append(ParaStyle(Normal, "Normal", isDefault: true, after: 120, line: 264));
        styles.Append(ParaStyle(Title, "Title", after: 120, keepNext: true));
        styles.Append(ParaStyle(Subtitle, "Subtitle", after: 240));
        styles.Append(ParaStyle(Heading1, "heading 1", before: 320, after: 120, keepNext: true, outline: 0));
        styles.Append(ParaStyle(Heading2, "heading 2", before: 240, after: 80, keepNext: true, outline: 1));
        styles.Append(ParaStyle(Headline, "Headline", custom: true, after: 60));
        styles.Append(ParaStyle(TableText, "Table Text", custom: true));
        styles.Append(ParaStyle(TableHeading, "Table Heading", custom: true, basedOn: "TableText"));
        styles.Append(ParaStyle(VerseReference, "Verse Reference", custom: true));
        styles.Append(ParaStyle(VerseArabic, "Verse Arabic", custom: true, line: 360));
        styles.Append(ParaStyle(VerseTranslation, "Verse Translation", custom: true, line: 264));
        styles.Append(ParaStyle(Header, "header"));
        styles.Append(ParaStyle(Footer, "footer"));
        return styles;
    }

    private static DocDefaults Defaults() => new(
        new RunPropertiesDefault(new RunPropertiesBaseStyle(
            new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri", EastAsia = "Calibri", ComplexScript = WordRuns.ComplexScriptFont },
            new FontSize { Val = "20" },
            new FontSizeComplexScript { Val = "26" },
            new Languages { Val = "en-GB", EastAsia = "en-US", Bidi = "ar-SA" })),
        new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(
            new SpacingBetweenLines { After = "120", Line = "264", LineRule = LineSpacingRuleValues.Auto })));

    private static Style ParaStyle(WordTextFormat f, string name, bool custom = false, bool isDefault = false,
        string? basedOn = null, int before = 0, int after = 0, int line = 240, bool keepNext = false, int? outline = null)
    {
        var pPr = new StyleParagraphProperties();
        if (keepNext) pPr.Append(new KeepNext());
        pPr.Append(new SpacingBetweenLines
        {
            Before = before.ToString(Inv),
            After = after.ToString(Inv),
            Line = line.ToString(Inv),
            LineRule = LineSpacingRuleValues.Auto,
        });
        if (outline is int level) pPr.Append(new OutlineLevel { Val = level });

        var rPr = new StyleRunProperties();
        if (f.Bold)
        {
            rPr.Append(new Bold());
            rPr.Append(new BoldComplexScript());
        }
        rPr.Append(new Color { Val = f.Color });
        rPr.Append(new FontSize { Val = f.HalfPoints.ToString(Inv) });
        rPr.Append(new FontSizeComplexScript { Val = f.ArabicHalfPoints.ToString(Inv) });

        var style = new Style
        {
            Type = StyleValues.Paragraph,
            StyleId = f.StyleId,
            CustomStyle = custom,
            Default = isDefault,
        };
        style.Append(new StyleName { Val = name });
        var parent = basedOn ?? (isDefault ? null : "Normal");
        if (parent is not null) style.Append(new BasedOn { Val = parent });
        style.Append(new PrimaryStyle());
        style.Append(pPr);
        style.Append(rPr);
        return style;
    }
}
