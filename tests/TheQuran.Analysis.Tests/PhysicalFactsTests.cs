using FluentAssertions;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the verdict of every Code-19 claim against the bundled Quran text.
/// The expected pass/fail set is the honest baseline: a change here means either a
/// claim's outcome moved or the measurement changed, and both must be deliberate.
/// </summary>
[TestClass]
public class PhysicalFactsTests
{
    private static List<FactResult> Facts() => PhysicalFacts.CheckAll(TestHelper.LoadQuran());

    // Claims that hold on this text, with the measurement convention documented in PhysicalFacts.
    private static readonly string[] ExpectedPassing =
    [
        // Axiom-derived / structural
        "F01", "F02", "F05", "F06", "F09", "F14", "F15", "F16", "F19", "N01", "P08", "SC04",
        // Textual
        "F08", "F18", "FX08",
        // Letter frequency
        "F23a", "F23b", "F23c", "F25", "F26", "F28", "N06", "N07", "N08", "N09",
        // Semantic
        "F10", "N14", "N15", "N16", "N19", "N21", "N24", "N25", "FX15", "P04",
        // Abjad
        "F22", "N10", "N11",
        // Volume
        "N02", "N03", "N04", "N05", "N12", "N13",
        // Site claims
        "SC02", "SC05", "SC06",
        // PDF claims
        "P07",
    ];

    // Claims that fail on this text.
    private static readonly string[] ExpectedFailing =
    [
        // Sura 96/110/73 word & letter counts (orthography / word-splitting)
        "F03", "F04", "F07", "F17", "FX10",
        // Divine-name and root word counts
        "F11", "F12", "F13", "F21", "FX14",
        // Aggregate of F01/F03–F11
        "F20",
        // Muqatta'at letter sets — all but F26 fail
        "F24", "F29", "F30", "F31", "F32", "F33", "F34",
        // Sura 9 / 57 / 87 volume and divine-name prefix claims
        "N17", "N18", "N20", "N22", "N23",
        // Big-number concatenations — all 15 fail
        "NC01", "NC02", "NC03", "NC04", "NC05", "NC06", "NC07", "NC08",
        "NC09", "NC10", "NC11", "NC12", "NC13", "NC14", "NC15",
        // Site claims
        "SC01", "SC03",
        // PDF claims
        "P01", "P02", "P03", "P05", "P06", "P09", "P10",
        // The two-added-ayahs claim
        "A1",
    ];

    [TestMethod]
    public void EveryClaimHasAVerdict()
    {
        var facts = Facts();
        var asserted = facts.Where(f => f.IsAssertion).Select(f => f.FactId).ToList();

        asserted.Should().OnlyHaveUniqueItems("each FactId must be checked exactly once");
        (ExpectedPassing.Length + ExpectedFailing.Length).Should().Be(asserted.Count,
            "the expected sets must cover every asserted claim");
    }

    [TestMethod]
    public void ClaimsExpectedToPass_DoPass()
    {
        var facts = Facts().ToDictionary(f => f.FactId);

        var unexpected = ExpectedPassing
            .Where(id => !facts.TryGetValue(id, out var f) || !f.Passes)
            .Select(id => $"{id}: {(facts.TryGetValue(id, out var f) ? f.Notes : "missing")}")
            .ToList();

        unexpected.Should().BeEmpty("these claims hold on the bundled text");
    }

    [TestMethod]
    public void ClaimsExpectedToFail_DoFail()
    {
        var facts = Facts().ToDictionary(f => f.FactId);

        var unexpected = ExpectedFailing
            .Where(id => !facts.TryGetValue(id, out var f) || f.Passes)
            .Select(id => $"{id}: {(facts.TryGetValue(id, out var f) ? f.Computed : "missing")}")
            .ToList();

        unexpected.Should().BeEmpty("these claims do not hold on the bundled text");
    }

    [TestMethod]
    public void Probes_AreExcludedFromTheTally()
    {
        var facts = Facts();
        var probes = facts.Where(f => !f.IsAssertion).ToList();

        probes.Select(p => p.FactId).Should().BeEquivalentTo(["F27"]);
        probes.Should().OnlyContain(p => p.Expected == "n/a");
    }

    [TestMethod]
    public void Sura110WordCount_CountsNumberedVersesOnly()
    {
        // The 6348-verse edition stores an unnumbered Bismillah as verse 0; including it
        // gives 23 words and silently breaks the claim.
        var quran = TestHelper.LoadQuran();

        quran[110].Sum(v => v.WordCount).Should().Be(23);
        quran[110].Where(v => v.Number > 0).Sum(v => v.WordCount).Should().Be(19);
    }

    [TestMethod]
    public void Sura107LetterCount_CountsNumberedVersesOnly()
    {
        var quran = TestHelper.LoadQuran();

        quran[107].Sum(v => v.LetterCount).Should().Be(133);
        quran[107].Where(v => v.Number > 0).Sum(v => v.LetterCount).Should().Be(114);
    }

    [TestMethod]
    public void HaMim_DoesNotDoubleCountTheBismillah()
    {
        // Verse 0 already holds each sura's Bismillah, so adding it again yields 2182.
        var fact = PhysicalFacts.F26_HaMimLetterTotal(TestHelper.LoadQuran());

        fact.Computed.Should().Be("2147");
    }

    [TestMethod]
    public void TwoAddedAyahs_HalfTheSubChecksHold()
    {
        var fact = PhysicalFacts.A1_Nine128_129AreInterpolations(TestHelper.LoadQuran());

        fact.Passes.Should().BeFalse("the claim requires all five sub-checks");
        fact.Computed.Should().Be("3/5");
        fact.Notes.Should().Contain("الله 1–9:127 = 1001", "the famous 1273 proof does not reproduce");
    }
}
