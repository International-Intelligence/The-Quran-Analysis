using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.Report;
using TheQuran.Analysis.WordAnalysis;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the golden-ratio and structure claims (G01–G10) and the word-count claims (W01–W17) on each text version, the
/// word-frequency engine on the book method, and the abjad values it relies on.
/// </summary>
[TestClass]
public class GoldenAndWordClaimsTests
{
    private static readonly Lazy<ClaimVerdictMatrix> Matrix =
        new(() => ClaimVerdictMatrix.Evaluate(TestHelper.LoadQuran()));

    private static readonly Lazy<Dictionary<TextVersions, List<FactResult>>> Checks = new(() =>
        Enum.GetValues<TextVersions>().ToDictionary(
            v => v,
            v => ClaimChecks.CheckAll(TextVersionFactory.Derive(TestHelper.LoadQuran(), v))));

    private static FactResult Check(TextVersions v, string id) =>
        Checks.Value[v].Single(f => f.FactId == id);

    private static VersionVerdict At(string id, TextVersions v) =>
        Matrix.Value.Rows.Single(r => r.FactId == id).Versions[v];

    // ── Golden ratio and structure ──────────────────────────────────────────

    [TestMethod]
    public void G01_MeasuresTheRatioOnEachVersion()
    {
        Check(TextVersions.A, "G01").Computed.Should().StartWith("1.6184");
        Check(TextVersions.B, "G01").Computed.Should().StartWith("1.6184");
        Check(TextVersions.C, "G01").Computed.Should().StartWith("1.6191");
        Check(TextVersions.D, "G01").Computed.Should().StartWith("1.6191");
        Check(TextVersions.B, "G01").Passes.Should().BeTrue("0.024% is within 0.1%");
        Check(TextVersions.C, "G01").Passes.Should().BeTrue("0.065% is within 0.1%");
    }

    [TestMethod]
    public void G02AndG03_AreOneFact_HoldOnEveryVersion()
    {
        foreach (var v in Enum.GetValues<TextVersions>())
        {
            Check(v, "G02").Passes.Should().BeTrue($"even sum equals total on version {v}");
            Check(v, "G03").Passes.Should().BeTrue($"odd sum is 6555 on version {v}");
        }
        Check(TextVersions.B, "G03").Computed.Should().Be("6555");
    }

    [TestMethod]
    public void G04_FiftySevenFiftyNoneAtThirtyNine()
    {
        Check(TextVersions.B, "G04").Computed.Should().Be("57 / 57 / 0");
        Check(TextVersions.B, "G04").Passes.Should().BeTrue();
    }

    [TestMethod]
    public void G05_BlockPatternFailsOnBlockTwo()
    {
        // Block 2 has 12 homogeneous and 7 heterogeneous; the pattern requires heterogeneous ≥ homogeneous there.
        Check(TextVersions.B, "G05").Passes.Should().BeFalse();
        Check(TextVersions.B, "G05").Computed.Should().Contain("2: 12/7");
    }

    [TestMethod]
    public void G06And07_AreProbes()
    {
        foreach (var id in new[] { "G06", "G07" })
        {
            Check(TextVersions.B, id).IsAssertion.Should().BeFalse(id);
            At(id, TextVersions.B).Status.Should().Be(VerdictStatus.Probe, id);
        }
        Check(TextVersions.B, "G07").Computed.Should().Contain("0.8889").And.Contain("1.1250");
    }

    [TestMethod]
    public void G08_VerseNumberTotal_HoldsWhereNineOneTwentyEightKept()
    {
        Check(TextVersions.A, "G08").Computed.Should().Be("333,667");
        Check(TextVersions.B, "G08").Passes.Should().BeTrue();
        Check(TextVersions.C, "G08").Computed.Should().Be("333,410");
        Check(TextVersions.C, "G08").Passes.Should().BeFalse();
        Check(TextVersions.D, "G08").Passes.Should().BeFalse();
    }

    [TestMethod]
    public void G09AndG10_OddAndEvenVerseNumberSums_AreMeasuredNotSixThousandTwoHundredThirtySix()
    {
        Check(TextVersions.B, "G09").Computed.Should().Be("166,649");
        Check(TextVersions.B, "G10").Computed.Should().Be("167,018");
        Check(TextVersions.C, "G09").Computed.Should().Be("166,520");
        Check(TextVersions.C, "G10").Computed.Should().Be("166,890");
        Check(TextVersions.B, "G09").Passes.Should().BeFalse();
        Check(TextVersions.B, "G10").Passes.Should().BeFalse();
    }

