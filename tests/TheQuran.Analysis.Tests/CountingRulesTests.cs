using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the exact value each counting rule produces, so a rule cannot drift silently.
/// The expected values are the ones traced by TheQuran.Analysis.Diagnostics.
/// </summary>
[TestClass]
public class CountingRulesTests
{
    private static QuranText Q() => TestHelper.LoadQuran();

    // ── Normalisation ──────────────────────────────────────────────────────

    [TestMethod]
    public void Normalizer_CountsBareConsonantsOnly()
    {
        // The revealed text had no diacritics; the normaliser must not count marks.
        ArabicNormalizer.LetterCount("بِسْمِ").Should().Be(3);
        ArabicNormalizer.LetterCount("بسم").Should().Be(3);
    }

    [TestMethod]
    public void Abjad_TaMarbutaCountsAsTeh()
    {
        // Required for سبعة = 532; counting ة as ه would give 137.
        ArabicNormalizer.AbjadValue("سبعة").Should().Be(532);
    }

    // ── Divine names ───────────────────────────────────────────────────────

    [TestMethod]
    public void AllahForms_ExcludesOathParticleAndVerb()
    {
        var q = Q();

        // تالله / وتالله are the oath particle "by God", not the divine name.
        CountingRules.Exact(q, "تالله").Should().Be(8);
        CountingRules.Exact(q, "وتالله").Should().Be(1);

        // يضلله ("He leads him astray") contains لله but is not the divine name.
        CountingRules.Exact(q, "يضلله").Should().Be(1);

        // The rule must therefore be 9 lower than a naive suffix count, and 1 lower again.
        int naive = CountingRules.EndsWith(q, "لله");
        CountingRules.AllahForms(q).Should().Be(naive - 9 - 1 - 1,
            "oaths (9), يضلله (1) and ابالله (1) are excluded");
    }

    [TestMethod]
    public void AllahForms_ExactValue()
        => CountingRules.AllahForms(Q()).Should().Be(2801);

    [TestMethod]
    public void RahmanForms_UsesExactFormsNotSubstring()
    {
        var q = Q();

        // A substring rule would also catch the verbs وارحمنا, يرحمنا, رحمنا …
        CountingRules.Contains(q, "رحمن").Should().BeGreaterThan(CountingRules.RahmanForms(q));
        CountingRules.RahmanForms(q).Should().Be(169);
    }

    [TestMethod]
    public void RaheemForms_ExactValue()
        => CountingRules.RaheemForms(Q()).Should().Be(227);

    // ── Prayer ─────────────────────────────────────────────────────────────

    [TestMethod]
    public void SalatRule_ExcludesMufassalat()
    {
        var q = Q();

        // مفصلات ("detailed", Q 7:133) shares the صلات sequence but is a different root.
        CountingRules.Exact(q, "مفصلات").Should().Be(1);
        CountingRules.IsSalatToken("مفصلات").Should().BeFalse();
        CountingRules.IsSalatToken("الصلات").Should().BeTrue();
        CountingRules.IsSalatToken("صلوت").Should().BeTrue();
    }

    [TestMethod]
    public void SalatTokens_ExactValue()
        => CountingRules.SalatTokens(Q()).Should().Be(83);

    // ── Day ────────────────────────────────────────────────────────────────

    [TestMethod]
    public void YawmRule_ExcludesPrefixedBelieveVerbs()
    {
        var q = Q();

        // These start with a conjunction or preposition, so a StartsWith("يومن") guard misses them.
        foreach (var form in new[] { "ليومنوا", "ويومن", "ليومنن", "وليومنوا", "فليومن", "فيومنوا", "ويومنون" })
        {
            CountingRules.Exact(q, form).Should().BeGreaterThan(0, $"{form} occurs in the text");
            CountingRules.IsBelieveVerb(form).Should().BeTrue($"{form} is a form of the verb أمن");
            CountingRules.IsYawmToken(form).Should().BeFalse($"{form} is not a day");
        }

        // يومنا ("our day") is a genuine day form and must survive.
        CountingRules.IsYawmToken("يومنا").Should().BeTrue();
    }

    [TestMethod]
    public void YawmTokens_ExactValue()
        => CountingRules.YawmTokens(Q()).Should().Be(453);

    // ── Abjad volume ───────────────────────────────────────────────────────

    [TestMethod]
    public void SuraAbjad_ExcludesVerseZeroBismillah()
    {
        var q = Q();

        // The verse-0 Bismillah carries abjad 786; including it inflates the sura total.
        long withBism = q[57].Sum(v => v.AbjadValue);
        long numberedOnly = CountingRules.AbjadInSura(q, 57);

        (withBism - numberedOnly).Should().Be(786);
        numberedOnly.Should().Be(195236);
    }

