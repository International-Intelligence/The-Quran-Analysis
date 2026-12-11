using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// The disputed claims measured under alternative counting rules, on each text version: the six disputed
/// readings, the previous primary rule of every claim whose book verdict changed under the earlier book method,
/// and the rule before the hamza carrier rule for every claim whose value or verdict changed under it.
/// <para>
/// None of these alternatives replaces a primary verdict. The user has not chosen between rules, so
/// every claim keeps its primary rule in <see cref="PhysicalFacts"/> and shows the alternative beside it.
/// The alternatives are tuned to the published figures; their selection is therefore not independent
/// evidence and each one states that in its rule description.
/// </para>
/// </summary>
public static class AlternativeReadings
{
    /// <summary>Claims about 9:128–129, which versions C and D do not contain: not applicable there, as in the primary matrix.</summary>
    private static readonly string[] NeedsNine128To129 = ["N04", "A1"];

    /// <summary>Evaluates every alternative on every version in <paramref name="texts"/>.</summary>
    public static IReadOnlyList<AlternativeReading> Evaluate(
        IReadOnlyDictionary<TextVersions, QuranText> texts)
    {
        ArgumentNullException.ThrowIfNull(texts);

        return Definitions
            .Select(d => new AlternativeReading(
                d.FactId,
                d.Rule,
                d.Expected,
                Enum.GetValues<TextVersions>().ToDictionary(
                    v => v,
                    v => NeedsNine128To129.Contains(d.FactId, StringComparer.Ordinal) &&
                         !TextVersionFactory.HasNine128To129(texts[v])
                        ? new VersionVerdict(VerdictStatus.NotApplicable, "n/a")
                        : Verdict(d.Evaluate(texts[v])))))
            .ToList();
    }

    private static VersionVerdict Verdict((string Computed, bool Holds) measured) =>
        new(measured.Holds ? VerdictStatus.Holds : VerdictStatus.Fails, measured.Computed);

    // ── Previous rules, reproduced exactly ──────────────────────────────────
    //
    // Letter counts before the earlier book method used ArabicNormalizer, which folds ى to ا and ئ to ي, so these
    // helpers read the verse's Letters directly. Previous hamza rule (before the carrier rule): ء is a letter of
    // value 1, ؤ stays ؤ, ئ stays ئ, and ي counts ي and ى only. The helpers below reproduce those values.

    private const string PreviousHamzaRule = "Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي.";

    /// <summary>Letters of the default normaliser (ى folded to ا, ئ to ي, ؤ to و): the previous primary letter count.</summary>
    private static int CoreFreq(QuranText q, IEnumerable<int> suras, char letter) =>
        suras.Sum(s => q[s].Sum(v => v.Letters.Count(c => c == letter)));

    /// <summary>Letters as the previous hamza rule counted them: ء is a letter, ؤ and ئ stay as written.</summary>
    private static int HamzaAsLetterCount(string verseText) =>
        BookRules.Normalise(verseText).Count(c => c is >= 'ء' and <= 'ي');

    /// <summary>Letter frequency under the previous hamza rule: ي counts ي and ى, not ئ; ؤ is not و.</summary>
    private static int HamzaAsLetterFreq(QuranText q, IEnumerable<int> suras, char letter) =>
        suras.Sum(s => q[s].Sum(v => BookRules.Normalise(v.Text).Count(c =>
            letter == 'ي' ? c is 'ي' or 'ى' : c == letter)));

    /// <summary>ḥisāb al-jummal under the previous hamza rule: ء = 1, ؤ = 6, ئ = 10, ى = 10, ة = 400.</summary>
    private static long HamzaAsLetterJummal(string word)
    {
        long total = 0;
        foreach (var c in BookRules.Normalise(word))
        {
            total += c switch
            {
                'ء' => 1,
                'ؤ' => 6,
                'ئ' => 10,
                'ى' => 10,
                'ة' => 400,
                _ => ArabicNormalizer.Abjad.GetValueOrDefault(c, 0),
            };
        }
        return total;
    }

    /// <summary>Previous-hamza-rule jummal of the numbered verses of a sura.</summary>
    private static long HamzaAsLetterJummalInSura(QuranText q, int sura) =>
        q[sura].Where(v => v.Number > 0).Sum(v => HamzaAsLetterJummal(v.Text));

    /// <summary>Previous-hamza-rule letter count of a set of verses.</summary>
    private static int HamzaAsLetterCountOf(IEnumerable<Verse> verses) =>
        verses.Sum(v => HamzaAsLetterCount(v.Text));

