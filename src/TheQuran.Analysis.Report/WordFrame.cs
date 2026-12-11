using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TheQuran.Analysis.Report;

/// <summary>Page geometry, the running header and footer, and the section properties of the Word report.</summary>
internal static class WordFrame
{
    /// <summary>A4 width in twips (1/20 pt).</summary>
    public const int PageWidth = 11906;

    /// <summary>A4 height in twips.</summary>
    public const int PageHeight = 16838;

    /// <summary>Margin on every side: 2 cm.</summary>
    public const int Margin = 1134;

    /// <summary>Distance from the page edge to the header and footer: 1 cm.</summary>
    public const int HeaderFooterDistance = 567;

    /// <summary>Width between the margins. Every table must fit this width.</summary>
    public const int ContentWidth = PageWidth - 2 * Margin;

    /// <summary>The running header: a short line on every page.</summary>
    public static Header HeaderContent() =>
        new(WordBlocks.Para("Code-19 claims · verdict report", WordStyles.Header));

    /// <summary>The running footer: the generation date on the left, "Page n of m" on the right.</summary>
    public static Footer FooterContent(string generatedText)
    {
        var pPr = new ParagraphProperties();
        pPr.Append(new ParagraphStyleId { Val = WordStyles.Footer.StyleId });
        pPr.Append(new Tabs(new TabStop { Val = TabStopValues.Right, Position = ContentWidth }));

        var p = new Paragraph(pPr);
        p.Append(TextRun(generatedText));
        p.Append(new Run(new TabChar()));
        p.Append(TextRun("Page "));
        foreach (var run in Field("PAGE", "1"))
            p.Append(run);
        p.Append(TextRun(" of "));
        foreach (var run in Field("NUMPAGES", "1"))
            p.Append(run);
        return new Footer(p);
    }

    /// <summary>The section properties: A4, 2 cm margins, and the header and footer parts.</summary>
    public static SectionProperties Section(string headerId, string footerId) => new(
        new HeaderReference { Type = HeaderFooterValues.Default, Id = headerId },
        new FooterReference { Type = HeaderFooterValues.Default, Id = footerId },
        new PageSize { Width = (uint)PageWidth, Height = (uint)PageHeight, Code = (ushort)9 },
        new PageMargin
        {
            Top = Margin,
            Right = (uint)Margin,
            Bottom = Margin,
            Left = (uint)Margin,
            Header = (uint)HeaderFooterDistance,
            Footer = (uint)HeaderFooterDistance,
            Gutter = 0U,
        });

    /// <summary>The generation date as the footer shows it.</summary>
    public static string GeneratedOn() =>
        $"Generated {DateTime.Today.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture)} · version B, book method";

    private static Run TextRun(string text) => new(new Text(text) { Space = SpaceProcessingModeValues.Preserve });

    /// <summary>A complex field such as PAGE, with <paramref name="placeholder"/> as the cached result.</summary>
    private static IEnumerable<Run> Field(string code, string placeholder)
    {
        yield return new Run(new FieldChar { FieldCharType = FieldCharValues.Begin });
        yield return new Run(new FieldCode($" {code} ") { Space = SpaceProcessingModeValues.Preserve });
        yield return new Run(new FieldChar { FieldCharType = FieldCharValues.Separate });
        yield return TextRun(placeholder);
        yield return new Run(new FieldChar { FieldCharType = FieldCharValues.End });
    }
}
