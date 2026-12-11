using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Report;

// The Open XML SDK exposes optional children as nullable; each test asserts presence before it reads a value,
// so the dereferences that follow an assertion are safe.
#pragma warning disable CS8602

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Reads the Word reports the tool writes, with the Open XML SDK. The documents are written to a folder under the
/// test output, never to documents/analysis. Checks cover the structure (headings, tables, header rows), the
/// Arabic runs, the page geometry and the figures in the text.
/// </summary>
[TestClass]
public class WordReportTests
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static readonly string OutputDir = Path.Combine(AppContext.BaseDirectory, "word-report-tests");

    private static readonly Lazy<ClaimVerdictMatrix> Matrix =
        new(() => ClaimVerdictMatrix.Evaluate(TestHelper.LoadQuran()));

    private static readonly Lazy<IReadOnlyList<FactResult>> BookFacts = new(() =>
        ClaimChecks.CheckAll(TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B)));

    /// <summary>Four null-model runs with fixed figures, so the Khalifa document carries the null-model section.</summary>
    private static readonly Lazy<NullModelSet> Nulls = new(() =>
    {
        var r = new PermutationTest.Report(10_000, [], 5, 1.6940, 0.0264);
        return new NullModelSet(r, r, r, r);
    });

    private static readonly Lazy<BookReportModel> Khalifa = new(() =>
        new BookReportModel(ClaimEdition.Khalifa, TestHelper.LoadQuran(), Matrix.Value, BookFacts.Value, Nulls.Value));

    private static readonly Lazy<BookReportModel> Project = new(() =>
        new BookReportModel(ClaimEdition.Project, TestHelper.LoadQuran(), Matrix.Value, BookFacts.Value));

    private static readonly Lazy<(string Khalifa, string Project)> Files = new(() =>
    {
        Directory.CreateDirectory(OutputDir);
        var khalifa = Path.Combine(OutputDir, "Code19-Khalifa-Claims.docx");
        var project = Path.Combine(OutputDir, "Code19-Project-Findings.docx");
        new WordReport(Khalifa.Value).Generate(khalifa);
        new WordReport(Project.Value).Generate(project);
        return (khalifa, project);
    });

    [ClassCleanup]
    public static void RemoveOutput()
    {
        if (Directory.Exists(OutputDir))
            Directory.Delete(OutputDir, recursive: true);
    }

    private static IEnumerable<(string Path, BookReportModel Model)> Both() =>
        [(Files.Value.Khalifa, Khalifa.Value), (Files.Value.Project, Project.Value)];

    private static WordprocessingDocument Open(string path) => WordprocessingDocument.Open(path, false);

    private static string ParagraphText(Paragraph p) => string.Concat(p.Descendants<Text>().Select(t => t.Text));

    private static string StyleOf(Paragraph p) => p.ParagraphProperties?.ParagraphStyleId?.Val?.Value ?? "Normal";

    /// <summary>Every paragraph of the body, one line each, in document order.</summary>
    private static string BodyText(string path)
    {
        using var doc = Open(path);
        return string.Join("\n", doc.MainDocumentPart!.Document.Body!.Descendants<Paragraph>().Select(ParagraphText));
    }

    /// <summary>Every text node of the body, header and footer.</summary>
    private static List<Text> AllTextNodes(WordprocessingDocument doc)
    {
        var main = doc.MainDocumentPart!;
        var nodes = main.Document.Body!.Descendants<Text>().ToList();
        foreach (var header in main.HeaderParts)
            nodes.AddRange(header.Header.Descendants<Text>());
        foreach (var footer in main.FooterParts)
            nodes.AddRange(footer.Footer.Descendants<Text>());
        return nodes;
    }

    private static int ExpectedTables(BookReportModel m, bool withNulls) =>
        7 // summary (3), evidence (1), versions (2), reference index (1)
        + (m.EvidenceFamilies.Count > 0 ? 1 : 0)
        + (withNulls ? 1 : 0)
        + (m.Alternatives.Count > 0 ? 1 : 0)
        + m.Families.Count;

    private static List<string> ExpectedHeadings(BookReportModel m)
    {
        var list = new List<string>();
        if (m.Edition == ClaimEdition.Khalifa) list.Add("The verses the claims rest on");
        list.AddRange(["Summary", "Findings", "What the verdicts establish", "The four text versions"]);
        if (m.Alternatives.Count > 0) list.Add("Alternative counting rules");
        list.AddRange(["Every claim, with its verdict", "Reference index", "Method", "Caveats"]);
        return list;
    }

    // ── Package and structure ──────────────────────────────────────────────

    [TestMethod]
    public void Documents_OpenWithTheOpenXmlSdk()
    {
        foreach (var (path, _) in Both())
        {
            using var doc = Open(path);
            doc.MainDocumentPart.Should().NotBeNull();
            doc.MainDocumentPart!.Document.Body.Should().NotBeNull();
            doc.MainDocumentPart.StyleDefinitionsPart.Should().NotBeNull();
        }
    }

    [TestMethod]
    public void Properties_TitleAuthorAndLanguage()
    {
        using var doc = Open(Files.Value.Khalifa);

        doc.PackageProperties.Title.Should().Be(ReportText.Title(ClaimEdition.Khalifa));
        doc.PackageProperties.Creator.Should().Be("The Quran - Analytics");
        doc.PackageProperties.Language.Should().Be("en-GB");
        doc.MainDocumentPart!.StyleDefinitionsPart!.Styles!.DocDefaults!.RunPropertiesDefault!
            .RunPropertiesBaseStyle!.Languages!.Val!.Value.Should().Be("en-GB");
    }

    [TestMethod]
    public void PageSetup_IsA4_WithTwoCentimetreMargins()
    {
        foreach (var (path, _) in Both())
        {
            using var doc = Open(path);
            var section = doc.MainDocumentPart!.Document.Body!.Descendants<SectionProperties>().Single();
            var size = section.GetFirstChild<PageSize>()!;
            var margin = section.GetFirstChild<PageMargin>()!;

            size.Width!.Value.Should().Be(11906U);
            size.Height!.Value.Should().Be(16838U);
            margin.Left!.Value.Should().Be(1134U);
            margin.Right!.Value.Should().Be(1134U);
        }
    }

    [TestMethod]
    public void HeadingStyles_AreBuiltIn_AndCarryOutlineLevels()
    {
        using var doc = Open(Files.Value.Khalifa);
        var styles = doc.MainDocumentPart!.StyleDefinitionsPart!.Styles!;

        var h1 = styles.Elements<Style>().Single(s => s.StyleId?.Value == "Heading1");
        h1.StyleName!.Val!.Value.Should().Be("heading 1");
        h1.StyleParagraphProperties!.OutlineLevel!.Val!.Value.Should().Be(0);

        var h2 = styles.Elements<Style>().Single(s => s.StyleId?.Value == "Heading2");
        h2.StyleName!.Val!.Value.Should().Be("heading 2");
        h2.StyleParagraphProperties!.OutlineLevel!.Val!.Value.Should().Be(1);
    }

    [TestMethod]
    public void Headings_FollowTheSectionOrder()
    {
        foreach (var (path, model) in Both())
        {
            using var doc = Open(path);
            var h1 = doc.MainDocumentPart!.Document.Body!.Descendants<Paragraph>()
                .Where(p => StyleOf(p) == "Heading1")
                .Select(ParagraphText)
                .ToList();

            h1.Should().Equal(ExpectedHeadings(model), because: $"{model.Edition} section headings");
        }
    }

    [TestMethod]
    public void Headings_IncludeLevelTwoSubsections()
    {
        using var doc = Open(Files.Value.Project);
        doc.MainDocumentPart!.Document.Body!.Descendants<Paragraph>()
            .Count(p => StyleOf(p) == "Heading2").Should().BeGreaterThan(10);
    }

    [TestMethod]
    public void Tables_CountMatchesTheModel()
    {
        using var khalifa = Open(Files.Value.Khalifa);
        khalifa.MainDocumentPart!.Document.Body!.Descendants<Table>().Count()
            .Should().Be(ExpectedTables(Khalifa.Value, withNulls: true));

        using var project = Open(Files.Value.Project);
        project.MainDocumentPart!.Document.Body!.Descendants<Table>().Count()
            .Should().Be(ExpectedTables(Project.Value, withNulls: false));
    }

    [TestMethod]
    public void Tables_RepeatTheirHeaderRow()
    {
        foreach (var (path, model) in Both())
        {
            using var doc = Open(path);
            var tables = doc.MainDocumentPart!.Document.Body!.Descendants<Table>().ToList();
            tables.Should().NotBeEmpty();

            foreach (var table in tables)
            {
                var first = table.Elements<TableRow>().First();
                first.TableRowProperties?.GetFirstChild<TableHeader>().Should().NotBeNull(
                    because: $"{model.Edition}: every table repeats its first row as a header");
            }
        }
    }

    [TestMethod]
    public void Tables_FitTheA4ContentWidth()
    {
        foreach (var (path, _) in Both())
        {
            using var doc = Open(path);
            var section = doc.MainDocumentPart!.Document.Body!.Descendants<SectionProperties>().Single();
            int content = (int)section.GetFirstChild<PageSize>()!.Width!.Value
                        - (int)section.GetFirstChild<PageMargin>()!.Left!.Value
                        - (int)section.GetFirstChild<PageMargin>()!.Right!.Value;

            foreach (var table in doc.MainDocumentPart.Document.Body!.Descendants<Table>())
            {
                int grid = table.Elements<TableGrid>().Single().Elements<GridColumn>()
                    .Sum(g => int.Parse(g.Width!.Value!, Inv));
                grid.Should().BeGreaterThan(0);
                grid.Should().BeLessThanOrEqualTo(content, because: "the grid must not be wider than the page's text area");

                int declared = int.Parse(table.GetFirstChild<TableProperties>()!.TableWidth!.Width!.Value!, Inv);
                declared.Should().BeLessThanOrEqualTo(content);
            }
        }
    }

    [TestMethod]
    public void Footer_HasPageNumberFields()
    {
        using var doc = Open(Files.Value.Khalifa);
        var codes = doc.MainDocumentPart!.FooterParts
            .SelectMany(f => f.Footer.Descendants<FieldCode>())
            .Select(f => f.Text.Trim())
            .ToList();

        codes.Should().Contain("PAGE");
        codes.Should().Contain("NUMPAGES");
    }

    // ── Arabic ─────────────────────────────────────────────────────────────

    [TestMethod]
    public void EveryArabicRun_IsMarkedRightToLeft_WithComplexScriptProperties()
    {
        foreach (var (path, model) in Both())
        {
            using var doc = Open(path);
            int arabic = 0;
            foreach (var text in AllTextNodes(doc))
            {
                var props = text.Ancestors<Run>().First().RunProperties;
                if (!text.Text.Any(InlineText.IsArabic))
                {
                    props?.RightToLeftText.Should().BeNull(because: $"Latin run \"{text.Text}\" is not right-to-left");
                    continue;
                }

                arabic++;
                props?.RightToLeftText.Should().NotBeNull(because: $"Arabic run \"{text.Text}\" must be w:rtl");
                props?.GetFirstChild<RunFonts>()?.ComplexScript?.Value.Should().Be("Traditional Arabic");
                props?.GetFirstChild<FontSizeComplexScript>().Should().NotBeNull();
            }

            arabic.Should().BeGreaterThan(0, because: $"{model.Edition} quotes Arabic");
        }
    }

    [TestMethod]
    public void VerseArabic_IsADirectionalParagraph()
    {
        using var doc = Open(Files.Value.Khalifa);
        var verses = doc.MainDocumentPart!.Document.Body!.Descendants<Paragraph>()
            .Where(p => StyleOf(p) == "VerseArabic")
            .ToList();

        verses.Should().HaveCount(Khalifa.Value.Quotes.Count);
        verses.Should().AllSatisfy(p => p.ParagraphProperties!.BiDi.Should().NotBeNull());
    }

    // ── Figures and prose ──────────────────────────────────────────────────

    [TestMethod]
    public void HeadlineTotals_InTheText_AreVersionB()
    {
        var khalifa = BodyText(Files.Value.Khalifa);
        khalifa.Should().Contain("18 hold and 21 fail.");
        khalifa.Should().Contain("2 probes record");
        khalifa.Should().Contain("18 claims hold on version B");
        khalifa.Should().Contain("21 claims fail on version B");

        var project = BodyText(Files.Value.Project);
        project.Should().Contain("34 hold and 47 fail.");
        project.Should().Contain("34 claims hold on version B");
        project.Should().Contain("47 claims fail on version B");
    }

    /// <summary>
    /// Every text node of the report's prose, header and footer, on the same scope as the prose guard. Table cells
    /// are left out (claim statements quoted from sources and computed values), and so are the translations of
    /// quoted verses: they are the translator's words, not the report's.
    /// </summary>
    [TestMethod]
    public void NoTextNode_ContainsAStalePhrase()
    {
        foreach (var (path, model) in Both())
        {
            using var doc = Open(path);
            var hits = AllTextNodes(doc)
                .Where(t => !t.Ancestors<TableCell>().Any())
                .Where(t => StyleOf(t.Ancestors<Paragraph>().First()) != "VerseTranslation")
                .Where(t => ReportContentTests.StalePhrases.Any(p => t.Text.Contains(p, StringComparison.Ordinal)))
                .Select(t => t.Text)
                .ToList();

            hits.Should().BeEmpty(because: $"{model.Edition} document text must not contain stale phrases");
        }
    }

    [TestMethod]
    public void NullModelSection_IsWritten_OnlyForTheKhalifaDocument()
    {
        BodyText(Files.Value.Khalifa).Should().Contain("The null-model test");
        BodyText(Files.Value.Project).Should().NotContain("The null-model test");
    }
}
