using System.Numerics;
using System.Text;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// All fact checks (F01–F34, FX, N01–N25, NC01–NC15, SC01–SC06, P01–P10).
/// Each method is named after its FactId and the FactId string inside matches exactly.
/// </summary>
public static class PhysicalFacts
{
    private const int M = 19;

    /// <summary>The 29 initialed suras.</summary>
    public static readonly int[] InitialedSuras =
        [2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,
         36,38,40,41,42,43,44,45,46,50,68];

    /// <summary>Sura numbers that have an unnumbered Bismillah (verse 0).</summary>
    private static readonly HashSet<int> SurasWithBismillah =
        [2,3,4,5,6,7,8,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,
         31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,
         57,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,
         83,84,85,86,87,88,89,90,91,92,93,94,95,96,97,98,99,100,101,102,103,104,105,106,
         107,108,109,110,111,112,113,114];

    /// <summary>Get only numbered verses (exclude verse 0 Bismillah) for a sura.</summary>
    private static IEnumerable<Verse> NumberedVerses(QuranText q, int sura)
        => q[sura].Where(v => v.Number > 0);

    /// <summary>Get the first numbered verse of a sura (handles verse-0 Bismillah).</summary>
    private static Verse FirstNumberedVerse(QuranText q, int sura)
        => q[sura].First(v => v.Number == 1);

    // -------------------------------------------------------------------------
    // Letter frequency helpers
    // -------------------------------------------------------------------------

    public static int LetterFreqInSura(QuranText q, int sura, char letter)
        => BookRules.LetterFreqInSura(q, sura, letter);

    public static int LetterFreqInSuras(QuranText q, IEnumerable<int> suras, char letter)
        => BookRules.LetterFreqInSuras(q, suras, letter);

    public static int LetterFreqAll(QuranText q, char letter)
        => BookRules.LetterFreqInSuras(q, Enumerable.Range(1, 114), letter);

    public static int WordFreq(QuranText q, string target)
        => q.AllVerses.Sum(v => BookRules.Words(v.Text).Count(w => w == target));

    /// <summary>Total count of word tokens that contain <paramref name="sub"/> as a substring.</summary>
    public static int WordFreqContains(QuranText q, string sub)
        => q.AllVerses.Sum(v => BookRules.Words(v.Text).Count(w => w.Contains(sub)));

    /// <summary>Exact count of a written token under the book normalisation (وما, ومن, وان, وهو, انزل and similar).</summary>
    private static int BookWordFreq(QuranText q, string form) => BookRules.ExactForm(q, form);

    // -------------------------------------------------------------------------
    // Run all checks
    // -------------------------------------------------------------------------

    /// <summary>Run all fact checks under the book method, including the hamza carrier rule.</summary>
    public static List<FactResult> CheckAll(QuranText q) =>
    [
        F01_BismillahLetterCount(q),
        F02_QuranSuraCount(q),
        F03_Sura96First5WordCount(q),
        F04_Sura96First19WordLetters(q),
        F05_Sura96VerseCount(q),
        F06_Sura96PositionFromEnd(q),
        F07_Sura96TotalLetters(q),
        F08_Sura110WordCount(q),
        F09_Sura110FirstVerseLetterCount(q),
        F10_WordIsmCount(q),
        F11_WordAllahCount(q),
        F12_AlRahmanCount(q),
        F13_AlRaheemCount(q),
        F14_Sura9MissingBismillah(q),
        F15_GapSura9toSura27(q),
        F16_TotalBismillahs(q),
        F17_Sura73First10WordCount(q),
        F18_Sura74v30NineteenWord(q),
        F19_Sura1Bismillah19Letters(q),
        F20_Sura96OpeningMultiplesOf19Sum(q),
        F21_Sura1BismillahWordCountsCorrespondToNamesOfGod(q),
        F22_AbjadWahid(q),
        F23a_QLetterSura42(q),
        F23b_QLetterSura50(q),
        F23c_QLetterTotal(q),
        F24_NLetterSura68(q),
        F25_SaadLetterTotal(q),
        F26_HaMimLetterTotal(q),
        F27_Investigate(q),
        F28_AynSinQafSura42(q),
        F29_ALMPerSura(q),
        F30_ALRPerSura(q),
        F31_ALMRSura13(q),
        F32_ALMSSSura7(q),
        F33_KHYASSura19(q),
        F34_THSMLetterTotal(q),
        FX08_Sura1BismillahWords(q),
        FX10_Sura96First9VersesConsistOf38Words(q),
        FX14_Sura1BismillahWords19Times(q),
        FX15_BismWordCountPlusLocations(q),
        N01_SumOf1to114(q),
        N02_Sura9TotalLetters(q),
        N03_Sura9MinusLastTwo(q),
        N04_Sura9LastTwoLetters(q),
        N05_Sura107TotalLetters(q),
        N06_AynQuran(q),
        N07_TaQuran(q),
        N08_AlefInitialedSuras(q),
        N09_SaadInitialedSuras(q),
        N10_AbjadAshr(q),
        N11_AbjadSab3a(q),
        N12_S6plusS109(q),
        N13_S7plusS108(q),
        N14_WordWama_Hatha(q),
        N15_WordWaman(q),
        N16_WordWaan(q),
        N17_RaLetterSura7(q),
        N18_YaLetterSura41(q),
        N19_WordShay(q),
        N20_AllahToSura9v127(q),
        N21_BismLocations(q),
        N22_Sura57DoubleDiv(q),
        N23_Sura87DualDiv(q),
        N24_WordWaHuwa(q),
        N25_WordAnzala(q),
        NC01_ChapterThenVerses(q),
        NC02_VersesThenChapterVcThenQuranVc(q),
        NC03_VersesThenChapterThenVcThenQuranVc(q),
        NC04_VcThenVersesThenChapterThenQuranVc(q),
        NC05_VersesThenVerseSum(q),
        NC06_VerseSumThenVerses(q),
        NC07_VersesThenVerseSumReverse(q),
        NC08_GlobalThenChapterThenVc(q),
        NC09_GlobalThenVcThenChapter(q),
        NC10_ChapterVerseSumsThenTotal(q),
        NC11_ChaptersVersesThenChapterThenVerseSum(q),
        NC12_ChaptersVersesVerseSumThenChapterThenVc(q),
        NC13_TotalVersesThenVcThenTotalVerses(q),
        NC14_TotalVersesChaptersThenVcsThenTotalVersesChapters(q),
        NC15_VersesThenChapterPlusVc(q),
        SC01_ChapterVersesWords_6348(q),
        SC02_EvenOddPairs_6348(q),
        SC03_EvenOddPairs_6236(q),
        SC04_AlFatiha_1729(q),
        SC05_Verse83v20(q),
        SC06_Verse10v38(q),
        P01_SurasWithVerse30(q),
        P02_WordYawm365(q),
        P03_WordAyyam30(q),
        P04_WordShahr12(q),
        P05_WordQulQalu(q),
        P06_ProofLettersSura98(q),
        P07_TaSymmetricSplit(q),
        P08_SurasWithVerse129Sum(q),
        P09_WordSalatCount(q),
        P10_SalatPositionSum(q),
        A1_Nine128_129AreInterpolations(q),
    ];

    // =========================================================================
    // KHALIFA FACTS F01–F34
    // =========================================================================

    public static FactResult F01_BismillahLetterCount(QuranText q)
    {
        int lc = BookRules.LetterCount(q[1][0].Text);
        return Make("F01", "Bismillah (1:1) consists of 19 Arabic letters",
            "19", lc, lc == 19,
            tier: FactTiers.AxiomDerived, layer: FactLayers.Textual);
    }

    public static FactResult F02_QuranSuraCount(QuranText q)
    {
        int sc = q.SuraCount;
        return Make("F02", "Quran sura count = 114 = 6×19",
            "114", sc, sc == 114,
            tier: FactTiers.AxiomDerived, layer: FactLayers.Structural);
    }