    // ── Word-count claims ───────────────────────────────────────────────────

    [TestMethod]
    [DataRow("W01", "68")]
    [DataRow("W02", "17")]
    [DataRow("W03", "30")]
    [DataRow("W04", "24")]
    [DataRow("W05", "3")]
    [DataRow("W06", "3")]
    [DataRow("W07", "12")]
    [DataRow("W08", "33")]
    [DataRow("W09", "71")]
    [DataRow("W10", "36")]
    [DataRow("W11", "115")]
    [DataRow("W12", "115")]
    [DataRow("W13", "9")]
    [DataRow("W14", "11")]
    [DataRow("W15", "25")]
    [DataRow("W16", "25")]
    [DataRow("W17", "365")]
    public void WordClaim_MeasuredOnVersionB(string id, string expected)
    {
        Check(TextVersions.B, id).Computed.Should().Be(expected, id);
    }

    [TestMethod]
    public void WordClaims_AgreeOnAAndB_AndOnCAndD()
    {
        // None of the words occurs in a verse-0 Bismillah or in 9:128–129, so the pairs agree.
        foreach (var check in Checks.Value[TextVersions.B].Where(f => f.FactId.StartsWith('W')))
        {
            Check(TextVersions.A, check.FactId).Computed.Should().Be(check.Computed, check.FactId);
            Check(TextVersions.C, check.FactId).Computed.Should().Be(Check(TextVersions.D, check.FactId).Computed, check.FactId);
        }
    }

    [TestMethod]
    public void WordClaims_HoldExactlyWhereTheFigureIsReached()
    {
        var holds = Checks.Value[TextVersions.B].Where(f => f.FactId.StartsWith('W') && f.Passes).Select(f => f.FactId);
        holds.Should().BeEquivalentTo(["W11", "W12", "W15", "W16"]);
    }

    [TestMethod]
    public void DayAndMonth_AreNotDuplicatedAsWordClaims()
    {
        // 365 and 12 stay in P02 and P04; the 354 claim is W17.
        Matrix.Value.Rows.Count(r => r.FactId is "P02" or "P04").Should().Be(2);
    }

    // ── Matrix and report ───────────────────────────────────────────────────

    [TestMethod]
    public void Matrix_ContainsEveryNewRow_WithAVerdictOnEveryVersion()
    {
        var ids = Matrix.Value.Rows.Select(r => r.FactId).ToHashSet();
        foreach (var id in Enumerable.Range(1, 10).Select(i => $"G{i:D2}")) ids.Should().Contain(id);
        foreach (var id in Enumerable.Range(1, 17).Select(i => $"W{i:D2}")) ids.Should().Contain(id);
    }

    [TestMethod]
    public void ProjectEdition_HasStructureAndWordFamilies()
    {
        var model = new BookReportModel(ClaimEdition.Project, TestHelper.LoadQuran(), Matrix.Value,
            Checks.Value[TextVersions.B]);

        var families = model.Families.ToDictionary(f => f.Key, f => f.Claims.Count);
        families["G"].Should().Be(10);
        families["W"].Should().Be(17);
        model.Claims.Where(c => c.Family == "G" && c.IsAssertion).Should().HaveCount(8);
        model.Claims.Where(c => c.Family == "W").Should().OnlyContain(c => c.IsAssertion);
    }

    [TestMethod]
    public void KhalifaEdition_IsUnchangedByTheNewFamilies()
    {
        var model = new BookReportModel(ClaimEdition.Khalifa, TestHelper.LoadQuran(), Matrix.Value,
            Checks.Value[TextVersions.B]);
        model.Claims.Should().OnlyContain(c => c.Id.StartsWith('F') || c.Id.StartsWith('A'));
    }

    // ── Evidence classes ────────────────────────────────────────────────────

    private static bool IsStructureOrWord(string id) => id.StartsWith('G') || id.StartsWith('W');

