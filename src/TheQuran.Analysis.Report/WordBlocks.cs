using System.Globalization;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TheQuran.Analysis.Report;

/// <summary>Builds the blocks of the Word report: paragraphs, spacers and tables with a repeating header row.</summary>
internal static class WordBlocks
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>A paragraph in the given style. Arabic runs are marked as described in <see cref="WordRuns"/>.</summary>
    public static Paragraph Para(string text, WordTextFormat format, ParagraphLayout? layout = null,
        bool bold = false, string? color = null)
    {
        var p = new Paragraph(Properties(format, layout ?? new ParagraphLayout()));
        foreach (var run in WordRuns.For(text, format, bold, color))
            p.Append(run);
        return p;
    }

    /// <summary>An empty paragraph that adds space after a block.</summary>
    public static Paragraph Spacer(int afterTwips = 120)
    {
        var pPr = new ParagraphProperties();
        pPr.Append(new SpacingBetweenLines { After = afterTwips.ToString(Inv) });
        return new Paragraph(pPr);
    }

    /// <summary>
    /// A table that fits the content width. Columns take their widths from <paramref name="weights"/> through
    /// <see cref="TableColumns"/>, the layout is fixed, and the first row is a header row that repeats on every page.
    /// Rows do not split across pages.
    /// </summary>
    /// <param name="headers">Header texts, one per column.</param>
    /// <param name="weights">Relative column weights.</param>
    /// <param name="rows">Body rows; each has one cell per column.</param>
    public static Table DataTable(string[] headers, float[] weights, IReadOnlyList<ReportCell[]> rows)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(weights);
        ArgumentNullException.ThrowIfNull(rows);
        if (headers.Length != weights.Length)
            throw new ArgumentException("There must be one weight per header.", nameof(weights));

        var widths = TableColumns.Widths(weights, WordFrame.ContentWidth)
            .Select(w => (int)Math.Floor(w))
            .ToArray();

        var table = new Table();
        table.Append(TableProps(WordFrame.ContentWidth));

        var grid = new TableGrid();
        foreach (var w in widths)
            grid.Append(new GridColumn { Width = w.ToString(Inv) });
        table.Append(grid);

        var header = headers
            .Select(h => new ReportCell(h, Bold: true, Color: WordPalette.White, Fill: WordPalette.Accent))
            .ToArray();
        table.Append(Row(header, widths, isHeader: true));
        foreach (var row in rows)
        {
            if (row.Length != widths.Length)
                throw new ArgumentException("Every row needs one cell per column.", nameof(rows));
            table.Append(Row(row, widths, isHeader: false));
        }
        return table;
    }

    private static TableProperties TableProps(int width)
    {
        var borders = new TableBorders();
        borders.Append(Border<TopBorder>(), Border<LeftBorder>(), Border<BottomBorder>(), Border<RightBorder>(),
            Border<InsideHorizontalBorder>(), Border<InsideVerticalBorder>());

        var margins = new TableCellMarginDefault();
        margins.Append(Margin<TopMargin>(45), Margin<LeftMargin>(85), Margin<BottomMargin>(45), Margin<RightMargin>(85));

        var props = new TableProperties();
        props.Append(new TableWidth { Width = width.ToString(Inv), Type = TableWidthUnitValues.Dxa });
        props.Append(borders);
        props.Append(new TableLayout { Type = TableLayoutValues.Fixed });
        props.Append(margins);
        return props;
    }

    private static T Border<T>() where T : BorderType, new() =>
        new() { Val = BorderValues.Single, Size = 4U, Space = 0U, Color = WordPalette.Rule };

    private static T Margin<T>(int twips) where T : TableWidthType, new() =>
        new() { Width = twips.ToString(Inv), Type = TableWidthUnitValues.Dxa };

    private static TableRow Row(IReadOnlyList<ReportCell> cells, int[] widths, bool isHeader)
    {
        var trPr = new TableRowProperties();
        trPr.Append(new CantSplit());
        if (isHeader) trPr.Append(new TableHeader());

        var row = new TableRow();
        row.Append(trPr);
        for (int i = 0; i < cells.Count; i++)
            row.Append(Cell(cells[i], widths[i], isHeader));
        return row;
    }

    private static TableCell Cell(ReportCell cell, int width, bool isHeader)
    {
        var tcPr = new TableCellProperties();
        tcPr.Append(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString(Inv) });
        if (cell.Fill is { } fill)
            tcPr.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = fill });
        tcPr.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top });

        var tc = new TableCell();
        tc.Append(tcPr);
        tc.Append(Para(cell.Text, isHeader ? WordStyles.TableHeading : WordStyles.TableText, null, cell.Bold, cell.Color));
        return tc;
    }

    private static ParagraphProperties Properties(WordTextFormat format, ParagraphLayout layout)
    {
        var pPr = new ParagraphProperties();
        pPr.Append(new ParagraphStyleId { Val = format.StyleId });
        if (layout.PageBreakBefore) pPr.Append(new PageBreakBefore());
        if (layout.Box)
        {
            // Same borders on every box paragraph: Word draws them as one box. The top and bottom borders are the
            // box fill colour, so they only add padding inside the shading.
            pPr.Append(new ParagraphBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4U, Space = 6U, Color = WordPalette.SoftBg },
                new LeftBorder { Val = BorderValues.Single, Size = 18U, Space = 8U, Color = WordPalette.Accent },
                new BottomBorder { Val = BorderValues.Single, Size = 4U, Space = 6U, Color = WordPalette.SoftBg },
                new RightBorder { Val = BorderValues.Single, Size = 4U, Space = 8U, Color = WordPalette.SoftBg }));
            pPr.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = WordPalette.SoftBg });
        }
        if (layout.RightToLeft) pPr.Append(new BiDi());
        if (layout.Align is { } align) pPr.Append(new Justification { Val = align });
        return pPr;
    }
}
