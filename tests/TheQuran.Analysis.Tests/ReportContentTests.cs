using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Report;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the content of the Word reports without writing them, so no licence or document is needed.
/// Totals, claim lists and figures in the prose are checked against the verdict matrix; the prose is
/// checked for stale statements.
/// </summary>
[TestClass]
public class ReportContentTests
{
    /// <summary>Phrases no report text may contain: statements from earlier drafts and wording the rules rule out.
    /// Shared with the document tests, which check every text node of the written Word files.</summary>
    internal static readonly string[] StalePhrases =
    [
        "6348-verse", "three of its five", "1001", "is open", "alef maksura to alef", "2195", "3205", "4927",
        "1273 proof", "simple-clean", "rasm-faithful", "evidence of design", "suggestive", "conservative",
        "of 29", "divisible sets", "clearest result", "strongest evidence", "not always a refutation", "choice between rules",
        "edition-independent", "Khalifa measured a different text", "every one fails", "probability estimate",
        "(1/19)", "apologet", "I ", "we ", "We ",
    ];

    private static readonly Lazy<ClaimVerdictMatrix> Matrix =
        new(() => ClaimVerdictMatrix.Evaluate(TestHelper.LoadQuran()));

    private static readonly Lazy<IReadOnlyList<FactResult>> BookFacts = new(() =>
        ClaimChecks.CheckAll(TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B)));

    private static readonly Lazy<BookReportModel> Khalifa = new(() =>
        new BookReportModel(ClaimEdition.Khalifa, TestHelper.LoadQuran(), Matrix.Value, BookFacts.Value));

    private static readonly Lazy<BookReportModel> Project = new(() =>
        new BookReportModel(ClaimEdition.Project, TestHelper.LoadQuran(), Matrix.Value, BookFacts.Value));

    private static BookReportModel Model(ClaimEdition edition) =>
        edition == ClaimEdition.Khalifa ? Khalifa.Value : Project.Value;

    private static IEnumerable<string> IdsIn(string line)
    {
        var list = line[(line.IndexOf(": ", StringComparison.Ordinal) + 2)..].TrimEnd('.');
        return list == "none" ? [] : list.Split(", ", StringSplitOptions.RemoveEmptyEntries);
    }

    private static IEnumerable<string> MatrixIds(ClaimEdition edition, TextVersions version, VerdictStatus status) =>
        Matrix.Value.Rows
            .Where(r => ClaimSets.Belongs(edition, r.FactId) && r.Versions[version].Status == status)
            .Select(r => r.FactId);

    // ── Totals ─────────────────────────────────────────────────────────────

    [TestMethod]
    public void Totals_AreVersionB_PerEdition()
    {
        Khalifa.Value.AssertedCount.Should().Be(39);
        Khalifa.Value.HoldCount.Should().Be(18);
        Khalifa.Value.FailCount.Should().Be(21);
        Khalifa.Value.ProbeCount.Should().Be(2);

        Project.Value.AssertedCount.Should().Be(81);
        Project.Value.HoldCount.Should().Be(34);
        Project.Value.FailCount.Should().Be(47);
        Project.Value.ProbeCount.Should().Be(2);

        (Khalifa.Value.HoldCount + Project.Value.HoldCount).Should().Be(Matrix.Value.Holds(TextVersions.B));
        (Khalifa.Value.FailCount + Project.Value.FailCount).Should().Be(Matrix.Value.Fails(TextVersions.B));
    }

    [TestMethod]
    public void EveryClaim_BelongsToExactlyOneEdition()
    {
        var all = Khalifa.Value.Claims.Concat(Project.Value.Claims).Select(c => c.Id).ToList();
        all.Should().HaveCount(Matrix.Value.Rows.Count);
        all.Should().OnlyHaveUniqueItems();
    }

    [TestMethod]
    public void ReportVerdicts_AgreeWith_PhysicalFactsOnVersionB()
    {
        var facts = BookFacts.Value.ToDictionary(f => f.FactId);
        foreach (var claim in Khalifa.Value.Claims.Concat(Project.Value.Claims).Where(c => c.IsAssertion))
            claim.Holds.Should().Be(facts[claim.Id].Passes, $"{claim.Id} on version B");
    }

    // ── Headline lists ─────────────────────────────────────────────────────

    [TestMethod]
    public void HeadlineLists_NameExactlyTheHoldingAndFailingClaims()
    {
        foreach (var edition in Enum.GetValues<ClaimEdition>())
        {
            var lines = ReportText.HeadlineLines(Model(edition));
            IdsIn(lines[0]).Should().BeEquivalentTo(MatrixIds(edition, TextVersions.B, VerdictStatus.Holds),
                $"{edition} hold list");
            IdsIn(lines[1]).Should().BeEquivalentTo(MatrixIds(edition, TextVersions.B, VerdictStatus.Fails),
                $"{edition} fail list");
        }
    }

    [TestMethod]
    public void Findings_Figures_MatchTheMatrix()
    {
        var nc = Matrix.Value.Rows.Where(r => r.FactId.StartsWith("NC", StringComparison.Ordinal)).ToList();
        var ncFailB = nc.Count(r => r.Versions[TextVersions.B].Status == VerdictStatus.Fails);
        var ncHoldC = nc.Count(r => r.Versions[TextVersions.C].Status == VerdictStatus.Holds);
        var ncHoldD = nc.Count(r => r.Versions[TextVersions.D].Status == VerdictStatus.Holds);

        var text = AllText(Project.Value);
        text.Should().Contain($"On version B, {ncFailB} of {nc.Count} fail");
        text.Should().Contain($"On version C, which removes 9:128–129, {ncHoldC} of {nc.Count} hold");
        text.Should().Contain($"On version D, which removes 9:128–129 and the verse-0 Bismillahs, {ncHoldD} of {nc.Count} hold");

        var a1 = Matrix.Value.Rows.Single(r => r.FactId == "A1");
        AllText(Khalifa.Value).Should().Contain(
            $"A1 {(a1.Versions[TextVersions.B].Status == VerdictStatus.Holds ? "holds" : "fails")} on version B");
    }

    [TestMethod]
    public void ClaimFamilies_KeepConcatenationsOutOfNovelFindings()
    {
        ClaimSets.Of(ClaimEdition.Project, "NC01").Should().Be("NC");
        ClaimSets.Of(ClaimEdition.Project, "N01").Should().Be("N");
        ClaimSets.Of(ClaimEdition.Project, "SC02").Should().Be("SC");

        var families = Project.Value.Families.ToDictionary(f => f.Key, f => f.Claims.Count);
        families["NC"].Should().Be(15);
        families["N"].Should().Be(25);
    }

    // ── Prose ──────────────────────────────────────────────────────────────

    /// <summary>Every sentence the report draws, except the claim-table cells and the null-model table.</summary>
    private static string AllText(BookReportModel m)
    {
        var parts = new List<string>
        {
            ReportText.Intro(m),
            string.Join(' ', ReportText.Scope(m)),
            string.Join(' ', ReportText.HowToRead(m)),
            string.Join(' ', ReportText.HeadlineLines(m)),
            string.Join(' ', ReportText.Method(m)),
            ReportText.VersionsIntro(m),
            ReportText.EvidenceIntro(m)[0],
            ReportText.ClaimTablesIntro(),
        };
        parts.AddRange(ReportText.Findings(m).Select(f => f.Heading + " " + f.Text));
        parts.AddRange(ReportText.Caveats(m).Select(c => c.Heading + " " + c.Text));
        if (m.Alternatives.Count > 0) parts.Add(ReportText.AlternativesIntro(m));
        if (m.Edition == ClaimEdition.Khalifa)
        {
            var n = new PermutationTest.Report(10_000, [], 5, 1.6940, 0.0264);
            parts.Add(ReportText.NullModelIntro(n));
            parts.AddRange(ReportText.NullModelResult(new NullModelSet(n, n, n, n)));
        }
        return string.Join("\n", parts);
    }

    [TestMethod]
    public void Prose_ContainsNoStaleStatements()
    {
        foreach (var edition in Enum.GetValues<ClaimEdition>())
        {
            var text = AllText(Model(edition));
            foreach (var fragment in StalePhrases)
                text.Should().NotContain(fragment, $"{edition} prose");
        }
    }

    [TestMethod]
    public void Prose_And_Claims_ContainNoSymbolsThatNeedTypesetting()
    {
        foreach (var edition in Enum.GetValues<ClaimEdition>())
        {
            var m = Model(edition);
            foreach (var claim in m.Claims)
            {
                foreach (var s in new[] { claim.Description, claim.Expected, claim.Measured, claim.Reference })
                    s.Should().NotContain("≡").And.NotContain("→");
            }
            foreach (var alt in m.Alternatives)
                alt.Rule.Should().NotContain("≡").And.NotContain("→");
        }
    }

    [TestMethod]
    public void Typeset_WritesCongruencesAndArrowsAsWords()
    {
        Typeset.Clean("≡ 0 (mod 19)").Should().Be("divisible by 19");
        Typeset.Clean("Q 9 → 27").Should().Be("Q 9 to 27");
        Typeset.Clean("Diacritics and dashes 9:128–129 stay").Should().Be("Diacritics and dashes 9:128–129 stay");
    }

    [TestMethod]
    public void Verses_AreReadFromTheLoadedText()
    {
        var q = TestHelper.LoadQuran();
        var quotes = Khalifa.Value.Quotes;

        quotes.Single(v => v.Reference == "Q 9:128").Arabic
            .Should().Be(q[9].Single(v => v.Number == 128).Text);
        quotes.Where(v => v.Thesis).Should().HaveCount(2);
    }

    // ── Null model ─────────────────────────────────────────────────────────

    [TestMethod]
    public void NullModelText_ReportsTheBookRunAndThreeComparisons()
    {
        var bookB = new PermutationTest.Report(10_000, [], 5, 1.69, 0.2345);
        var defaultB = new PermutationTest.Report(10_000, [], 5, 1.69, 0.0264);
        var defaultA = new PermutationTest.Report(10_000, [], 4, 1.72, 0.0906);
        var bookA = new PermutationTest.Report(10_000, [], 4, 1.72, 0.1111);

        var lines = ReportText.NullModelResult(new NullModelSet(bookB, defaultB, defaultA, bookA));

        lines.Should().HaveCount(5);
        lines[0].Should().Contain("On version B, with the book's letter rules").And.Contain("p = 0.2345, which is not below 0.05.");
        lines[2].Should().Contain("version B with the default letter reader").And.Contain("p = 0.0264");
        lines[3].Should().Contain("version A as loaded with the default letter reader: 4 per-sura totals").And.Contain("p = 0.0906");
        lines[4].Should().Contain("version A as loaded with the book's letter rules").And.Contain("p = 0.1111");
    }

    [TestMethod]
    public void NullModelText_SaysBelowThresholdOnlyWhenItIs()
    {
        var b = new PermutationTest.Report(10_000, [], 9, 1.72, 0.0012);
        var set = new NullModelSet(b, b, b, b);
        ReportText.NullModelResult(set)[0].Should().Contain("p = 0.0012, below 0.05.");
    }

    [TestMethod]
    public void NullModelIntro_StatesTheCombinedTotalLimit()
    {
        var b = new PermutationTest.Report(10_000, [], 5, 1.69, 0.0264);
        ReportText.NullModelIntro(b).Should().Contain("Combined totals").And.Contain("are not tested");
    }

    [TestMethod]
    public void BookReader_ObservedTotal_MatchesBookRuleCounts()
    {
        var textB = TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B);

        // Independent count: each sura's total of the set's letters, by the book's letter counter.
        int expected = 0;
        foreach (var set in PermutationTest.Sets)
            foreach (var sura in set.Suras)
                if (set.Letters.Sum(letter => BookRules.LetterFreqInSura(textB, sura, letter)) % 19 == 0)
                    expected++;

        PermutationTest.Run(textB, runs: 1, reader: LetterReaders.Book).ObservedTotal.Should().Be(expected);
    }

    [TestMethod]
    public void DefaultReader_ObservedTotals_AreUnchanged()
    {
        var quran = TestHelper.LoadQuran();
        var textB = TextVersionFactory.Derive(quran, TextVersions.B);

        PermutationTest.Run(textB, runs: 1, reader: LetterReaders.Default).ObservedTotal.Should().Be(5);
        PermutationTest.Run(quran, runs: 1, reader: LetterReaders.Default).ObservedTotal.Should().Be(4);
    }

    // ── Script runs (Arabic inside Latin text) ─────────────────────────────

    [TestMethod]
    public void InlineText_SplitsArabicRunsFromLatinPunctuation()
    {
        var parts = InlineText.Split("(الم)");
        parts.Select(p => p.Text).Should().Equal("(", "الم", ")");
        parts.Select(p => p.Kind).Should().Equal(InlineKind.Latin, InlineKind.Arabic, InlineKind.Latin);
    }

    [TestMethod]
    public void InlineText_KeepsTheSourceOrderOfWords()
    {
        var parts = InlineText.Split("Word عليها تسعة عشر end");

        string.Concat(parts.Select(p => p.Text)).Should().Be("Word عليها تسعة عشر end");
        parts.Select(p => p.Text).Should().Equal("Word ", "عليها", " ", "تسعة", " ", "عشر", " end");
        parts.Where(p => p.Kind == InlineKind.Arabic).Should().HaveCount(3);
    }

    [TestMethod]
    public void InlineText_EmptyTextHasNoRuns()
    {
        InlineText.Split("").Should().BeEmpty();
    }
}
