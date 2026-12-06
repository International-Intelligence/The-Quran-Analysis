using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the corrections to N03, N04, A1 (sub-check c), N08 and F20. Each is checked on version C,
/// where 9:128–129 are absent: a positional selection would silently measure 9:126–127 instead.
/// </summary>
[TestClass]
public class RevisedClaimsTests
{
    private static QuranText VersionC() =>
        TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.C);

    [TestMethod]
    public void N03_OnVersionC_MeasuresSuraNineWithoutTheTwoVerses()
    {
        // Sura 9 has no verses 128–129 in C, so the figure is the whole sura: 10977 under the carrier rule.
        // A positional Take(Count − 2) would drop 9:126–127 here and give a different sum.
        var fact = PhysicalFacts.N03_Sura9MinusLastTwo(VersionC());

        fact.Computed.Should().Be("10977");
        fact.Passes.Should().BeFalse();
    }

    [TestMethod]
    public void N03_OnVersionA_StillExcludesNineOneTwentyEightAndNineOneTwentyNine()
    {
        var fact = PhysicalFacts.N03_Sura9MinusLastTwo(TestHelper.LoadQuran());

        fact.Computed.Should().Be("10977");
        fact.Passes.Should().BeFalse();
    }

    [TestMethod]
    public void N04_OnVersionC_IsZeroBecauseTheVersesAreAbsent()
    {
        // Selecting by verse number finds nothing. The value is not a measurement and the matrix
        // reports the claim as not applicable.
        var fact = PhysicalFacts.N04_Sura9LastTwoLetters(VersionC());

        fact.Computed.Should().Be("0");
        fact.Passes.Should().BeFalse();
    }

    [TestMethod]
    public void N04_OnVersionA_SumsVersesOneTwentyEightAndOneTwentyNine()
    {
        var q = TestHelper.LoadQuran();
        var fact = PhysicalFacts.N04_Sura9LastTwoLetters(q);

        var byNumber = q[9].Where(v => v.Number is 128 or 129).Sum(v => BookRules.LetterCount(v.Text));
        fact.Computed.Should().Be(byNumber.ToString());
        fact.Computed.Should().Be("112", "the carrier rule gives 9:128–129 112 letters, not 114");
    }

    [TestMethod]
    public void A1_SubCheckC_OnVersionC_DoesNotHold_AndIsNotPositional()
    {
        var fact = PhysicalFacts.A1_Nine128_129AreInterpolations(VersionC());

        // The positional TakeLast(2) would report the letters of 9:126–127 (not 0) and could pass.
        fact.Notes.Should().Contain("c) 9:128+129 lc = 0 (need 114) ✗");
    }

    [TestMethod]
    public void A1_SubCheckC_OnVersionA_StillHolds()
    {
        var fact = PhysicalFacts.A1_Nine128_129AreInterpolations(TestHelper.LoadQuran());

        fact.Notes.Should().Contain("c) 9:128+129 lc = 112 (need 114) ✗");
        fact.Computed.Should().Be("1/5", "the claim as a whole still fails on version A");
    }

    [TestMethod]
    public void N08_HoldsOnlyAtThePublishedFigure()
    {
        var fact = PhysicalFacts.N08_AlefInitialedSuras(
            TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B));

        fact.Expected.Should().Be("28063");
        fact.Computed.Should().Be("28063");
        fact.Passes.Should().BeTrue("the book method (ا without ى, numbered verses) gives the published figure");
        fact.Notes.Should().Contain("÷ 19", "the divisibility is recorded in the notes");
        fact.Notes.Should().Contain("holds only at the published 28063");
    }

    [TestMethod]
    public void N08_ProducesTheDividedValueInNotesEvenWhenFailing()
    {
        // 28063 ÷ 19 = 1477 remainder 0. The note records that, so the reader can see why divisibility is not enough.
        var fact = PhysicalFacts.N08_AlefInitialedSuras(
            TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B));

        fact.Notes.Should().Contain("rem 0");
    }

    [TestMethod]
    public void F20_IsNotAnAssertion()
    {
        var fact = PhysicalFacts.F20_Sura96OpeningMultiplesOf19Sum(TestHelper.LoadQuran());

        fact.IsAssertion.Should().BeFalse();
        fact.Expected.Should().Be("n/a");
        fact.Notes.Should().Contain("NOT ASSERTED");
        fact.Notes.Should().Contain("2698", "the defect is that F11 is stated as 2698");
    }

    [TestMethod]
    public void F20_IsExcludedFromTheTally()
    {
        var facts = PhysicalFacts.CheckAll(TestHelper.LoadQuran());

        facts.Count(f => f.IsAssertion).Should().Be(95);
        facts.Count(f => !f.IsAssertion).Should().Be(2);
    }

    [TestMethod]
    public void EvidenceClassifier_ClassifiesF20AsAProbe()
    {
        var facts = PhysicalFacts.CheckAll(TestHelper.LoadQuran());
        var f20 = facts.First(f => f.FactId == "F20");

        EvidenceClassifier.Classify(f20, facts).Should().Be(EvidenceClass.Probe);
    }
}