    // ── Cross-check against Khalifa's published figures ────────────────────

    [TestMethod]
    public void KhalifaFigures_ReproduceWhereTheTextMatches()
    {
        var q = Q();

        // These four reproduce exactly, which shows the text is essentially Khalifa's.
        (CountingRules.LetterInSura(q, 42, 'ع') +
         CountingRules.LetterInSura(q, 42, 'س') +
         CountingRules.LetterInSura(q, 42, 'ق')).Should().Be(209, "Khalifa: A.S.Q. in Sura 42 = 209");

        CountingRules.LetterInSura(q, 42, 'ق').Should().Be(57, "Khalifa: Q in Sura 42 = 57");
        CountingRules.LetterInSura(q, 50, 'ق').Should().Be(57, "Khalifa: Q in Sura 50 = 57");

        (CountingRules.LetterInSura(q, 7, 'ص') +
         CountingRules.LetterInSura(q, 19, 'ص') +
         CountingRules.LetterInSura(q, 38, 'ص')).Should().Be(152, "Khalifa: Saad in 7+19+38 = 152");

        CountingRules.LetterInSura(q, 2, 'م').Should().Be(2195, "Khalifa: M in Sura 2 = 2195");
    }

    [TestMethod]
    public void KhalifaFigures_AlefCountIsUnreproducible()
    {
        var q = Q();

        // Khalifa states A = 4502 in Sura 2 (footnote 2:1). No alef convention on this text
        // produces that figure, while lam (off by 3) and meem (exact) do reproduce.
        int alefAll = CountingRules.LetterInSura(q, 2, 'ا');
        alefAll.Should().Be(4927);
        (alefAll - 4502).Should().Be(425, "Khalifa's alef count is 425 lower and cannot be derived");

        CountingRules.LetterInSura(q, 2, 'ل').Should().Be(3205, "Khalifa: L = 3202 (off by 3)");
    }

    // ── Evidence layer ─────────────────────────────────────────────────────

    [TestMethod]
    public void NullModel_RealTextBarelyBeatsRandomLetters()
    {
        // Each run replaces every letter with one drawn from the corpus distribution. The
        // real text produces 4 per-sura totals divisible by 19 (default letter reader, version A) against a null mean near 1.7. That is more than
        // chance but does not reach p < 0.05, so the claim is suggestive, not established.
        var report = PermutationTest.Run(Q(), runs: 2_000, seed: 19);

        report.ObservedTotal.Should().Be(4);
        report.NullMean.Should().BeInRange(1.4, 2.1);
        report.PValue.Should().BeGreaterThan(0.05, "the result does not reach significance");
        report.Significant.Should().BeFalse();
    }

    [TestMethod]
    public void NullModel_PValueIsStableAcrossSeeds()
    {
        // A fragile p-value would mean the test is noise. Different seeds must agree closely.
        foreach (var seed in new[] { 1, 7, 42 })
        {
            var r = PermutationTest.Run(Q(), runs: 1_000, seed: seed);
            r.ObservedTotal.Should().Be(4);
            r.PValue.Should().BeInRange(0.02, 0.20, $"seed {seed} should give a comparable p-value");
        }
    }

    [TestMethod]
    public void EvidenceClass_SeparatesStructureFromSearch()
    {
        var facts = PhysicalFacts.CheckAll(Q());

        // The Bismillah's 19 letters follow from the text; nothing was searched.
        EvidenceClassifier.Classify(facts.First(f => f.FactId == "F01"), facts)
            .Should().Be(EvidenceClass.PreRegistered);

        // A muqattaʿāt set is one of 29 published chances whose input cannot be derived.
        EvidenceClassifier.Classify(facts.First(f => f.FactId == "F29"), facts)
            .Should().Be(EvidenceClass.Unreproducible);

        // The concatenations were found by searching, so they carry no predictive weight.
        EvidenceClassifier.Classify(facts.First(f => f.FactId == "NC01"), facts)
            .Should().Be(EvidenceClass.Selected);

        // A probe asserts nothing.
        EvidenceClassifier.Classify(facts.First(f => f.FactId == "F27"), facts)
            .Should().Be(EvidenceClass.Probe);
    }

    [TestMethod]
    public void PreRegistration_KnowsWhatKhalifaPublished()
    {
        PreRegistration.IsPublished("F01").Should().BeTrue();
        PreRegistration.IsPublished("F29").Should().BeTrue();
        PreRegistration.IsPublished("A1").Should().BeTrue();

        // These were found by this project's search, not published by Khalifa.
        PreRegistration.IsPublished("NC01").Should().BeFalse();
        PreRegistration.IsPublished("N22").Should().BeFalse();
    }
}
