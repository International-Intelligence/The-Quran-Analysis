using FluentAssertions;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the book verdict (version B) of every Code-19 claim against the bundled Quran text.
/// The expected pass/fail set is the honest baseline: a change here means either a
/// claim's outcome moved or the measurement changed, and both must be deliberate.
/// </summary>
[TestClass]
public class PhysicalFactsTests
{
    /// <summary>The book verdict is measured on version B: numbered verses only, 9:128–129 kept.</summary>
    private static List<FactResult> Facts() =>
        PhysicalFacts.CheckAll(TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B));

    // Claims that hold under the book method on version B (quran_simple.txt, numbered verses, 9:128–129 kept).
    private static readonly string[] ExpectedPassing =
    [
        "F01", "F02", "F05", "F06", "F08", "F12", "F14", "F15", "F16", "F18", "F19", "F22", "N18", "N22", "N23",
        "F23a", "F23b", "F23c", "F25", "FX08", "FX15", "N01", "N06", "N07",
        "N08", "N09", "N10", "N11", "N14", "N15", "N16", "N17", "N21", "N24", "N25",
        "SC04", "SC05", "SC06", "P02", "P04", "P07", "P08", "P09",
    ];

    // Claims that fail under the book method on version B (hamza carrier rule applied).
    private static readonly string[] ExpectedFailing =
    [
        "F03", "F04", "F07", "F09", "F10", "F11", "F13", "N13", "F17", "F21", "F24", "F26", "F28", "F29", "F30", "F31",
        "F32", "F33", "F34", "FX10", "FX14", "N02", "N03", "N04", "N05", "N12", "N19", "N20",
        "NC01", "NC02", "NC03", "NC04", "NC05", "NC06", "NC07", "NC08", "NC09", "NC10", "NC11", "NC12",
        "NC13", "NC14", "NC15", "SC01", "SC02", "SC03", "P01", "P03", "P05", "P06", "P10", "A1",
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

        // F20 is not asserted because its definition is defective; F27 is a measurement only.
        probes.Select(p => p.FactId).Should().BeEquivalentTo(["F20", "F27"]);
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

        quran[107].Sum(v => BookRules.LetterCount(v.Text)).Should().Be(132, "the carrier rule: 133 less the hamza of 107");
        quran[107].Where(v => v.Number > 0).Sum(v => BookRules.LetterCount(v.Text)).Should().Be(113);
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
        var fact = PhysicalFacts.A1_Nine128_129AreInterpolations(
            TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B));

        fact.Passes.Should().BeFalse("the claim requires all five sub-checks");
        fact.Computed.Should().Be("1/5");
        fact.Notes.Should().Contain("الله 1–9:127 = 1276", "the famous 1273 proof does not reproduce under the book word rule");
    }
}
