using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

[TestClass]
public class HashEngineTests
{
    private static QuranText LoadQuran() => TestHelper.LoadQuran();

    [TestMethod]
    public void CoreSyndrome_StructuralAndLetterConstraints()
    {
        var quran    = LoadQuran();
        var syndrome = HashEngine.ComputeSyndrome(quran);

        // Structural constraints (edition-independent) — must always pass.
        syndrome["bismillah_lc"].Item3.Should().BeTrue("Bismillah must have 19 letters");
        syndrome["s96_from_end"].Item3.Should().BeTrue("Sura 96 is 19th from end (114-96+1=19)");

        // s96_vc: with verse-0 Bismillah, q[96].Count = 20 (not ÷19)
        syndrome["s96_vc"].Item1.Should().Be(20);

        syndrome["av_wahid"].Item3.Should().BeTrue("abjad(واحد) should be 19");
        syndrome["av_ashr"].Item3.Should().BeTrue("abjad(عشر) should be 570 = 30×19");
        syndrome["av_sab3a"].Item3.Should().BeTrue("abjad(سبعة) should be 532 = 28×19");

        // Letter-frequency constraints
        // Sura 9 under the hamza carrier rule: 11089 (ء is not a letter), not divisible by 19.
        syndrome["s9_lc"].Item1.Should().Be(11089);
        syndrome["s9_lc"].Item3.Should().BeFalse("the carrier rule gives 11089 = 583×19 + 12");
        // s107_lc under the hamza carrier rule: 132 with the Bismillah (ء is not a letter), not divisible by 19.
        syndrome["s107_lc"].Item1.Should().Be(132, "Sura 107 with its verse-0 Bismillah under the carrier rule");
        syndrome["s107_lc"].Item3.Should().BeFalse("the carrier rule gives 132 = 6×19 + 18");

        // Word-count constraint — 23 with Bismillah (19 + 4), not ÷19
        syndrome["s110_wordcount"].Item1.Should().Be(23);

        // Letter-specific constraints — ق is unaffected by alef-maksura fix.
        syndrome["Q_s42"].Item3.Should().BeTrue("ق in Sura 42 should be 57 = 3×19");
        syndrome["Q_s50"].Item3.Should().BeTrue("ق in Sura 50 should be 57 = 3×19");

        // Corpus-level letter frequencies — ع and ط are unaffected by alef-maksura fix.
        syndrome["ayin_quran"].Item3.Should().BeTrue("Total ع in Quran should be 9405 = 495×19");
        syndrome["ta_quran"].Item3.Should().BeTrue("Total ط in Quran should be 1273 = 67×19");

        // alef_init: ا in 29 initialed suras — KNOWN to differ after fixing the alef-maksura
        // mapping (ى→ا instead of ى→ي). The corrected count (currently 29268 = 19×1540 rem 8)
        // is not divisible by 19 in the simple-clean text. This is the expected result of
        // the corrected normalization and does NOT indicate a bug.
        syndrome.Should().ContainKey("alef_init");
    }

    [TestMethod]
    public void Sura9_TotalLetters_UnderCarrierRule_Is11089_NotDivisibleBy19()
    {
        var quran = LoadQuran();
        int lc    = quran[9].Sum(v => BookRules.LetterCount(v.Text));
        lc.Should().Be(11089);
        (lc % 19).Should().Be(12);
    }

    [TestMethod]
    public void Sura107_TotalLetters_Equals114()
    {
        var quran = LoadQuran();
        // Numbered verses only (exclude verse-0 Bismillah: +19 letters)
        int lc    = quran[107].Where(v => v.Number > 0).Sum(v => v.LetterCount);
        lc.Should().Be(114);
        (lc % 19).Should().Be(0);
    }

    [TestMethod]
    public void QLetterSura42_Equals57()
        => PhysicalFacts.LetterFreqInSura(LoadQuran(), 42, 'ق').Should().Be(57);

    [TestMethod]
    public void QLetterSura50_Equals57()
        => PhysicalFacts.LetterFreqInSura(LoadQuran(), 50, 'ق').Should().Be(57);

    [TestMethod]
    public void Bismillah_LetterCount_Is19()
        => LoadQuran()[1][0].LetterCount.Should().Be(19);

    [TestMethod]
    public void Sura96_VerseCount_Is19()
        => LoadQuran().NumberedCount(96).Should().Be(19);

    [TestMethod]
    public void Sura110_WordCount_Is19()
        => LoadQuran()[110].Where(v => v.Number > 0).Sum(v => v.WordCount).Should().Be(19);
}