    public static FactResult F03_Sura96First5WordCount(QuranText q)
    {
        int wc = NumberedVerses(q, 96).Take(5).Sum(v => BookRules.Words(v.Text).Count);
        return Make("F03", "Sura 96 vv.1-5 word count = 19",
            "19", wc, wc == 19,
            notes: $"{wc} words; Khalifa=19; simple text splits 'مالم' → 'ما لم' in V5 (+1 word)",
            datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult F04_Sura96First19WordLetters(QuranText q)
    {
        // The method counts every word of 96:1–5 (App. 1), not only the first 19 words.
        var words = NumberedVerses(q, 96).Where(v => v.Number <= 5).SelectMany(v => BookRules.Words(v.Text)).ToList();
        int lc = words.Sum(w => BookRules.LetterCount(w));
        return Make("F04", "All words of Sura 96 vv.1–5 = 76 = 4×19 letters",
            "76", lc, lc == 76,
            notes: $"{words.Count} words, {lc} letters; App. 1 counts every word of vv.1–5",
            datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult F05_Sura96VerseCount(QuranText q)
    {
        int vc = q.NumberedCount(96);
        return Make("F05", "Sura 96 verse count = 19",
            "19", vc, vc == 19,
            tier: FactTiers.Independent, layer: FactLayers.Structural);
    }

    public static FactResult F06_Sura96PositionFromEnd(QuranText q)
    {
        int pos = 114 - 96 + 1;
        return Make("F06", "Sura 96 is the 19th sura from the end",
            "19", pos, pos == 19,
            tier: FactTiers.AxiomDerived, layer: FactLayers.Structural);
    }

    public static FactResult F07_Sura96TotalLetters(QuranText q)
    {
        // Numbered verses only: the verse-0 Bismillah is not part of Sura 96's count.
        int lc = NumberedVerses(q, 96).Sum(v => BookRules.LetterCount(v.Text));
        return Make("F07", "Sura 96 total letters = 304 = 16×19",
            "304", lc, lc == 304,
            notes: $"{lc} letters; App. 1 gives 304",
            datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Volume);
    }

    public static FactResult F08_Sura110WordCount(QuranText q)
    {
        // Numbered verses only — verse 0 Bismillah would add 4 words (23 instead of 19).
        int wc = NumberedVerses(q, 110).Sum(v => BookRules.Words(v.Text).Count);
        return Make("F08", "Sura 110 total word count = 19",
            "19", wc, wc == 19,
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult F09_Sura110FirstVerseLetterCount(QuranText q)
    {
        int lc = BookRules.LetterCount(FirstNumberedVerse(q, 110).Text);
        return Make("F09", "Sura 110 first verse letter count = 19",
            "19", lc, lc == 19,
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult F10_WordIsmCount(QuranText q)
    {
        // اسم (name) and its attached forms, بسم included. The suffixed اسمه (his name) is not counted.
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsIsm(x.Word));
        return Make("F10", "Word اسم (name) under the book word rule = 19",
            "19", cnt, cnt == 19,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult F11_WordAllahCount(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsGod(x.Word));
        return Make("F11", "Word الله (ALLAH), every form under the book word rule = 2698 = 142×19",
            "2698", cnt, cnt == 2698,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult F12_AlRahmanCount(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsRahman(x.Word));
        return Make("F12", "All رحمن nominal forms in Quran = 57 = 3×19",
            "57", cnt, cnt == 57,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult F13_AlRaheemCount(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsRaheem(x.Word));
        return Make("F13", "All رحيم-root forms in Quran = 114 = 6×19",
            "114", cnt, cnt == 114,
            notes: $"{cnt} tokens under the book word rule", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult F14_Sura9MissingBismillah(QuranText q)
    {
        // Structural: Sura 9 has no opening Bismillah; Sura 27:30 contains one
        bool sura9NoBism = !BookRules.Words(q[9][0].Text).Contains("بسم");
        bool sura27v30 = q.NumberedCount(27) >= 30 &&
                           BookRules.Words(q[27].First(v => v.Number == 30).Text).Contains("بسم");
        bool passes = sura9NoBism && sura27v30;
        return new FactResult("F14",
            "Sura 9 missing Bismillah; 27:30 has extra Bismillah",
            "true", passes.ToString().ToLower(), passes, null,
            $"Sura 9 no-bism={sura9NoBism}, 27:30 has-bism={sura27v30}", false,
            FactTiers.Independent, FactLayers.Structural);
    }

    public static FactResult F15_GapSura9toSura27(QuranText q)
    {
        int gap = 27 - 9 + 1;
        return Make("F15", "Gap from Sura 9 to Sura 27 (inclusive) = 19 chapters",
            "19", gap, gap == 19,
            tier: FactTiers.Independent, layer: FactLayers.Structural);
    }

    public static FactResult F16_TotalBismillahs(QuranText q)
    {
        // 113 opening + 1 in 27:30 = 114
        int opening = 113; // suras 1–114 except sura 9
        int extra = 1;   // 27:30
        int total = opening + extra;
        return Make("F16", "Total Bismillahs in Quran = 114 = 6×19",
            "114", total, total == 114,
            tier: FactTiers.AxiomDerived, layer: FactLayers.Structural);
    }

    public static FactResult F17_Sura73First10WordCount(QuranText q)
    {
        int wc = NumberedVerses(q, 73).Take(10).Sum(v => BookRules.Words(v.Text).Count);
        // Our text gives 58; Khalifa=57. 73:6 contains standalone هي which some editions omit.
        return Make("F17", "Sura 73 vv.1-10 word count = 57 = 3×19",
            "57", wc, wc == 57, datasetSensitive: true,
            notes: $"{wc} words; Khalifa=57; diff likely 73:6 standalone هي counting convention",
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult F18_Sura74v30NineteenWord(QuranText q)
    {
        // 74:30 should contain تسعة (nineteen). The book keeps ة as written, so the token is تسعة, not تسعت.
        var words = q.NumberedCount(74) >= 30 ? BookRules.Words(q[74].First(v => v.Number == 30).Text) : [];
        bool contains = words.Contains("تسعة");
        return new FactResult("F18",
            "Sura 74:30 contains the word 'nineteen' (تسعة عشر)",
            "true", contains.ToString().ToLower(), contains, null, "", false,
            FactTiers.Independent, FactLayers.Textual);
    }

    public static FactResult F19_Sura1Bismillah19Letters(QuranText q)
    {
        // Same as F01 — emphasises it is also the 5th revelation
        int lc = BookRules.LetterCount(q[1][0].Text);
        return new FactResult("F19",
            "Sura 1 Bismillah = 19 letters (also 5th revelation)",
            "19", lc.ToString(), lc == 19, lc % M, "", false,
            FactTiers.AxiomDerived, FactLayers.Textual);
    }

    public static FactResult F20_Sura96OpeningMultiplesOf19Sum(QuranText q)
    {
        // Khalifa's claim: F01 + F03 … F11 = 570 = 30×19, where each Fnn is itself a multiple of 19.
        // The sum is only meaningful if its components are; a component that fails (F03=20, F04=74,
        // F07=288) breaks the claim regardless of the total, so both conditions are reported.
        int f1  = BookRules.LetterCount(q[1][0].Text);                                                  // F01 Bismillah letters
        int f3  = NumberedVerses(q, 96).Take(5).Sum(v => BookRules.Words(v.Text).Count);                  // F03 S96 v1-5 words
        int f4  = NumberedVerses(q, 96).SelectMany(v => BookRules.Words(v.Text)).Take(19)
                      .Sum(w => BookRules.LetterCount(w));                       // F04 first 19 words letters
        int f5  = q.NumberedCount(96);                                                  // F05 S96 verse count
        int f6  = 114 - 96 + 1;                                                         // F06 S96 position from end
        int f7  = NumberedVerses(q, 96).Sum(v => BookRules.LetterCount(v.Text));                        // F07 S96 total letters
        int f8  = NumberedVerses(q, 110).Sum(v => BookRules.Words(v.Text).Count);                         // F08 S110 word count
        int f9  = BookRules.LetterCount(FirstNumberedVerse(q, 110).Text);                               // F09 S110 v1 letters
        int f10 = BookRules.WordsWithVerse(q).Count(x => BookRules.IsIsm(x.Word));                             // F10 اسم
        int f11 = BookRules.WordsWithVerse(q).Count(x => BookRules.IsGod(x.Word));

        int[] components = [f1, f3, f4, f5, f6, f7, f8, f9, f10, f11];
        int total = components.Sum();
        int failingComponents = components.Count(c => c % M != 0);
        bool passes = total == 570 && failingComponents == 0;

        // Not asserted. The definition is defective: it expects 570 from a sum whose F11 part is الله,
        // which the claim itself states as 2698. No sum containing 2698 can be 570, so the check cannot
        // pass for any consistent F11. The measured total is recorded for reference only.
        string notes =
            $"NOT ASSERTED — defective definition: F11 (الله) is stated as 2698, so a sum containing it cannot be 570. " +
            $"F01={f1} F03={f3} F04={f4} F05={f5} F06={f6} F07={f7} F08={f8} F09={f9} F10={f10} F11={f11} " +
            $"Measured total={total}; components not ÷19: {failingComponents}/10";
        return new FactResult("F20",
            "F01 + F03–F11 = 570 = 30×19, every component itself ÷19 (not asserted: defective)",
            "n/a", total.ToString(), passes, total % M, notes, true,
            FactTiers.Independent, FactLayers.Statistical, IsAssertion: false);
    }

    public static FactResult F21_Sura1BismillahWordCountsCorrespondToNamesOfGod(QuranText q)
    {
        // Each count is stated exactly in the claim (the earlier accepted ranges are not kept).
        int ismCount = BookRules.WordsWithVerse(q).Count(x => BookRules.IsIsm(x.Word));       // F10: expect 19
        int allahCount = BookRules.WordsWithVerse(q).Count(x => BookRules.IsGod(x.Word));     // F11: expect 2698
        int rahmanCount = BookRules.WordsWithVerse(q).Count(x => BookRules.IsRahman(x.Word)); // F12: expect 57
        int raheemCount = BookRules.WordsWithVerse(q).Count(x => BookRules.IsRaheem(x.Word)); // F13: expect 114
        bool allMatch = ismCount == 19 && allahCount == 2698 && rahmanCount == 57 && raheemCount == 114;
        string notes = $"اسم={ismCount}(exp=19) الله={allahCount}(exp=2698) الرحمن={rahmanCount}(exp=57) الرحيم={raheemCount}(exp=114)";
        return new FactResult("F21",
            "Bismillah word comprehensive counts: اسم=19, الله=2698, الرحمن=57, الرحيم=114",
            "true", allMatch.ToString().ToLower(), allMatch, null, notes, true,
            FactTiers.Independent, FactLayers.Semantic);
    }

    public static FactResult F22_AbjadWahid(QuranText q)
    {
        long av = BookRules.Jummal("واحد");
        return Make("F22", "ḥisāb al-jummal of واحد (ONE) = 19",
            "19", (int)av, av == 19,
            tier: FactTiers.Independent, layer: FactLayers.Abjad);
    }

    public static FactResult F23a_QLetterSura42(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSura(q, 42, 'ق');
        return Make("F23a", "Letter ق in Sura 42 = 57 = 3×19",
            "57", cnt, cnt == 57,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F23b_QLetterSura50(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSura(q, 50, 'ق');
        return Make("F23b", "Letter ق in Sura 50 = 57 = 3×19",
            "57", cnt, cnt == 57,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F23c_QLetterTotal(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSura(q, 42, 'ق') + BookRules.LetterFreqInSura(q, 50, 'ق');
        return Make("F23c", "Total ق in Suras 42+50 = 114 = 6×19",
            "114", cnt, cnt == 114,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F24_NLetterSura68(QuranText q)
    {
        // The initial of sura 68 is one ن under the book method. App. 1 reads it as two, which gives one more.
        int cnt = BookRules.LetterFreqInSura(q, 68, 'ن');
        return Make("F24", "Letter ن in Sura 68 = 133 (App. 1; initial counted as one ن)",
            "133", cnt, cnt == 133,
            notes: $"{cnt}; counting the initial as two ن gives {cnt + 1}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F25_SaadLetterTotal(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSuras(q, [7, 19, 38], 'ص');
        return Make("F25", "Letter ص in Suras 7+19+38 = 152 = 8×19",
            "152", cnt, cnt == 152, datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F26_HaMimLetterTotal(QuranText q)
    {
        // ح+م in the 7 Ha-Mim suras: 40,41,42,43,44,45,46
        // The 6348-verse edition already stores each sura's opening Bismillah as verse 0,
        // so summing q[sura] includes it automatically — adding it again double-counts.
        int[] suras = [40, 41, 42, 43, 44, 45, 46];
        int ha = BookRules.LetterFreqInSuras(q, suras, 'ح');
        int mim = BookRules.LetterFreqInSuras(q, suras, 'م');
        int cnt = ha + mim;
        return Make("F26", "ح+م in Suras 40–46 (incl. Bismillah) = 2147 = 113×19",
            "2147", cnt, cnt == 2147,
            notes: $"ح={ha} م={mim} total={cnt} (Bismillah included via verse 0)",
            datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F27_Investigate(QuranText q)
    {
        // Investigative probe between F26/F28: ع+س+ق in Sura 42. F28 asserts the same total
        // against 209; this probe records the value and reports the remainder without
        // asserting, so it is excluded from the pass/fail tally (see FactResult.IsAssertion).
        int ayn = BookRules.LetterFreqInSura(q, 42, 'ع');
        int sin = BookRules.LetterFreqInSura(q, 42, 'س');
        int qaf = BookRules.LetterFreqInSura(q, 42, 'ق');
        int total = ayn + sin + qaf;
        return new FactResult("F27",
            "PROBE (no assertion): ع+س+ق in Sura 42 — recorded for F28",
            "n/a", total.ToString(), true, total % M,
            $"ع={ayn} س={sin} ق={qaf} total={total} rem={total % M}", true,
            FactTiers.Independent, FactLayers.LetterFrequency, IsAssertion: false);
    }

    public static FactResult F28_AynSinQafSura42(QuranText q)
    {
        int ayn = BookRules.LetterFreqInSura(q, 42, 'ع');
        int sin = BookRules.LetterFreqInSura(q, 42, 'س');
        int qaf = BookRules.LetterFreqInSura(q, 42, 'ق');
        int cnt = ayn + sin + qaf;
        return Make("F28", "ع+س+ق in Sura 42 = 209 = 11×19",
            "209", cnt, cnt == 209, datasetSensitive: true,
            notes: $"ع={ayn} س={sin} ق={qaf}",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F29_ALMPerSura(QuranText q)
    {
        // ALM suras: 2,3,29,30,31,32 — each total of ا+ل+م divisible by 19
        int[] suras = [2, 3, 29, 30, 31, 32];
        var totals = suras.Select(s =>
        {
            int a = BookRules.LetterFreqInSura(q, s, 'ا');
            int l = BookRules.LetterFreqInSura(q, s, 'ل');
            int m = BookRules.LetterFreqInSura(q, s, 'م');
            return (s, total: a + l + m);
        }).ToList();
        bool passes = totals.All(t => t.total % M == 0);
        string notes = string.Join("; ", totals.Select(t => $"S{t.s}={t.total}(rem {t.total % M})"));
        return new FactResult("F29",
            "ALM (ا+ل+م) in each of Suras 2,3,29,30,31,32 divisible by 19",
            "all÷19", passes ? "all÷19" : "FAIL",
            passes, null, notes, true,
            FactTiers.Independent, FactLayers.LetterFrequency);
    }

    public static FactResult F30_ALRPerSura(QuranText q)
    {
        // ALR suras: 10,11,12,14,15
        int[] suras = [10, 11, 12, 14, 15];
        var totals = suras.Select(s =>
        {
            int a = BookRules.LetterFreqInSura(q, s, 'ا');
            int l = BookRules.LetterFreqInSura(q, s, 'ل');
            int r = BookRules.LetterFreqInSura(q, s, 'ر');
            return (s, total: a + l + r);
        }).ToList();
        bool passes = totals.All(t => t.total % M == 0);
        string notes = string.Join("; ", totals.Select(t => $"S{t.s}={t.total}(rem {t.total % M})"));
        return new FactResult("F30",
            "ALR (ا+ل+ر) in each of Suras 10,11,12,14,15 divisible by 19",
            "all÷19", passes ? "all÷19" : "FAIL",
            passes, null, notes, true,
            FactTiers.Independent, FactLayers.LetterFrequency);
    }

    public static FactResult F31_ALMRSura13(QuranText q)
    {
        int a = BookRules.LetterFreqInSura(q, 13, 'ا');
        int l = BookRules.LetterFreqInSura(q, 13, 'ل');
        int m = BookRules.LetterFreqInSura(q, 13, 'م');
        int r = BookRules.LetterFreqInSura(q, 13, 'ر');
        int cnt = a + l + m + r;
        return Make("F31", "ALMR (ا+ل+م+ر) in Sura 13 = 1482 = 78×19",
            "1482", cnt, cnt == 1482, datasetSensitive: true,
            notes: $"ا={a} ل={l} م={m} ر={r}",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F32_ALMSSSura7(QuranText q)
    {
        int a = BookRules.LetterFreqInSura(q, 7, 'ا');
        int l = BookRules.LetterFreqInSura(q, 7, 'ل');
        int m = BookRules.LetterFreqInSura(q, 7, 'م');
        int ss = BookRules.LetterFreqInSura(q, 7, 'ص');
        int cnt = a + l + m + ss;
        return Make("F32", "ALMSS (ا+ل+م+ص) in Sura 7 = 5320 = 280×19",
            "5320", cnt, cnt == 5320, datasetSensitive: true,
            notes: $"ا={a} ل={l} م={m} ص={ss}",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F33_KHYASSura19(QuranText q)
    {
        int k = BookRules.LetterFreqInSura(q, 19, 'ك');
        int h = BookRules.LetterFreqInSura(q, 19, 'ه');
        int y = BookRules.LetterFreqInSura(q, 19, 'ي');
        int a = BookRules.LetterFreqInSura(q, 19, 'ع');
        int ss = BookRules.LetterFreqInSura(q, 19, 'ص');
        int cnt = k + h + y + a + ss;
        return Make("F33", "ك+ه+ي+ع+ص in Sura 19 = 798 = 42×19",
            "798", cnt, cnt == 798, datasetSensitive: true,
            notes: $"ك={k} ه={h} ي={y} ع={a} ص={ss}",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult F34_THSMLetterTotal(QuranText q)
    {
        // Table 6 of App. 1: ه in 19, 20; ط in 20, 26, 27, 28; س in 26, 27, 28; م in 26, 28. Under the book ة is not ه.
        int heh = BookRules.LetterFreqInSuras(q, [19, 20], 'ه');
        int ta = BookRules.LetterFreqInSuras(q, [20, 26, 27, 28], 'ط');
        int sin = BookRules.LetterFreqInSuras(q, [26, 27, 28], 'س');
        int mim = BookRules.LetterFreqInSuras(q, [26, 28], 'م');
        int cnt = heh + ta + sin + mim;
        return Make("F34", "ه (19, 20) + ط (20, 26, 27, 28) + س (26, 27, 28) + م (26, 28) = 1767 = 93×19",
            "1767", cnt, cnt == 1767, datasetSensitive: true,
            notes: $"ه={heh} ط={ta} س={sin} م={mim} total={cnt}; Table 6 of App. 1",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    // =========================================================================
    // EXTRA FACTS FX08, FX10, FX14, FX15
    // =========================================================================

    public static FactResult FX08_Sura1BismillahWords(QuranText q)
    {
        var words = BookRules.Words(q[1][0].Text);
        bool isExpectedOpening =
            words.Count == 4 &&
            words[0] == "بسم" &&
            words[1] == "الله" &&
            words[2] == "الرحمن" &&
            words[3] == "الرحيم";

        return new FactResult("FX08",
            "Sura 1 Bismillah matches the expected opening words",
            "true", isExpectedOpening.ToString().ToLower(), isExpectedOpening, null,
            $"Words: {string.Join(", ", words)}", false,
            FactTiers.Independent, FactLayers.Structural);
    }

    public static FactResult FX10_Sura96First9VersesConsistOf38Words(QuranText q)
    {
        int wc = NumberedVerses(q, 96).Take(9).Sum(v => BookRules.Words(v.Text).Count);
        // Khalifa=38 (2×19); our Hafs text gives 33 — text-edition word boundary difference
        return Make("FX10", "First 9 verses of Sura 96 consist of 38 words",
            "38", wc, wc == 38, datasetSensitive: true,
            notes: $"{wc} words; Khalifa=38",
            tier: FactTiers.Independent, layer: FactLayers.Textual);
    }

    public static FactResult FX14_Sura1BismillahWords19Times(QuranText q)
    {
        var words = BookRules.Words(q[1][0].Text);
        var freqs = words.Select(w => BookWordFreq(q, w)).ToList();
        bool allMultipleOf19 = freqs.All(f => f % M == 0);
        string notes = string.Join("; ", words.Zip(freqs, (w, f) => $"{w}={f}"));
        return new FactResult("FX14",
            "Each word in Sura 1 Bismillah appears a multiple of 19 times in the Quran",
            "true", allMultipleOf19.ToString().ToLower(), allMultipleOf19, null, notes, true,
            FactTiers.Independent, FactLayers.Semantic);
    }

    public static FactResult FX15_BismWordCountPlusLocations(QuranText q)
    {
        // بسم occurs 3 times in numbered verses: 1:1, 11:41, 27:30. count(3) + sum(sura+verse)(111) = 114 = 6×19
        var locs = q.AllVerses
            .Where(v => v.Number > 0 && BookRules.Words(v.Text).Contains("بسم"))
            .Select(v => (v.Sura, v.Number))
            .ToList();
        int locSum = locs.Sum(l => l.Sura + l.Number);
        int total = locs.Count + locSum;
        bool passes = total == 114 && locs.Count == 3;
        string notes = $"Count={locs.Count} LocSum={locSum} Total={total} " +
                       string.Join("; ", locs.Select(l => $"{l.Sura}:{l.Number}"));
        return new FactResult("FX15",
            "بسم (3 occurrences): count + sum(sura+verse) = 3+111 = 114 = 6×19",
            "114",
            $"count={locs.Count} locSum={locSum} total={total}",
            passes, total % M, notes, false,
            FactTiers.Independent, FactLayers.Semantic);
    }

    // =========================================================================
    // NOVEL FINDINGS N01–N25
    // =========================================================================

    public static FactResult N01_SumOf1to114(QuranText q)
    {
        int sum = Enumerable.Range(1, 114).Sum();
        return Make("N01", "Sum 1+2+…+114 = 6555 = 345×19",
            "6555", sum, sum == 6555,
            tier: FactTiers.AxiomDerived, layer: FactLayers.Structural);
    }

    public static FactResult N02_Sura9TotalLetters(QuranText q)
    {
        int lc = q[9].Sum(v => BookRules.LetterCount(v.Text));
        return Make("N02", "Sura 9 total letters = 11115 = 585×19",
            "11115", lc, lc == 11115, datasetSensitive: true,
            notes: $"{lc} letters; Khalifa=11115",
            tier: FactTiers.Independent, layer: FactLayers.Volume);
    }

    /// <summary>
    /// Sura 9 without verses 128 and 129, selected by verse number. Taking all but the last two
    /// positions would drop 9:126–127 instead once 9:128–129 are absent (versions C and D).
    /// </summary>
    public static FactResult N03_Sura9MinusLastTwo(QuranText q)
    {
        int lc = NumberedVerses(q, 9)
            .Where(v => v.Number is not (128 or 129))
            .Sum(v => BookRules.LetterCount(v.Text));
        return Make("N03", "Sura 9 minus v128-129 letters = 11001 = 579×19",
            "11001", lc, lc == 11001, datasetSensitive: true,
            notes: $"{lc} letters; Khalifa=11001",
            tier: FactTiers.Independent, layer: FactLayers.Volume);
    }

    /// <summary>
    /// Letters in 9:128 and 9:129, selected by verse number. Absent in versions C and D, where the
    /// matrix reports the claim as not applicable; the zero here is not a measurement.
    /// </summary>
    public static FactResult N04_Sura9LastTwoLetters(QuranText q)
    {
        int lc = NumberedVerses(q, 9)
            .Where(v => v.Number is 128 or 129)
            .Sum(v => BookRules.LetterCount(v.Text));
        return Make("N04", "Sura 9 v128+v129 letter count = 114 = 6×19",
            "114", lc, lc == 114,
            tier: FactTiers.Independent, layer: FactLayers.Volume);
    }

    public static FactResult N05_Sura107TotalLetters(QuranText q)
    {
        // Numbered verses only — verse 0 Bismillah would add 19 letters (133 instead of 114).
        int lc = NumberedVerses(q, 107).Sum(v => BookRules.LetterCount(v.Text));
        return Make("N05", "Sura 107 total letters = 114 = 6×19",
            "114", lc, lc == 114,
            tier: FactTiers.Independent, layer: FactLayers.Volume);
    }

    public static FactResult N06_AynQuran(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSuras(q, Enumerable.Range(1, 114), 'ع');
        return Make("N06", "Letter ع (ayin) in full Quran = 9405 = 495×19",
            "9405", cnt, cnt == 9405,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.CorpusFrequency);
    }

    public static FactResult N07_TaQuran(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSuras(q, Enumerable.Range(1, 114), 'ط');
        return Make("N07", "Letter ط (ta) in full Quran = 1273 = 67×19",
            "1273", cnt, cnt == 1273,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.CorpusFrequency);
    }

    public static FactResult N08_AlefInitialedSuras(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSuras(q, InitialedSuras, 'ا');
        // The claim is the published figure 28063. Divisibility by 19 does not establish it: about one
        // arbitrary count in 19 is a multiple of 19, and 29355 is one of them. It is recorded in the notes only.
        bool holds = cnt == 28063;
        return Make("N08", "Letter ا (alef) in 29 initialed suras = 28063 = 1477×19",
            "28063", cnt, holds,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}; holds only at the published 28063",
            datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult N09_SaadInitialedSuras(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSuras(q, InitialedSuras, 'ص');
        return Make("N09", "Letter ص (saad) in 29 initialed suras = 988 = 52×19",
            "988", cnt, cnt == 988,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult N10_AbjadAshr(QuranText q)
    {
        long av = BookRules.Jummal("عشر");
        return Make("N10", "ḥisāb al-jummal of عشر (TEN) = 570 = 30×19",
            "570", (int)av, av == 570,
            tier: FactTiers.Independent, layer: FactLayers.Abjad);
    }

    public static FactResult N11_AbjadSab3a(QuranText q)
    {
        long av = BookRules.Jummal("سبعة");
        return Make("N11", "ḥisāb al-jummal of سبعة (SEVEN) = 532 = 28×19",
            "532", (int)av, av == 532,
            tier: FactTiers.Independent, layer: FactLayers.Abjad);
    }

    public static FactResult N12_S6plusS109(QuranText q)
    {
        int vc = q.NumberedCount(6) + q.NumberedCount(109);
        int lc = q[6].Sum(v => BookRules.LetterCount(v.Text)) + q[109].Sum(v => BookRules.LetterCount(v.Text));
        bool passes = vc == 171 && lc == 12825;
        return new FactResult("N12",
            "S6+S109: verse sum = 171 = 9×19 AND letter sum = 12825 = 675×19",
            "171 & 12825",
            $"vc={vc} lc={lc}",
            passes, null,
            $"vc rem {vc % M}, lc rem {lc % M}", true,
            FactTiers.Independent, FactLayers.Volume);
    }

    public static FactResult N13_S7plusS108(QuranText q)
    {
        int vc = q.NumberedCount(7) + q.NumberedCount(108);
        int lc = q[7].Sum(v => BookRules.LetterCount(v.Text)) + q[108].Sum(v => BookRules.LetterCount(v.Text));
        bool passes = vc == 209 && lc == 14478;
        return new FactResult("N13",
            "S7+S108: verse sum = 209 = 11×19 AND letter sum = 14478 = 762×19",
            "209 & 14478",
            $"vc={vc} lc={lc}",
            passes, null,
            $"vc rem {vc % M}, lc rem {lc % M}; Khalifa lc=14478", true,
            FactTiers.Independent, FactLayers.Volume);
    }

    public static FactResult N14_WordWama_Hatha(QuranText q)
    {
        int wama = BookWordFreq(q, "وما");
        int hatha = BookWordFreq(q, "هذا");
        bool passes = wama == 646 && hatha == 190;
        return new FactResult("N14",
            "وما = 646 = 34×19 occurrences; هذا = 190 = 10×19",
            "646 & 190",
            $"وما={wama} هذا={hatha}",
            passes, null,
            $"وما rem {wama % M}, هذا rem {hatha % M}", true,
            FactTiers.Independent, FactLayers.Semantic);
    }

    public static FactResult N15_WordWaman(QuranText q)
    {
        int cnt = BookWordFreq(q, "ومن");
        return Make("N15", "ومن (and whoever/from) = 342 = 18×19",
            "342", cnt, cnt == 342,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult N16_WordWaan(QuranText q)
    {
        int cnt = BookWordFreq(q, "وان");
        return Make("N16", "وان (and if/that) = 323 = 17×19",
            "323", cnt, cnt == 323, datasetSensitive: true,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}; Khalifa=323",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult N17_RaLetterSura7(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSura(q, 7, 'ر');
        // ر in Sura 7 = 532 = 28×19; 532 is also ḥisāb al-jummal(سبعة = SEVEN) from N11
        return Make("N17", "Letter ر in Sura 7 = 532 = 28×19 (= ḥisāb al-jummal of سبعة)",
            "532", cnt, cnt == 532,
            notes: $"ر={cnt}; ḥisāb al-jummal(سبعة)=532",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult N18_YaLetterSura41(QuranText q)
    {
        int cnt = BookRules.LetterFreqInSura(q, 41, 'ي');
        return Make("N18", "Letter ي in Sura 41 = 285 = 15×19",
            "285", cnt, cnt == 285,
            notes: $"ي={cnt}",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult N19_WordShay(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsShay(x.Word));
        return Make("N19", "Word شيء (thing/anything) = 190 = 10×19",
            "190", cnt, cnt == 190,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult N20_AllahToSura9v127(QuranText q)
    {
        // God, every form under the book word rule, in Suras 1–8 and Sura 9 verses 1–127 (before 9:128–129).
        int cnt = q.AllVerses
            .Where(v => v.Sura < 9 || (v.Sura == 9 && v.Number <= 127))
            .Sum(v => BookRules.Words(v.Text).Count(BookRules.IsGod));
        return Make("N20", "الله in Suras 1–9:127 = 1273 = 67×19 (false-verse proof)",
            "1273", cnt, cnt == 1273,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult N21_BismLocations(QuranText q)
    {
        // "بسم" appears exactly 3 times in numbered verses (1:1, 11:41, 27:30)
        // Sum of all sura + verse numbers = 1+1+11+41+27+30 = 111; add count 3 → 114 = 6×19
        var locs = q.AllVerses
            .Where(v => v.Number > 0 && BookRules.Words(v.Text).Contains("بسم"))
            .Select(v => (v.Sura, v.Number))
            .ToList();
        int locSum = locs.Sum(l => l.Sura + l.Number);
        int total = locs.Count + locSum;
        bool passes = total == 114 && locs.Count == 3;
        return new FactResult("N21",
            "بسم (3 occurrences): count + sura/verse sum = 3+111 = 114 = 6×19",
            "114", $"count={locs.Count} locSum={locSum} total={total}",
            passes, total % M,
            string.Join("; ", locs.Select(l => $"{l.Sura}:{l.Number}")), false,
            FactTiers.Independent, FactLayers.Semantic);
    }

    public static FactResult N22_Sura57DoubleDiv(QuranText q)
    {
        // Sura 57 = Al-Hadid (Iron). Sura number 57 = 3×19. Total ḥisāb al-jummal also ÷ 19.
        // Numbered verses only: the verse-0 Bismillah would add 786 to the total.
        long av = BookRules.JummalInSura(q, 57);
        bool passes = 57 % M == 0 && av % M == 0;
        return new FactResult("N22",
            "Sura 57 (Al-Hadid): sura# 57=3×19 AND total ḥisāb al-jummal ÷ 19",
            "both÷19", $"sura=57 av={av}",
            passes, CountingRules.Remainder(av),
            $"av={av} av%19={av % M}; carrier rule applied (ؤ=6, ئ=10, ء=0)", true,
            FactTiers.Independent, FactLayers.Abjad);
    }

    public static FactResult N23_Sura87DualDiv(QuranText q)
    {
        // Sura 87 = Al-Ala. Verse count = 19. Total ḥisāb al-jummal ÷ 19.
        // Numbered verses only: the verse-0 Bismillah would add 786 to the total.
        int vc = q.NumberedCount(87);
        long av = BookRules.JummalInSura(q, 87);
        bool passes = vc == 19 && av == 26296;
        return new FactResult("N23",
            "Sura 87: verse count = 19 AND total ḥisāb al-jummal = 26296 = 1384×19",
            "vc=19 & av÷19", $"vc={vc} av={av}",
            passes, CountingRules.Remainder(av),
            $"av={av} av%19={av % M}; Khalifa av=26296; carrier rule applied (ؤ=6, ئ=10, ء=0)", true,
            FactTiers.Independent, FactLayers.Abjad);
    }

    public static FactResult N24_WordWaHuwa(QuranText q)
    {
        int cnt = BookWordFreq(q, "وهو");
        return Make("N24", "وهو (and he/it is) = 171 = 9×19",
            "171", cnt, cnt == 171,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult N25_WordAnzala(QuranText q)
    {
        int cnt = BookWordFreq(q, "انزل");
        return Make("N25", "انزل (sent down/revealed) = 95 = 5×19",
            "95", cnt, cnt == 95,
            notes: $"{cnt} ÷ 19 = {cnt / M} rem {cnt % M}",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    // =========================================================================
    // NUMERICAL COMBINATIONS NC01–NC15
    // =========================================================================

    public static FactResult NC01_ChapterThenVerses(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            sb.Append(vc);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
        }
        return MakeBig("NC01",
            "Concatenate: (chapter verse-count, then each verse-number), for all chapters",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC02_VersesThenChapterVcThenQuranVc(QuranText q)
    {
        var sb = new StringBuilder();
        int totalVerses = q.NumberedVerseCount;
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(vc);
        }
        sb.Append(totalVerses);
        return MakeBig("NC02",
            "Concatenate: (verse-numbers, chapter-verse-count), for all chapters, then total-Quran-verses",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC03_VersesThenChapterThenVcThenQuranVc(QuranText q)
    {
        var sb = new StringBuilder();
        int totalVerses = q.NumberedVerseCount;
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(s);
            sb.Append(vc);
        }
        sb.Append(totalVerses);
        return MakeBig("NC03",
            "Concatenate: (verse-numbers, chapter, chapter-verse-count), for all chapters, then total-Quran-verses",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC04_VcThenVersesThenChapterThenQuranVc(QuranText q)
    {
        var sb = new StringBuilder();
        int totalVerses = q.NumberedVerseCount;
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            sb.Append(vc);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(s);
        }
        sb.Append(totalVerses);
        return MakeBig("NC04",
            "Concatenate: (chapter-verse-count, verse-numbers, chapter), for all chapters, then total-Quran-verses",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC05_VersesThenVerseSum(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(VerseSum(vc));
        }
        return MakeBig("NC05",
            "Concatenate: (verse-numbers, sum-of-verse-numbers), for all chapters",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC06_VerseSumThenVerses(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            sb.Append(VerseSum(vc));
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
        }
        return MakeBig("NC06",
            "Concatenate: (sum-of-verse-numbers, verse-numbers), for all chapters",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC07_VersesThenVerseSumReverse(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 114; s >= 1; s--)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(VerseSum(vc));
        }
        return MakeBig("NC07",
            "Same as NC05 but reverse order of chapters (114→1)",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC08_GlobalThenChapterThenVc(QuranText q)
    {
        long totalVerseSum = TotalVerseSum(q);
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(totalVerseSum);
        sb.Append(totalVerses);
        sb.Append(114);
        for (int s = 1; s <= 114; s++)
        {
            sb.Append(s);
            sb.Append(q.NumberedCount(s));
        }
        return MakeBig("NC08",
            "Concatenate: total-verse-sum, total-verses, total-chapters, then (chapter, chapter-verse-count) per chapter",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC09_GlobalThenVcThenChapter(QuranText q)
    {
        long totalVerseSum = TotalVerseSum(q);
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(totalVerseSum);
        sb.Append(totalVerses);
        sb.Append(114);
        for (int s = 1; s <= 114; s++)
        {
            sb.Append(q.NumberedCount(s));
            sb.Append(s);
        }
        return MakeBig("NC09",
            "Concatenate: total-verse-sum, total-verses, total-chapters, then (chapter-verse-count, chapter) per chapter",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC10_ChapterVerseSumsThenTotal(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
            sb.Append(VerseSum(q.NumberedCount(s)));
        sb.Append(TotalVerseSum(q));
        return MakeBig("NC10",
            "Concatenate: sum-of-verse-numbers for each chapter, then total-sum-of-verse-numbers",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC11_ChaptersVersesThenChapterThenVerseSum(QuranText q)
    {
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(114);
        sb.Append(totalVerses);
        for (int s = 1; s <= 114; s++)
        {
            sb.Append(s);
            sb.Append(VerseSum(q.NumberedCount(s)));
        }
        return MakeBig("NC11",
            "Concatenate: total-chapters, total-verses, then (chapter, sum-of-verse-numbers) per chapter",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC12_ChaptersVersesVerseSumThenChapterThenVc(QuranText q)
    {
        long totalVerseSum = TotalVerseSum(q);
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(114);
        sb.Append(totalVerses);
        sb.Append(totalVerseSum);
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            sb.Append(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
        }
        return MakeBig("NC12",
            "Concatenate: total-chapters, total-verses, total-verse-sum, then (chapter, verse-numbers) per chapter",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC13_TotalVersesThenVcThenTotalVerses(QuranText q)
    {
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(totalVerses);
        for (int s = 1; s <= 114; s++)
            sb.Append(q.NumberedCount(s));
        sb.Append(totalVerses);
        return MakeBig("NC13",
            "Concatenate: total-verses, then (chapter-verse-count) for all chapters, then total-verses",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC14_TotalVersesChaptersThenVcsThenTotalVersesChapters(QuranText q)
    {
        int totalVerses = q.NumberedVerseCount;
        var sb = new StringBuilder();
        sb.Append(totalVerses);
        sb.Append(114);
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
        }
        sb.Append(totalVerses);
        sb.Append(114);
        return MakeBig("NC14",
            "Concatenate: total-verses, total-chapters, (verse-numbers for all chapters), total-verses, total-chapters",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult NC15_VersesThenChapterPlusVc(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            for (int v = 1; v <= vc; v++)
                sb.Append(v);
            sb.Append(s + vc);
        }
        return MakeBig("NC15",
            "Concatenate: (verse-numbers, SUM(chapter + chapter-verse-count)), for all chapters",
            BigInteger.Parse(sb.ToString()));
    }

    // =========================================================================
    // SITE CODE-19 SC01–SC06 (quran2019.github.io/ReproducibleMiracle)
    // =========================================================================

    public static FactResult SC01_ChapterVersesWords_6348(QuranText q)
    {
        var sb = new StringBuilder();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q[s].Count;          // includes verse-0 Bismillah
            int wc = q[s].Sum(v => BookRules.Words(v.Text).Count);
            sb.Append(s);
            sb.Append(vc);
            sb.Append(wc);
        }
        return MakeBig("SC01",
            "Site 4.1.2.3: [chapter|verses|words] per chapter, 6348-verse text",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult SC02_EvenOddPairs_6348(QuranText q)
    {
        var evenChapters = new List<string>();
        var oddChapters = new List<string>();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q[s].Count;
            int wc = q[s].Sum(v => BookRules.Words(v.Text).Count);
            string data = $"{s}{vc}{wc}";
            if (s % 2 == 0) evenChapters.Add(data);
            else oddChapters.Add(data);
        }
        var sb = new StringBuilder();
        for (int i = 0; i < 57; i++)
            sb.Append(evenChapters[i]).Append(oddChapters[i]);
        return MakeBig("SC02",
            "Site 4.1.2.4: Even/Odd paired [chapter|verses|words], 6348-verse text",
            BigInteger.Parse(sb.ToString()));
    }

    public static FactResult SC03_EvenOddPairs_6236(QuranText q)
    {
        var evenChapters = new List<string>();
        var oddChapters = new List<string>();
        for (int s = 1; s <= 114; s++)
        {
            int vc = q.NumberedCount(s);
            int wc = NumberedVerses(q, s).Sum(v => BookRules.Words(v.Text).Count);
            string data = $"{s}{vc}{wc}";
            if (s % 2 == 0) evenChapters.Add(data);
            else oddChapters.Add(data);
        }
        var sb = new StringBuilder();
        for (int i = 0; i < 57; i++)
            sb.Append(evenChapters[i]).Append(oddChapters[i]);
        var number = BigInteger.Parse(sb.ToString());
        int rem19 = (int)(number % 19);
        int rem361 = (int)(number % 361);
        return new FactResult("SC03",
            "Site 4.1.2.4.1: Even/Odd paired [chapter|verses|words], 6236-verse text",
            "≡ 0 (mod 19) and ≡ 0 (mod 361)",
            $"rem 19={rem19}, rem 361={rem361}",
            rem19 == 0 && rem361 == 0,
            rem19,
            $"mod 19={rem19}, mod 361={rem361}",
            false, FactTiers.Independent, FactLayers.Structural);
    }

    public static FactResult SC04_AlFatiha_1729(QuranText q)
    {
        int vc = q.NumberedCount(1);  // 7 numbered verses
        int wc = NumberedVerses(q, 1).Sum(v => BookRules.Words(v.Text).Count);  // 29 words
        int num = int.Parse($"1{vc}{wc}");
        return Make("SC04",
            "Site Ch4: Al-Fatiha 1|7|29 = 1729 = 91×19",
            "1729", num, num == 1729,
            notes: $"1|{vc}|{wc} = {num}, {num}/19 = {num/19}, digit sum = {1+7+2+9}",
            tier: FactTiers.Independent, layer: FactLayers.Structural);
    }

    public static FactResult SC05_Verse83v20(QuranText q)
    {
        var verse = q[83].First(v => v.Number == 20);
        int wc = BookRules.Words(verse.Text).Count;
        int lc = BookRules.LetterCount(verse.Text);
        var num = BigInteger.Parse($"83{20}{wc}{lc}");
        int rem = (int)(num % 19);
        return new FactResult("SC05",
            "Site Ch4: Verse 83:20: 83|20|words|letters = 8320(wc)(lc) ÷ 19",
            "≡ 0 (mod 19)", $"rem {rem}", rem == 0, rem,
            $"83|20|{wc}|{lc} = {num}, {num}/19 = {num/19}",
            false, FactTiers.Independent, FactLayers.Structural);
    }

    public static FactResult SC06_Verse10v38(QuranText q)
    {
        var verse = q[10].First(v => v.Number == 38);
        int wc = BookRules.Words(verse.Text).Count;
        int num = int.Parse($"10{38}{wc}");
        int rem = num % 19;
        bool passes = rem == 0;
        string notes = $"10|38|{wc} = {num}";
        if (passes)
        {
            var quotient = num / 19;
            int qDigitSum = quotient.ToString().Sum(c => c - '0');
            passes = qDigitSum == 19;
            notes += $", quotient={quotient}, digit-sum={qDigitSum}";
        }
        return new FactResult("SC06",
            "Site Ch4: Verse 10:38: 10|38|words ÷ 19, quotient digit-sum = 19",
            "≡ 0 (mod 19) & quotient digit-sum=19",
            passes ? "pass" : $"rem {rem}",
            passes, rem, notes,
            false, FactTiers.Independent, FactLayers.Structural);
    }

    // =========================================================================
    // PDF FACTS  P01–P10
    // =========================================================================

    public static FactResult P01_SurasWithVerse30(QuranText q)
    {
        int cnt = q.SuraNumbers.Count(s => q.NumberedCount(s) >= 30);
        return Make("P01", "67 suras in the Quran contain a verse numbered 30",
            "67", cnt, cnt == 67, datasetSensitive: true,
            notes: $"{cnt} suras with ≥30 verses; Khalifa=67",
            tier: FactTiers.Independent, layer: FactLayers.Structural);
    }

    public static FactResult P02_WordYawm365(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsYawm(x.Word));
        return Make("P02", "Word يوم (day) all forms = 365 = days in solar year",
            "365", cnt, cnt == 365, datasetSensitive: true,
            notes: $"{cnt} day forms; believe-verbs excluded (see CountingRules.IsYawmToken)",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult P03_WordAyyam30(QuranText q)
    {
        // أيام normalises (أ→ا) to ايام
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsAyyam(x.Word));
        return Make("P03", "Word أيام (days) all forms = 30 = days in lunar month",
            "30", cnt, cnt == 30, datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult P04_WordShahr12(QuranText q)
    {
        // Exclude plural أشهر (normalises to اشهر) and dual شهرين — only singular شهر forms.
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsShahr(x.Word));
        return Make("P04", "Word شهر (month) all forms = 12 = months in year",
            "12", cnt, cnt == 12, datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult P05_WordQulQalu(QuranText q)
    {
        // A verb form counts under the same particles: قل and قالوا, each with و ف ب ك ل prefixes.
        int qul = BookRules.WordsWithVerse(q).Count(x => BookRules.IsQul(x.Word));
        int qalu = BookRules.WordsWithVerse(q).Count(x => BookRules.IsQalu(x.Word));
        bool passes = qul == 332 && qalu == 332;
        return new FactResult("P05",
            "Word قل (say!) = 332 AND قالوا all prefix-forms = 332 — equal quotation counts",
            "332 & 332", $"قل={qul} قالوا={qalu}", passes, null,
            $"قل={qul} قالوا(all forms)={qalu}", true,
            FactTiers.Independent, FactLayers.Semantic);
    }

    public static FactResult P06_ProofLettersSura98(QuranText q)
    {
        // Sura 98 = Al-Bayyinah (The Proof). Its name letters ب+ي+ن+ه = 114 = 6×19.
        // Under the book method ة is not ه, so the closed form is not counted. Counting it as ه does not reach 114 either;
        // that reading is shown in the notes.
        int ba = BookRules.LetterFreqInSura(q, 98, 'ب');
        int ya = BookRules.LetterFreqInSura(q, 98, 'ي');
        int nun = BookRules.LetterFreqInSura(q, 98, 'ن');
        int haOpen = BookRules.LetterFreqInSura(q, 98, 'ه');
        int taMarbuta = BookRules.LetterFreqInSura(q, 98, 'ة');
        int cnt = ba + ya + nun + haOpen;
        return Make("P06", "ب+ي+ن+ه (name letters of Al-Bayyinah) in Sura 98 = 114 = 6×19",
            "114", cnt, cnt == 114,
            notes: $"ب={ba} ي={ya} ن={nun} ه={haOpen} ة={taMarbuta}; with ة counted as ه: {cnt + taMarbuta}, which also fails",
            tier: FactTiers.Independent, layer: FactLayers.LetterFrequency);
    }

    public static FactResult P07_TaSymmetricSplit(QuranText q)
    {
        // ط is the Quranic initial in 20:1 (طه). Total ط = 1273 (N07).
        // Claim: ط before 20:1 = 636, ط after 20:1 = 636 (perfectly symmetric).
        int before = q.AllVerses
            .Where(v => v.Sura < 20)
            .Sum(v => BookRules.CountLetter(v.Text, 'ط'));
        int v201 = BookRules.CountLetter(FirstNumberedVerse(q, 20).Text, 'ط');
        int after = q.AllVerses
            .Where(v => v.Sura > 20 || (v.Sura == 20 && v.Number > 1))
            .Sum(v => BookRules.CountLetter(v.Text, 'ط'));
        bool passes = before == 636 && after == 636;
        return new FactResult("P07",
            "Letter ط before Sura 20:1 = 636 AND after Sura 20:1 = 636 (symmetric at Taha initial)",
            "636 & 636", $"before={before} 20:1={v201} after={after}",
            passes, null,
            $"total={before + v201 + after} rem19={before % M}/{after % M}", false,
            FactTiers.Independent, FactLayers.CorpusFrequency);
    }

    public static FactResult P08_SurasWithVerse129Sum(QuranText q)
    {
        // All suras that have a verse 129 sum to 114 = 6×19 (includes Sura 9).
        var suras = q.SuraNumbers.Where(s => q.NumberedCount(s) >= 129).ToList();
        int sum = suras.Sum();
        return Make("P08",
            "Sum of sura numbers containing verse 129 = 114 = 6×19",
            "114", sum, sum == 114,
            notes: $"suras=[{string.Join(",", suras)}] count={suras.Count}",
            tier: FactTiers.Independent, layer: FactLayers.Structural);
    }

    public static FactResult P09_WordSalatCount(QuranText q)
    {
        int cnt = BookRules.WordsWithVerse(q).Count(x => BookRules.IsSalat(x.Word));
        return Make("P09", "All forms of صلاة (prayer/salat) = 67 = 19th prime",
            "67", cnt, cnt == 67, datasetSensitive: true,
            notes: $"{cnt} prayer tokens; مفصلات excluded (see CountingRules.IsSalatToken)",
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    public static FactResult P10_SalatPositionSum(QuranText q)
    {
        // For each individual صلاة-word occurrence, add (sura + verse) to sum.
        int locSum = 0, occ = 0;
        foreach (var v in q.AllVerses)
        {
            int n = BookRules.Words(v.Text).Count(BookRules.IsSalat);
            if (n > 0) { locSum += n * (v.Sura + v.Number); occ += n; }
        }
        return Make("P10",
            "Sum of (sura+verse) for each صلاة occurrence = 4674 = 246×19",
            "4674", locSum, locSum == 4674,
            notes: $"locSum={locSum} occ={occ} rem={locSum % M}", datasetSensitive: true,
            tier: FactTiers.Independent, layer: FactLayers.Semantic);
    }

    // =========================================================================
    // 9:128–129 — the "two added ayahs" claim
    // =========================================================================

    /// <summary>
    /// The claim that 9:128–129 are interpolations, tested on the full text.
    /// Every sub-check is reported individually so a partial result cannot masquerade as a pass.
    /// </summary>
    public static FactResult A1_Nine128_129AreInterpolations(QuranText q)
    {
        var q127 = q.Without((9, 128), (9, 129));

        // (a) The famous "false-verse proof": الله in Suras 1–9 up to 9:127 = 1273 = 67×19.
        int allahTo127 = q.AllVerses
            .Where(v => v.Sura < 9 || (v.Sura == 9 && v.Number <= 127))
            .Sum(v => BookRules.Words(v.Text).Count(BookRules.IsGod));
        bool a = allahTo127 == 1273;

        // (b) Sura 9 letter volume: 11115 with 128–129, 11001 without — both ÷19.
        int s9Full = NumberedVerses(q, 9).Sum(v => BookRules.LetterCount(v.Text));
        int s9Minus = NumberedVerses(q127, 9).Sum(v => BookRules.LetterCount(v.Text));
        bool b = s9Full % M == 0 && s9Minus % M == 0;

        // (c) 9:128 + 9:129 letter count = 114 = 6×19, selected by verse number. When the verses
        //     are absent (versions C and D) the sub-check cannot hold; the matrix marks A1 not applicable.
        var lastTwoVerses = NumberedVerses(q, 9).Where(v => v.Number is 128 or 129).ToList();
        int lastTwo = lastTwoVerses.Sum(v => BookRules.LetterCount(v.Text));
        bool c = lastTwoVerses.Count == 2 && lastTwo == 114;

        // (d) The 14-constraint syndrome must be intact with 9:128–129 removed.
        var syndrome = HashEngine.ComputeSyndrome(q127);
        int syndromePassing = syndrome.Count(kv => kv.Value.Passes);
        bool d = syndromePassing == syndrome.Count;

        // (e) The concatenation claims (NC01–NC15) are structural: removing two verses changes
        //     every verse count, so they must be re-evaluated on the reduced text.
        //     Call the NC checks directly — CheckAll would recurse back into this fact.
        var ncResults = new[]
        {
            NC01_ChapterThenVerses(q127), NC02_VersesThenChapterVcThenQuranVc(q127),
            NC03_VersesThenChapterThenVcThenQuranVc(q127), NC04_VcThenVersesThenChapterThenQuranVc(q127),
            NC05_VersesThenVerseSum(q127), NC06_VerseSumThenVerses(q127),
            NC07_VersesThenVerseSumReverse(q127), NC08_GlobalThenChapterThenVc(q127),
            NC09_GlobalThenVcThenChapter(q127), NC10_ChapterVerseSumsThenTotal(q127),
            NC11_ChaptersVersesThenChapterThenVerseSum(q127),
            NC12_ChaptersVersesVerseSumThenChapterThenVc(q127),
            NC13_TotalVersesThenVcThenTotalVerses(q127),
            NC14_TotalVersesChaptersThenVcsThenTotalVersesChapters(q127),
            NC15_VersesThenChapterPlusVc(q127),
        };
        int ncPassing = ncResults.Count(f => f.Passes);
        int ncTotal = ncResults.Length;
        bool e = ncPassing == ncTotal;

        bool passes = a && b && c && d && e;
        string notes =
            $"a) الله 1–9:127 = {allahTo127} (need 1273) {(a ? "✓" : "✗")}; " +
            $"b) S9 lc {s9Full}/{s9Minus} {(b ? "✓" : "✗")}; " +
            $"c) 9:128+129 lc = {lastTwo} (need 114) {(c ? "✓" : "✗")}; " +
            $"d) syndrome {syndromePassing}/{syndrome.Count} {(d ? "✓" : "✗")}; " +
            $"e) NC {ncPassing}/{ncTotal} on reduced text {(e ? "✓" : "✗")}";

        return new FactResult("A1",
            "Claim: 9:128–129 are interpolations — all five sub-checks must hold",
            "5/5 sub-checks", $"{new[] { a, b, c, d, e }.Count(x => x)}/5", passes, null,
            notes, true,
            FactTiers.Independent, FactLayers.Structural);
    }

    // =========================================================================
    // Numerical combination helpers
    // =========================================================================

    // Sum of verse numbers 1..n for a single chapter
    private static long VerseSum(int verseCount) => (long)verseCount * (verseCount + 1) / 2;

    // Total sum of all verse numbers across all 114 chapters (numbered verses only)
    private static long TotalVerseSum(QuranText q)
        => Enumerable.Range(1, 114).Sum(s => VerseSum(q.NumberedCount(s)));

    // =========================================================================
    // Factory helper
    // =========================================================================

    private static FactResult Make(
        string factId, string description,
        string expected, int computed, bool passes,
        string notes = "", bool datasetSensitive = false,
        FactTiers tier = FactTiers.Independent, FactLayers layer = FactLayers.Textual)
    {
        return new FactResult(
            factId, description, expected,
            computed.ToString(), passes,
            computed % M, notes, datasetSensitive, tier, layer);
    }

    private static FactResult MakeBig(
        string factId, string description,
        BigInteger number, bool datasetSensitive = false,
        FactTiers tier = FactTiers.Independent, FactLayers layer = FactLayers.Structural)
    {
        int rem = (int)(number % 19);
        return new FactResult(
            factId, description,
            "≡ 0 (mod 19)", $"rem {rem}", rem == 0,
            rem, $"BigInteger; {number.ToString().Length} digits", datasetSensitive, tier, layer);
    }
}