    private static readonly (string FactId, string Rule, string Expected,
                             Func<QuranText, (string Computed, bool Holds)> Evaluate)[] Definitions =
    [
        ("F11",
         "Every form the primary rule counts, plus تالله, وتالله and ابالله (all forms, instead of the bare word only).",
         "2698",
         q =>
         {
             int n = CountingRules.AllahFormsWithOaths(q);
             return (n.ToString(), n == 2698);
         }),

        ("F21",
         "F10 = 19, the F11 alternative = 2698, الرحمن forms = 57 and رحيم forms = 114, all together.",
         "true",
         q =>
         {
             int ism = CountingRules.Exact(q, "اسم") + CountingRules.Exact(q, "اسمه");
             int allah = CountingRules.AllahFormsWithOaths(q);
             int rahman = CountingRules.RahmanForms(q);
             int raheem = CountingRules.RaheemForms(q);
             bool holds = ism == 19 && allah == 2698 && rahman == 57 && raheem == 114;
             return ($"اسم={ism} الله={allah} الرحمن={rahman} الرحيم={raheem}", holds);
         }),

        ("N20",
         "The F11 alternative rule restricted to 1:1 through 9:127.",
         "1273",
         q =>
         {
             int n = CountingRules.AllahFormsWithOathsTo9v127(q);
             return (n.ToString(), n == 1273);
         }),

        ("P02",
         "Whole tokens only: يوم, اليوم, يوما, ويوم, واليوم, فاليوم, باليوم, ليوم, وباليوم, بيوم. " +
         "This list was selected with the target (365) known.",
         "365",
         q =>
         {
             int n = CountingRules.YawmWholeTokens(q);
             return (n.ToString(), n == 365);
         }),

        ("P05",
         "قل + وقل + فقل, and every token containing قالوا (the primary rule counts bare قل only).",
         "332 & 332",
         q =>
         {
             int qul = CountingRules.QulWithPrefixes(q);
             int qalu = CountingRules.Contains(q, "قالوا");
             return ($"قل={qul} قالوا={qalu}", qul == 332 && qalu == 332);
         }),

        ("P09",
         "Tokens containing صلاة with ة kept distinct from ت, read from the verse text (the normaliser folds ة into ت).",
         "67",
         q =>
         {
             int n = CountingRules.SalatWithTaMarbuta(q);
             return (n.ToString(), n == 67);
         }),

        // Previous primary rules, kept as alternatives for every claim whose book verdict differs from its previous
        // primary verdict. They use the default-normaliser letter counts, so they measure what the old rules measured.
        ("F04", "Previous primary: the first 19 words of Sura 96, letters counted with the default normaliser.", "76",
         q =>
         {
             int n = q[96].Where(v => v.Number > 0).SelectMany(v => v.Words).Take(19)
                          .Sum(w => ArabicNormalizer.LetterCount(w));
             return (n.ToString(), n == 76);
         }),

        ("F10", "Previous primary: bare اسم plus اسمه (his name).", "19",
         q =>
         {
             int n = PhysicalFacts.WordFreq(q, "اسم") + PhysicalFacts.WordFreq(q, "اسمه");
             return (n.ToString(), n == 19);
         }),

        ("F11", "Previous primary: every token ending in لله, without the oath and interrogative forms; divisible by 19.", "2698",
         q =>
         {
             int n = CountingRules.AllahForms(q);
             return (n.ToString(), n % 19 == 0);
         }),

        ("F21", "Previous primary: اسم 19, الله 2698 or 2699 (with ابالله), الرحمن 57, الرحيم 114 or 115 or divisible by 19.", "true",
         q =>
         {
             int ism = PhysicalFacts.WordFreq(q, "اسم") + PhysicalFacts.WordFreq(q, "اسمه");
             int allah = CountingRules.AllahForms(q) + CountingRules.Exact(q, "ابالله");
             int rahman = CountingRules.RahmanForms(q);
             int raheem = CountingRules.RaheemForms(q);
             bool holds = ism == 19 && (allah == 2698 || allah == 2699) && rahman == 57
                          && (raheem == 114 || raheem == 115 || raheem % 19 == 0);
             return ($"اسم={ism} الله={allah} الرحمن={rahman} الرحيم={raheem}", holds);
         }),

        ("F31", "Previous primary: ا+ل+م+ر in Sura 13, with ى folded to ا.", "1482",
         q =>
         {
             int n = CoreFreq(q, [13], 'ا') + CoreFreq(q, [13], 'ل')
                   + CoreFreq(q, [13], 'م') + CoreFreq(q, [13], 'ر');
             return (n.ToString(), n == 1482);
         }),

        ("F32", "Previous primary: ا+ل+م+ص in Sura 7, with ى folded to ا.", "5320",
         q =>
         {
             int n = CoreFreq(q, [7], 'ا') + CoreFreq(q, [7], 'ل')
                   + CoreFreq(q, [7], 'م') + CoreFreq(q, [7], 'ص');
             return (n.ToString(), n == 5320);
         }),

        ("F33", "Previous primary: ك+ه+ي+ع+ص in Sura 19, with ة folded to ت and ئ to ي.", "798",
         q =>
         {
             int n = CoreFreq(q, [19], 'ك') + CoreFreq(q, [19], 'ه')
                   + CoreFreq(q, [19], 'ي') + CoreFreq(q, [19], 'ع')
                   + CoreFreq(q, [19], 'ص');
             return (n.ToString(), n == 798);
         }),

        ("F34", "Previous primary: ط+ه+س+م in Suras 19, 20, 26, 27, 28 (all their letters).", "1767",
         q =>
         {
             int[] suras = [19, 20, 26, 27, 28];
             int n = HamzaAsLetterFreq(q, suras, 'ط') + HamzaAsLetterFreq(q, suras, 'ه')
                   + HamzaAsLetterFreq(q, suras, 'س') + HamzaAsLetterFreq(q, suras, 'م');
             return (n.ToString(), n == 1767);
         }),

        ("N08", "Previous primary: ا in the 29 initialed suras, counted by the book method before the carrier rule (ى not folded).", "28063",
         q =>
         {
             int n = HamzaAsLetterFreq(q, PhysicalFacts.InitialedSuras, 'ا');
             return (n.ToString(), n == 28063);
         }),

        ("N18", "Previous primary: ي in Sura 41, with ئ folded to ي and ى folded to ا.", "285",
         q =>
         {
             int n = CoreFreq(q, [41], 'ي');
             return (n.ToString(), n == 285);
         }),

        ("N19", "Previous primary: the bare word شيء only.", "190",
         q =>
         {
             int n = PhysicalFacts.WordFreq(q, "شيء");
             return (n.ToString(), n % 19 == 0);
         }),

        ("N20", "Previous primary: the bare word الله in 1:1 through 9:127.", "1273",
         q =>
         {
             int n = q.AllVerses.Where(v => v.Sura < 9 || (v.Sura == 9 && v.Number <= 127))
                      .Sum(v => v.Words.Count(w => w == "الله"));
             return (n.ToString(), n == 1273);
         }),

        ("N22", "Previous primary: ArabicNormalizer abjad of the numbered verses of Sura 57 (ة as ت, ى as ا).", "both÷19",
         q =>
         {
             long av = CountingRules.AbjadInSura(q, 57);
             return ($"av={av}", 57 % 19 == 0 && av % 19 == 0);
         }),

        ("N23", "Previous primary: ArabicNormalizer abjad of the numbered verses of Sura 87 (ة as ت, ى as ا).", "vc=19 & av÷19",
         q =>
         {
             int vc = q.NumberedCount(87);
             long av = CountingRules.AbjadInSura(q, 87);
             return ($"vc={vc} av={av}", vc == 19 && av % 19 == 0);
         }),

        ("P02", "Previous primary: every token containing يوم, believe-verbs excluded.", "365",
         q =>
         {
             int n = CountingRules.YawmTokens(q);
             return (n.ToString(), n == 365);
         }),

        ("P03", "Previous primary: every token containing ايام.", "30",
         q =>
         {
             int n = PhysicalFacts.WordFreqContains(q, "ايام");
             return (n.ToString(), n == 30);
         }),

        ("P05", "Previous primary: the bare word قل, and every token containing قالوا.", "332 & 332",
         q =>
         {
             int qul = PhysicalFacts.WordFreq(q, "قل");
             int qalu = PhysicalFacts.WordFreqContains(q, "قالوا");
             return ($"قل={qul} قالوا={qalu}", qul == 332 && qalu == 332);
         }),

        ("P06", "Previous primary: ب+ي+ن+ه with ة counted as ه, as in the first reading of Sura 98.", "114",
         q =>
         {
             int ta = q[98].Sum(v => v.Text.Count(c => c == 'ة'));
             int n = CoreFreq(q, [98], 'ب') + CoreFreq(q, [98], 'ي')
                   + CoreFreq(q, [98], 'ن') + CoreFreq(q, [98], 'ه') + ta;
             return (n.ToString(), n == 114);
         }),

        ("P09", "Previous primary: every token containing صلوت, صلات or صلوات, مفصل excluded.", "67",
         q =>
         {
             int n = CountingRules.SalatTokens(q);
             return (n.ToString(), n == 67);
         }),

        ("P10", "Previous primary: salat occurrences counted with the default tokens, sum of sura+verse divisible by 19.", "4674",
         q =>
         {
             int locSum = 0;
             foreach (var v in q.AllVerses)
             {
                 int n = v.Words.Count(CountingRules.IsSalatToken);
                 locSum += n * (v.Sura + v.Number);
             }
             return (locSum.ToString(), locSum % 19 == 0);
         }),

        // Previous hamza rule (before the carrier rule), kept beside every claim whose value or verdict it changed.
        ("F09", PreviousHamzaRule + " Sura 110 verse 1.", "19",
         q =>
         {
             int n = HamzaAsLetterCountOf(q[110].Where(v => v.Number == 1));
             return (n.ToString(), n == 19);
         }),

        ("N02", PreviousHamzaRule + " Sura 9 letters.", "11115",
         q =>
         {
             int n = HamzaAsLetterCountOf(q[9]);
             return (n.ToString(), n == 11115);
         }),

        ("N03", PreviousHamzaRule + " Sura 9 without verses 128–129.", "11001",
         q =>
         {
             int n = HamzaAsLetterCountOf(q[9].Where(v => v.Number is not (128 or 129)));
             return (n.ToString(), n == 11001);
         }),

        ("N04", PreviousHamzaRule + " Sura 9 verses 128–129.", "114",
         q =>
         {
             int n = HamzaAsLetterCountOf(q[9].Where(v => v.Number is 128 or 129));
             return (n.ToString(), n == 114);
         }),

        ("N05", PreviousHamzaRule + " Sura 107 letters.", "114",
         q =>
         {
             int n = HamzaAsLetterCountOf(q[107].Where(v => v.Number > 0));
             return (n.ToString(), n == 114);
         }),

        ("N12", PreviousHamzaRule + " Suras 6 and 109.", "171 & 12825",
         q =>
         {
             int vc = q.NumberedCount(6) + q.NumberedCount(109);
             int lc = HamzaAsLetterCountOf(q[6]) + HamzaAsLetterCountOf(q[109]);
             return ($"vc={vc} lc={lc}", vc % 19 == 0 && lc % 19 == 0);
         }),

        ("N13", PreviousHamzaRule + " Suras 7 and 108.", "209 & 14478",
         q =>
         {
             int vc = q.NumberedCount(7) + q.NumberedCount(108);
             int lc = HamzaAsLetterCountOf(q[7]) + HamzaAsLetterCountOf(q[108]);
             return ($"vc={vc} lc={lc}", vc % 19 == 0 && lc % 19 == 0);
         }),

        ("N18", "Previous hamza rule: ي in Sura 41 counts ي and ى only, not ئ (yāʾ with hamza).", "285",
         q =>
         {
             int n = HamzaAsLetterFreq(q, [41], 'ي');
             return (n.ToString(), n == 285);
         }),

        ("N22", "Previous hamza rule: ḥisāb al-jummal of the numbered verses of Sura 57 with ء = 1, ؤ = 6, ئ = 10.", "both÷19",
         q =>
         {
             long av = HamzaAsLetterJummalInSura(q, 57);
             return ($"av={av}", 57 % 19 == 0 && av % 19 == 0);
         }),

        ("N23", "Previous hamza rule: ḥisāb al-jummal of the numbered verses of Sura 87 with ء = 1, ؤ = 6, ئ = 10.", "vc=19 & av÷19",
         q =>
         {
             int vc = q.NumberedCount(87);
             long av = HamzaAsLetterJummalInSura(q, 87);
             return ($"vc={vc} av={av}", vc == 19 && av % 19 == 0);
         }),
        ("F20", PreviousHamzaRule + " Probe, not asserted: F01 + F03–F11 total.", "570",
         q =>
         {
             var numbered96 = q[96].Where(v => v.Number > 0).ToList();
             int f1 = HamzaAsLetterCount(q[1][0].Text);
             int f3 = numbered96.Take(5).Sum(v => BookRules.Words(v.Text).Count);
             int f4 = numbered96.SelectMany(v => BookRules.Words(v.Text)).Take(19).Sum(w => HamzaAsLetterCount(w));
             int f5 = q.NumberedCount(96);
             int f6 = 114 - 96 + 1;
             int f7 = HamzaAsLetterCountOf(numbered96);
             int f8 = q[110].Where(v => v.Number > 0).Sum(v => BookRules.Words(v.Text).Count);
             int f9 = HamzaAsLetterCount(q[110].First(v => v.Number == 1).Text);
             int f10 = BookRules.WordsWithVerse(q).Count(x => BookRules.IsIsm(x.Word));
             int f11 = BookRules.WordsWithVerse(q).Count(x => BookRules.IsGod(x.Word));
             int[] components = [f1, f3, f4, f5, f6, f7, f8, f9, f10, f11];
             int total = components.Sum();
             bool holds = total == 570 && components.All(c => c % 19 == 0);
             return (total.ToString(), holds);
         }),

        ("F33", "Previous hamza rule: ك+ه+ي+ع+ص in Sura 19, with ي counting ي and ى only (not ئ).", "798",
         q =>
         {
             int n = HamzaAsLetterFreq(q, [19], 'ك') + HamzaAsLetterFreq(q, [19], 'ه')
                   + HamzaAsLetterFreq(q, [19], 'ي') + HamzaAsLetterFreq(q, [19], 'ع')
                   + HamzaAsLetterFreq(q, [19], 'ص');
             return (n.ToString(), n == 798);
         }),

        ("P06", "Previous hamza rule: ب+ي+ن+ه in Sura 98, with ي counting ي and ى only (not ئ).", "114",
         q =>
         {
             int n = HamzaAsLetterFreq(q, [98], 'ب') + HamzaAsLetterFreq(q, [98], 'ي')
                   + HamzaAsLetterFreq(q, [98], 'ن') + HamzaAsLetterFreq(q, [98], 'ه');
             return (n.ToString(), n == 114);
         }),

        ("A1", PreviousHamzaRule + " Sub-checks (b), (c) and syndrome constants s9_lc and s107_lc; (a) and (e) are unchanged.", "5/5 sub-checks",
         q =>
         {
             var q127 = q.Without((9, 128), (9, 129));
             bool a = q.AllVerses.Where(v => v.Sura < 9 || (v.Sura == 9 && v.Number <= 127))
                        .Sum(v => BookRules.Words(v.Text).Count(BookRules.IsGod)) == 1273;
             bool b = HamzaAsLetterCountOf(q[9].Where(v => v.Number > 0)) % 19 == 0
                      && HamzaAsLetterCountOf(q127[9].Where(v => v.Number > 0)) % 19 == 0;
             var lastTwo = q[9].Where(v => v.Number is 128 or 129).ToList();
             bool c = lastTwo.Count == 2 && HamzaAsLetterCountOf(lastTwo) == 114;

             var syndrome = HashEngine.ComputeSyndrome(q127).ToDictionary(kv => kv.Key, kv => kv.Value.Value);
             syndrome["s9_lc"] = HamzaAsLetterCountOf(q127[9]);
             syndrome["s107_lc"] = HamzaAsLetterCountOf(q127[107]);
             bool d = syndrome.Values.All(v => v % 19 == 0);

             var ncResults = new[]
             {
                 PhysicalFacts.NC01_ChapterThenVerses(q127), PhysicalFacts.NC02_VersesThenChapterVcThenQuranVc(q127),
                 PhysicalFacts.NC03_VersesThenChapterThenVcThenQuranVc(q127), PhysicalFacts.NC04_VcThenVersesThenChapterThenQuranVc(q127),
                 PhysicalFacts.NC05_VersesThenVerseSum(q127), PhysicalFacts.NC06_VerseSumThenVerses(q127),
                 PhysicalFacts.NC07_VersesThenVerseSumReverse(q127), PhysicalFacts.NC08_GlobalThenChapterThenVc(q127),
                 PhysicalFacts.NC09_GlobalThenVcThenChapter(q127), PhysicalFacts.NC10_ChapterVerseSumsThenTotal(q127),
                 PhysicalFacts.NC11_ChaptersVersesThenChapterThenVerseSum(q127),
                 PhysicalFacts.NC12_ChaptersVersesVerseSumThenChapterThenVc(q127),
                 PhysicalFacts.NC13_TotalVersesThenVcThenTotalVerses(q127),
                 PhysicalFacts.NC14_TotalVersesChaptersThenVcsThenTotalVersesChapters(q127),
                 PhysicalFacts.NC15_VersesThenChapterPlusVc(q127),
             };
             bool e = ncResults.All(f => f.Passes);

             int passing = new[] { a, b, c, d, e }.Count(x => x);
             return ($"{passing}/5", passing == 5);
         }),
    ];
}