    [TestMethod]
    public void Evidence_OfClaimsThatPreDateGAndW_IsIdenticalWithOrWithoutTheNewRows()
    {
        foreach (var v in Enum.GetValues<TextVersions>())
        {
            var all = Checks.Value[v];
            var without = all.Where(f => !IsStructureOrWord(f.FactId)).ToList();
            without.Should().NotBeEmpty();

            foreach (var f in without)
            {
                EvidenceClassifier.Classify(f, all).Should().Be(EvidenceClassifier.Classify(f, without),
                    $"{f.FactId} class on version {v}");
                PreRegistration.FamilyOf(f.FactId, all).Should().Be(PreRegistration.FamilyOf(f.FactId, without),
                    $"{f.FactId} family on version {v}");
            }
        }
    }

    [TestMethod]
    public void Evidence_GAndW_AreSelected_WithNoChanceExpectation()
    {
        foreach (var f in Checks.Value[TextVersions.B].Where(f => IsStructureOrWord(f.FactId) && f.IsAssertion))
        {
            var family = PreRegistration.FamilyOf(f.FactId, Checks.Value[TextVersions.B]);
            family.Applies.Should().BeFalse(f.FactId);
            family.Family.Should().Be(PreRegistration.StructureAndWordFamily);
            family.Opportunities.Should().BeNull(f.FactId);
            family.ExpectedByChance.Should().BeNull(f.FactId);
            family.Ratio.Should().BeNull(f.FactId);
            EvidenceClassifier.Classify(f, Checks.Value[TextVersions.B]).Should().Be(EvidenceClass.Selected, f.FactId);
            EvidenceClassifier.Explain(EvidenceClass.Selected, f, Checks.Value[TextVersions.B])
                .Should().Contain("No 1-in-19 expectation applies", f.FactId);
        }
    }

    [TestMethod]
    public void Evidence_SearchedFamilies_DoNotCountGOrW()
    {
        foreach (var id in PreRegistration.SearchedIds)
            IsStructureOrWord(id).Should().BeFalse(id);
    }

    // ── Word frequency engine on the book method ────────────────────────────

    [TestMethod]
    public void WordFrequency_CountsSumToTheNumberedWordTotalOfVersionB()
    {
        var b = TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B);
        var stats = WordFrequencyEngine.Analyze(b);

        long expected = b.NumberedVerses.Sum(v => (long)BookRules.Words(v.Text).Count);
        stats.Sum(w => (long)w.Count).Should().Be(expected);
        expected.Should().Be(BookRules.WordsWithVerse(b).Count(), "the numbered words are the whole word total of version B");
    }

    [TestMethod]
    public void WordFrequency_HasNoVerseZeroCounts()
    {
        var stats = WordFrequencyEngine.Analyze(TestHelper.LoadQuran());
        stats.Should().OnlyContain(w => w.FirstVerse > 0 && w.LastVerse > 0);
    }

    [TestMethod]
    public void WordFrequency_KeepsTheWordsCsvColumns()
    {
        var columns = typeof(WordStats).GetProperties().Select(p => p.Name).ToArray();
        columns.Should().Equal("Word", "Count", "CountMod19", "AbjadValue", "AbjadMod19", "FirstSura", "FirstVerse",
            "LastSura", "LastVerse", "CountDivisibleBy19", "AbjadDivisibleBy19");
    }

    [TestMethod]
    public void WordFrequency_AbjadValuesFollowTheBookTable()
    {
        var stats = WordFrequencyEngine.Analyze(TestHelper.LoadQuran()).ToDictionary(w => w.Word);
        stats["الله"].AbjadValue.Should().Be(66);
        stats["الحياة"].AbjadValue.Should().Be(450, "ة counts as ت (400)");
        stats["الدنيا"].AbjadValue.Should().Be(96, "ى counts as ي (10)");
    }

    [TestMethod]
    public void Jummal_OfSingleLetters_FollowTheBookRule()
    {
        BookRules.Jummal("ة").Should().Be(400);
        BookRules.Jummal("ى").Should().Be(10);
        BookRules.Jummal("ؤ").Should().Be(6);
        BookRules.Jummal("ئ").Should().Be(10);
        BookRules.Jummal("ء").Should().Be(0);
        BookRules.Jummal("أ").Should().Be(1, "أ is read as ا");
    }
}
