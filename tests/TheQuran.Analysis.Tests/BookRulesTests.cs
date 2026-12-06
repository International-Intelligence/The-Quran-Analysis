using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>The book method's primitives, and the expected book values of documents/analysis/method-for-chapter.md.</summary>
[TestClass]
public class BookRulesTests
{
    private static QuranText B() => TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B);

    [TestMethod]
    public void Normalise_KeepsTaMarbutaYaMaksuraAndHamzas_ButReadsAlefVariantsAsAlef()
    {
        BookRules.Normalise("أإآٱ").Should().Be("اااا");
        BookRules.Normalise("ةىؤئء").Should().Be("ةىؤئء");
    }

    [TestMethod]
    public void CountLetter_YaCountsYaMaksura_AlefDoesNot()
    {
        BookRules.CountLetter("ى", 'ي').Should().Be(1);
        BookRules.CountLetter("ي ى", 'ي').Should().Be(2);
        BookRules.CountLetter("ى", 'ا').Should().Be(0);
        BookRules.CountLetter("ة", 'ت').Should().Be(0, "ة is not ت");
    }

    [TestMethod]
    public void Jummal_UsesTheStandardTable_WithTaMarbutaFixedAt400_AndYaMaksuraAt10()
    {
        BookRules.Jummal("سبعة").Should().Be(532, "ة is 400, decided");
        BookRules.Jummal("عشر").Should().Be(570);
        BookRules.Jummal("واحد").Should().Be(19);
        BookRules.Jummal("ى").Should().Be(10, "ى is yā'");
    }

    [TestMethod]
    public void HamzaCarrierRule_CarrierCountsHamzaNever()
    {
        // ؤ is wāw (6), ئ is yāʾ (10), ء is not a letter (0).
        BookRules.Jummal("ؤ").Should().Be(6);
        BookRules.Jummal("ئ").Should().Be(10);
        BookRules.Jummal("ء").Should().Be(0);
        BookRules.LetterCount("ء").Should().Be(0);
        BookRules.LetterCount("جاء").Should().Be(2, "the hamza of جاء is not a letter");
        BookRules.CountLetter("ئ", 'ي').Should().Be(1, "ئ is counted with ي");
        BookRules.CountLetter("ؤ", 'و').Should().Be(1, "ؤ is counted as و");
        BookRules.CountLetter("ء", 'ا').Should().Be(0);
    }

    [TestMethod]
    public void Words_KeepHamzaSignsAsWritten()
    {
        // Word identification reads words as written; only letter totals and values change.
        BookRules.Words("شيء").Should().BeEquivalentTo(["شيء"]);
        BookRules.Words("جاء ئ").Should().BeEquivalentTo(["جاء", "ئ"]);
        BookRules.IsShay("شيء").Should().BeTrue();
    }

    [TestMethod]
    public void WordRule_ExcludesRahmanaTheVerb_AndPossessiveAsm()
    {
        BookRules.IsRahman("رحمنا").Should().BeFalse();
        BookRules.IsRahman("الرحمن").Should().BeTrue();
        BookRules.IsIsm("اسمه").Should().BeFalse("a pronoun suffix is not counted");
        BookRules.IsIsm("باسم").Should().BeTrue();
    }

    [TestMethod]
    public void BookValues_MatchTheExpectedFiguresOfTheMethod()
    {
        var q = B();
        var words = BookRules.WordsWithVerse(q).ToList();

        words.Count(x => BookRules.IsGod(x.Word)).Should().Be(2704);
        words.Count(x => BookRules.IsIsm(x.Word)).Should().Be(22);
        words.Count(x => BookRules.IsRahman(x.Word)).Should().Be(57);
        words.Count(x => BookRules.IsRaheem(x.Word)).Should().Be(115);
        words.Count(x => BookRules.IsSalat(x.Word)).Should().Be(67);
        words.Count(x => BookRules.IsYawm(x.Word)).Should().Be(365);
        words.Count(x => BookRules.IsShahr(x.Word)).Should().Be(12);
        words.Count(x => BookRules.IsAyyam(x.Word)).Should().Be(27);
        words.Count(x => BookRules.IsShay(x.Word)).Should().Be(279);
    }
}
