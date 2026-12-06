using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the cause of شيء counting as 0 in the Uthmanic edition (quran.txt), and the guard that keeps
/// quran_simple.txt unchanged by the fix. quran_simple.txt is the file the tools read; quran.txt is a
/// second text used only for this check.
/// </summary>
[TestClass]
public class UthmanicEditionTests
{
    [TestMethod]
    public void Uthmanic_ShayCountsAs190_NotZero()
    {
        // The rasm writes شَىءٍ with alef maksura and hamza (ى + ء). Before the fix ى folded to ا and
        // the token became شاء (the verb "to will"), so the count of شيء was 0.
        var uthmanic = TestHelper.LoadEdition("quran.txt");

        CountingRules.Exact(uthmanic, "شيء").Should().Be(190);
    }

    [TestMethod]
    public void Uthmanic_ShayRaw_IsAlefMaksuraThenHamza()
    {
        var raw = TestHelper.ReadEdition("quran.txt");

        raw.Should().Contain("شَىءٍ", "the Uthmanic rasm of شيء");
    }

    [TestMethod]
    public void AlefMaksuraBeforeHamza_FoldsToYeh()
    {
        ArabicNormalizer.WordTokens("شَىءٍ").Should().Equal("شيء");
        ArabicNormalizer.LetterCount("شَىءٍ").Should().Be(3);
    }

    [TestMethod]
    public void AlefMaksuraElsewhere_StillFoldsToAlef()
    {
        // The general rule is unchanged: ى folds to ا where no hamza follows (على → علا).
        ArabicNormalizer.WordTokens("عَلىٰ").Should().Equal("علا");
    }

    [TestMethod]
    public void SimpleText_HasNoAlefMaksuraBeforeHamza()
    {
        // The fold changes text only where ى is directly followed by ء. quran_simple.txt has no such pair,
        // so every count on it is identical before and after the fix.
        TestHelper.ReadEdition("quran_simple.txt").Should().NotContain("ىء");
    }

    [TestMethod]
    public void TaMarbutaFoldsByDefault_ButCanBeKeptForSpellingRules()
    {
        ArabicNormalizer.WordTokens("صلاة").Should().Equal("صلات");
        ArabicNormalizer.WordTokens("صلاة", foldTaMarbuta: false).Should().Equal("صلاة");
    }

    [TestMethod]
    public void SalatWithTaMarbuta_CountsTheSpelledForm()
    {
        // The alternative P09 rule reads the ة spelling from the verse text. It finds 67 on the simple text.
        CountingRules.SalatWithTaMarbuta(TestHelper.LoadQuran()).Should().Be(67);
    }
}
