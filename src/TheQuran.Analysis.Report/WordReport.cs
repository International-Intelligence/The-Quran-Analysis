using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Writes one edition's verdict report as a Word document (.docx) with the Open XML SDK. Every word, number and
/// table row comes from <see cref="BookReportModel"/> and <see cref="ReportText"/>; this class only places them in
/// the document. Sections start on a new page where the report starts a major section. Headings use the built-in
/// Heading 1 and Heading 2 styles. Arabic runs are marked right-to-left and are written in source order.
/// </summary>
public sealed class WordReport
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private readonly BookReportModel _model;
    private Body _body = null!;

    /// <summary>Prepares the report for one edition.</summary>
    /// <param name="model">The computed report content.</param>
    public WordReport(BookReportModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
    }

    /// <summary>Writes the document to <paramref name="path"/>, replacing any file there.</summary>
    public void Generate(string path)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        using var doc = WordprocessingDocument.Create(fullPath, WordprocessingDocumentType.Document);
        var main = doc.AddMainDocumentPart();
        main.AddNewPart<StyleDefinitionsPart>().Styles = WordStyles.Build();
        var headerPart = main.AddNewPart<HeaderPart>();
        headerPart.Header = WordFrame.HeaderContent();
        var footerPart = main.AddNewPart<FooterPart>();
        footerPart.Footer = WordFrame.FooterContent(WordFrame.GeneratedOn());

        _body = new Body();
        TitleSection();
        if (_model.Edition == ClaimEdition.Khalifa) VersesSection();
        SummarySection();
        VersionsSection();
        AlternativesSection();
        ClaimTablesSection();
        ReferenceIndexSection();
        MethodSection();
        _body.Append(WordFrame.Section(main.GetIdOfPart(headerPart), main.GetIdOfPart(footerPart)));
        main.Document = new Document(_body);

        doc.PackageProperties.Title = ReportText.Title(_model.Edition);
        doc.PackageProperties.Subject = ReportText.Subtitle(_model.Edition);
        doc.PackageProperties.Creator = "The Quran - Analytics";
        doc.PackageProperties.Language = "en-GB";
    }

    // ── Block helpers ──────────────────────────────────────────────────────

    private void Para(string text, WordTextFormat format, ParagraphLayout? layout = null, bool bold = false, string? color = null) =>
        _body.Append(WordBlocks.Para(text, format, layout, bold, color));

    private void Body1(string text) => Para(text, WordStyles.Normal);

    private void Heading(string text, int level, bool newPage = false) =>
        Para(text, level == 1 ? WordStyles.Heading1 : WordStyles.Heading2, new ParagraphLayout(PageBreakBefore: newPage));

    private void AddTable(string[] headers, float[] weights, IReadOnlyList<ReportCell[]> rows)
    {
        _body.Append(WordBlocks.DataTable(headers, weights, rows));
        _body.Append(WordBlocks.Spacer());
    }

    private static ReportCell Cell(string text, bool bold = false, string? color = null, string? fill = null) =>
        new(text, bold, color, fill);

    // ── Sections ───────────────────────────────────────────────────────────

    private void TitleSection()
    {
        Para(ReportText.Title(_model.Edition), WordStyles.Title);
        Para(ReportText.Subtitle(_model.Edition), WordStyles.Subtitle);
        Para(ReportText.Plural(_model.HoldCount, "claim holds on version B", "claims hold on version B"),
            WordStyles.Headline, color: WordPalette.PassFg);
        Para(ReportText.Plural(_model.FailCount, "claim fails on version B", "claims fail on version B"),
            WordStyles.Headline, color: WordPalette.FailFg);

        Body1(ReportText.Intro(_model));
        foreach (var scope in ReportText.Scope(_model))
            Body1(scope);

        Heading("How to read the verdicts", 2);
        foreach (var paragraph in ReportText.HowToRead(_model))
            Body1(paragraph);
    }

    private void VersesSection()
    {
        Heading("The verses the claims rest on", 1, newPage: true);
        Body1("Passages the claims turn on, quoted in the Arabic of quran_simple.txt. Translations are for "
            + "orientation; every count is made on the Arabic.");

        foreach (var quote in _model.Quotes.Where(q => !q.Thesis))
            VerseBox(quote);

        Heading("The two verses claim A1 is about", 2);
        Body1("A1 claims that these two verses are interpolations in Sura 9. They are quoted in full so the "
            + "letter counts the claim depends on can be checked.");

        foreach (var quote in _model.Quotes.Where(q => q.Thesis))
            VerseBox(quote);
    }

    /// <summary>A verse box: the reference, the Arabic (right-to-left, centred) and the translation, shaded as one block.</summary>
    private void VerseBox(VerseQuote quote)
    {
        var box = new ParagraphLayout(Box: true);
        var arabic = new ParagraphLayout(Box: true, RightToLeft: true, Align: JustificationValues.Center);

        Para(quote.Reference, WordStyles.VerseReference, box);
        Para(quote.Arabic, WordStyles.VerseArabic, arabic, color: WordPalette.ArabicInk);
        Para(quote.Translation, WordStyles.VerseTranslation, box);
        _body.Append(WordBlocks.Spacer(160));
    }

    private void SummarySection()
    {
        Heading("Summary", 1, newPage: true);

        var asserted = _model.AssertedCount;
        AddTable(["Asserted claims", "Hold", "Fail", "Pass rate"],
            [3f, 1f, 1f, 1.2f],
            [[Cell(asserted.ToString(Inv)), Cell(_model.HoldCount.ToString(Inv)), Cell(_model.FailCount.ToString(Inv)),
              Cell(ReportText.Percent(_model.HoldCount, asserted))]]);

        foreach (var line in ReportText.HeadlineLines(_model))
            Body1(line);

        Heading("By claim family", 2);
        var familyRows = _model.Families
            .Where(f => f.Claims.Any(c => c.IsAssertion))
            .Select(f =>
            {
                var holds = f.Claims.Count(c => c.Holds);
                var n = f.Claims.Count(c => c.IsAssertion);
                return new[]
                {
                    Cell(f.Title), Cell(n.ToString(Inv)), Cell(holds.ToString(Inv)),
                    Cell(f.Claims.Count(c => c.Fails).ToString(Inv)), Cell(ReportText.Percent(holds, n)),
                };
            })
            .ToList();
        AddTable(["Family", "Claims", "Hold", "Fail", "Pass rate"], [3.4f, 1f, 1f, 1f, 1.2f], familyRows);

        Heading("By tier and layer", 2);
        Body1("Tier AxiomDerived is the engine's class for claims that follow from the root axioms (114 suras and a "
            + "19-letter Bismillah). Independent claims require counting the text. Layer is the dimension measured.");
        var dimensionRows = _model.Dimensions
            .Select(d =>
            {
                var holds = d.Claims.Count(c => c.Holds);
                return new[]
                {
                    Cell(d.Label), Cell(d.Claims.Count.ToString(Inv)), Cell(holds.ToString(Inv)),
                    Cell(d.Claims.Count(c => c.Fails).ToString(Inv)), Cell(ReportText.Percent(holds, d.Claims.Count)),
                };
            })
            .ToList();
        AddTable(["Dimension", "Claims", "Hold", "Fail", "Pass rate"], [3.4f, 1f, 1f, 1f, 1.2f], dimensionRows);

        Heading("Findings", 1);
        foreach (var (heading, text) in ReportText.Findings(_model))
        {
            Heading(heading, 2);
            Body1(text);
        }

        EvidenceSection();
    }

    /// <summary>The second verdict axis: what a pass establishes, and the chance evidence behind it.</summary>
    private void EvidenceSection()
    {
        Heading("What the verdicts establish", 1);
        foreach (var paragraph in ReportText.EvidenceIntro(_model))
            Body1(paragraph);

        var rows = new List<ReportCell[]>();
        foreach (var cls in Enum.GetValues<EvidenceClass>())
        {
            var inClass = _model.Claims.Where(c => c.Evidence == cls).ToList();
            if (inClass.Count == 0) continue;
            var holds = cls == EvidenceClass.Probe ? "n/a" : inClass.Count(c => c.Holds).ToString(Inv);
            rows.Add([
                Cell(EvidenceClassifier.Label(cls), bold: true),
                Cell(inClass.Count.ToString(Inv)),
                Cell(holds),
                Cell(ReportText.EvidenceMeaning(_model, cls)),
            ]);
        }
        AddTable(["Evidence class", "Claims", "Hold", "What it means"], [2.2f, 1f, 1f, 6f], rows);

        var families = _model.EvidenceFamilies;
        if (families.Count > 0)
        {
            Heading("Chance evidence by family", 2);
            Body1("Each family is the set of checks a selected claim was drawn from. Expected by chance is the number "
                + "of checks divided by 19; the ratio compares the hits found with that figure. Where a family is not "
                + "made of 1-in-19 checks, no expected figure or ratio applies and the cells say so.");
            AddTable(["Family", "Checks", "Expected by chance", "Hits found", "Ratio"],
                [3.4f, 1f, 1.6f, 1.4f, 1f],
                families.Select(f => f.Applies
                    ? new[]
                    {
                        Cell(f.Family), Cell(f.Opportunities!.Value.ToString(Inv)),
                        Cell(f.ExpectedByChance!.Value.ToString("F1", Inv)),
                        Cell(f.ObservedHits!.Value.ToString(Inv)),
                        Cell(f.Ratio!.Value.ToString("F2", Inv)),
                    }
                    : new[]
                    {
                        Cell(f.Family), Cell("n/a"), Cell("n/a"), Cell("n/a"), Cell("n/a"),
                    }).ToList());
        }

        if (_model.NullModels is { } nulls)
            NullModelSection(nulls);
    }

    private void NullModelSection(NullModelSet set)
    {
        var b = set.BookVersionB;
        Heading("The null-model test", 2);
        Body1(ReportText.NullModelIntro(b));

        // One per-sura total for every sura listed in a set; the same suras can appear in several sets.
        int total = PermutationTest.Sets.Sum(s => s.Suras.Length);
        string Pct(double v) => v.ToString("F4", Inv);
        string Mean(double v) => v.ToString("F2", Inv);
        string Row(PermutationTest.Report r) => $"{r.ObservedTotal} of {total}";
        string Below(PermutationTest.Report r) => r.PValue < 0.05 ? "yes" : "no";

        AddTable(["Measure", "B, book letters (primary)", "B, default letters", "A, default letters", "A, book letters"],
            [3f, 2f, 2f, 2f, 2f],
        [
            [Cell("Per-sura totals divisible by 19, real text"), Cell(Row(b)), Cell(Row(set.DefaultVersionB)),
             Cell(Row(set.DefaultVersionA)), Cell(Row(set.BookVersionA))],
            [Cell("Mean under the null model"), Cell($"{Mean(b.NullMean)} of {total}"),
             Cell($"{Mean(set.DefaultVersionB.NullMean)} of {total}"), Cell($"{Mean(set.DefaultVersionA.NullMean)} of {total}"),
             Cell($"{Mean(set.BookVersionA.NullMean)} of {total}")],
            [Cell("p-value"), Cell(Pct(b.PValue)), Cell(Pct(set.DefaultVersionB.PValue)),
             Cell(Pct(set.DefaultVersionA.PValue)), Cell(Pct(set.BookVersionA.PValue))],
            [Cell("Below 0.05?"), Cell(Below(b)), Cell(Below(set.DefaultVersionB)),
             Cell(Below(set.DefaultVersionA)), Cell(Below(set.BookVersionA))],
        ]);

        foreach (var line in ReportText.NullModelResult(set))
            Body1(line);
    }

    private void VersionsSection()
    {
        Heading("The four text versions", 1, newPage: true);
        Body1(ReportText.VersionsIntro(_model));

        AddTable(["Version", "Verse-0 Bismillahs", "9:128–129", "Verses"], [2f, 3f, 3f, 2f],
            Enum.GetValues<TextVersions>().Select(v => new[]
            {
                Cell(v.ToString(), bold: true),
                Cell(TextVersionFactory.WithoutBismillahs(v) ? "removed" : "counted"),
                Cell(TextVersionFactory.WithoutNine128To129(v) ? "removed" : "included"),
                Cell(_model.VerseCounts[v].ToString(Inv)),
            }).ToList());

        Heading("Claims on each version", 2);
        AddTable(["ID", "Claim", "A", "B (book)", "C", "D"], [1.2f, 4.4f, 1.9f, 1.9f, 1.9f, 1.9f],
            _model.Claims.Select(c => new[]
            {
                Cell(c.Id, bold: true),
                Cell(c.Description),
                Cell(ReportText.VersionCell(c.On(TextVersions.A))),
                Cell(ReportText.VersionCell(c.On(TextVersions.B)), bold: true),
                Cell(ReportText.VersionCell(c.On(TextVersions.C))),
                Cell(ReportText.VersionCell(c.On(TextVersions.D))),
            }).ToList());
    }

    private void AlternativesSection()
    {
        if (_model.Alternatives.Count == 0) return;

        Heading("Alternative counting rules", 1, newPage: true);
        Body1(ReportText.AlternativesIntro(_model));

        AddTable(["ID", "Alternative rule", "Expected", "Book (B)", "Alt A", "Alt B", "Alt C", "Alt D"],
            [1.1f, 4.2f, 1.3f, 1.7f, 1.5f, 1.5f, 1.5f, 1.5f],
            _model.Alternatives.Select(a => new[]
            {
                Cell(a.Id, bold: true),
                Cell(a.Rule),
                Cell(a.Expected),
                Cell(ReportText.VersionCell(a.PrimaryBook), bold: true),
                Cell(ReportText.VersionCell(a.On(TextVersions.A))),
                Cell(ReportText.VersionCell(a.On(TextVersions.B))),
                Cell(ReportText.VersionCell(a.On(TextVersions.C))),
                Cell(ReportText.VersionCell(a.On(TextVersions.D))),
            }).ToList());
    }

    private void ClaimTablesSection()
    {
        Heading("Every claim, with its verdict", 1, newPage: true);
        Body1(ReportText.ClaimTablesIntro());

        foreach (var family in _model.Families)
        {
            Heading(ReportText.FamilyHeading(family.Title, family.Claims), 2);
            Body1(family.Blurb);
            AddTable(["ID", "Claim", "Reference", "Expected", "Measured (B)", "Verdict (B)", "Evidence"],
                [1.3f, 4.2f, 2.2f, 1.4f, 1.5f, 1.5f, 1.9f],
                family.Claims.Select(ClaimRow).ToList());
        }
    }

    private static ReportCell[] ClaimRow(ReportClaim c)
    {
        var (bg, fg) = Verdict(c);
        return
        [
            Cell(c.Id, bold: true),
            Cell(c.Description),
            Cell(c.Reference, color: WordPalette.Muted),
            Cell(c.Expected),
            Cell(c.Measured),
            Cell(ReportText.VerdictLabel(c), bold: true, color: fg, fill: bg),
            Cell(EvidenceClassifier.Label(c.Evidence), bold: true, color: EvidenceColor(c.Evidence)),
        ];
    }

    private void ReferenceIndexSection()
    {
        Heading("Reference index", 1, newPage: true);
        Body1("Every claim in one list, with the passage or source it is taken from, so a claim can be looked up by "
            + "its code without reading the tables.");

        AddTable(["ID", "Reference", "Claim", "Verdict (B)", "Evidence"], [1.3f, 2.4f, 4.8f, 1.6f, 2f],
            _model.Claims.Select(c =>
            {
                var (bg, fg) = Verdict(c);
                return new[]
                {
                    Cell(c.Id, bold: true),
                    Cell(c.Reference),
                    Cell(c.Description),
                    Cell(ReportText.VerdictLabel(c), bold: true, color: fg, fill: bg),
                    Cell(EvidenceClassifier.Label(c.Evidence), bold: true, color: EvidenceColor(c.Evidence)),
                };
            }).ToList());
    }

    private void MethodSection()
    {
        Heading("Method", 1, newPage: true);
        foreach (var paragraph in ReportText.Method(_model))
            Body1(paragraph);

        Heading("Caveats", 1);
        foreach (var (heading, text) in ReportText.Caveats(_model))
        {
            Heading(heading, 2);
            Body1(text);
        }
    }

    /// <summary>The cell shading and text colour of a verdict: green holds, red fails, grey for a probe.</summary>
    private static (string Fill, string Color) Verdict(ReportClaim c) =>
        !c.IsAssertion ? (WordPalette.ProbeBg, WordPalette.Muted)
        : c.Holds ? (WordPalette.PassBg, WordPalette.PassFg)
        : (WordPalette.FailBg, WordPalette.FailFg);

    private static string EvidenceColor(EvidenceClass cls) => cls switch
    {
        EvidenceClass.PreRegistered => WordPalette.PassFg,
        EvidenceClass.Selected => WordPalette.Muted,
        EvidenceClass.BelowChance => WordPalette.FailFg,
        EvidenceClass.Unreproducible => WordPalette.FailFg,
        _ => WordPalette.Muted,
    };
}
