using System.Text;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Diagnostics;

/// <summary>
/// Dumps every intermediate value behind each claim, so a verdict can be traced
/// from the raw text to the final remainder without trusting the summary.
/// </summary>
public static class Program
{
    public static void Main(string[] args)
    {
        var repoRoot = QuranSource.RepositoryRoot();
        var quran = QuranLoader.Load(QuranSource.Require("quran_simple.txt"));

        var outPath = args.Length > 0
            ? Path.GetFullPath(args[0])
            : Path.Combine(repoRoot, ".ai", "tmp", "counting-trace.md");

        Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
        File.WriteAllText(outPath, Build(quran), new UTF8Encoding(false));
        Console.WriteLine($"Wrote {outPath}");
    }

    private static string Build(QuranText q)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Counting trace");
        sb.AppendLine();
        sb.AppendLine("Every value below is computed by the C# rules in `CountingRules` and");
        sb.AppendLine("`ArabicNormalizer`, on the bare consonantal text (no diacritics).");
        sb.AppendLine();

        Corpus(sb, q);
        Bismillah(sb, q);
        DivineNames(sb, q);
        WordCounts(sb, q);
        LetterCounts(sb, q);
        Muqattaat(sb, q);
        Abjad(sb, q);
        Volumes(sb, q);
        Permutation(sb, q);
        Evidence(sb, q);
        return sb.ToString();
    }

    private static void Permutation(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Permutation test — muqattaʿāt");
        sb.AppendLine();
        sb.AppendLine("Each run replaces every letter of every counted sura with one drawn from the");
        sb.AppendLine("corpus-wide letter distribution, keeping sura lengths, then recounts every set.");
        sb.AppendLine("This varies the per-sura counts, which shuffling cannot do.");
        sb.AppendLine();

        var report = PermutationTest.Run(q, 10_000);

        sb.AppendLine("| Set | Divisible suras | Total | Expected by chance | p |");
        sb.AppendLine("|---|---:|---:|---:|---:|");
        foreach (var s in report.Sets)
            sb.AppendLine($"| {s.Name} | {s.Observed} | {s.Total} | {s.ShuffledMean:F2} | {s.PValue:F4} |");
        sb.AppendLine();
        sb.AppendLine($"**All sets combined:** {report.ObservedTotal} divisible, " +
                      $"null mean {report.NullMean:F2}, **p = {report.PValue:F4}**");
        sb.AppendLine();
        sb.AppendLine(report.Significant
            ? "The real text beats the null distribution."
            : "The real text does **not** beat the null distribution — the divisibility is " +
              "what a text with the same letter statistics produces.");
        sb.AppendLine();
    }

    private static void Evidence(StringBuilder sb, QuranText q)
    {
        var facts = PhysicalFacts.CheckAll(q);
        sb.AppendLine("## Evidential classes");
        sb.AppendLine();
        sb.AppendLine("| Class | Claims | Hold |");
        sb.AppendLine("|---|---:|---:|");
        foreach (var cls in Enum.GetValues<EvidenceClass>())
        {
            var of = facts.Where(f => EvidenceClassifier.Classify(f, facts) == cls).ToList();
            if (of.Count == 0) continue;
            sb.AppendLine($"| {EvidenceClassifier.Label(cls)} | {of.Count} | {of.Count(f => f.Passes)} |");
        }
        sb.AppendLine();

        sb.AppendLine("### Family evidence");
        sb.AppendLine();
        sb.AppendLine("| Family | Opportunities | Expected | Observed | Ratio |");
        sb.AppendLine("|---|---:|---:|---:|---:|");
        foreach (var fam in new[]
                 {
                     PreRegistration.FamilyOf("F29", facts),
                     PreRegistration.FamilyOf("F01", facts),
                     PreRegistration.FamilyOf("N01", facts),
                 }.DistinctBy(f => f.Family))
            sb.AppendLine($"| {fam.Family} | {fam.Opportunities} | {fam.ExpectedByChance:F1} | " +
                          $"{fam.ObservedHits} | {fam.Ratio:F2} |");
        sb.AppendLine();
    }

    private static void Corpus(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Corpus");
        sb.AppendLine();
        sb.AppendLine("| Measure | Value |");
        sb.AppendLine("|---|---:|");
        sb.AppendLine($"| Suras | {q.SuraCount} |");
        sb.AppendLine($"| Verses (all, incl. verse-0 Bismillahs) | {q.TotalVerseCount} |");
        sb.AppendLine($"| Verses (numbered only) | {q.NumberedVerseCount} |");
        sb.AppendLine($"| Letters (all) | {q.TotalLetters} |");
        sb.AppendLine($"| Letters (numbered only) | {q.NumberedVerses.Sum(v => v.LetterCount)} |");
        sb.AppendLine($"| Tokens (all) | {q.AllVerses.Sum(v => v.WordCount)} |");
        sb.AppendLine($"| Tokens (numbered only) | {q.NumberedVerses.Sum(v => v.WordCount)} |");
        sb.AppendLine();
    }

    private static void Bismillah(StringBuilder sb, QuranText q)
    {
        var tokens = CountingRules.BismillahTokens(q);
        sb.AppendLine("## The Bismillah (1:1)");
        sb.AppendLine();
        sb.AppendLine($"Letters: **{q[1][0].LetterCount}**");
        sb.AppendLine($"Tokens: **{tokens.Count}** — {string.Join(" · ", tokens)}");
        sb.AppendLine($"Abjad: **{q[1][0].AbjadValue}**");
        sb.AppendLine();
        sb.AppendLine("| Token | Occurrences in corpus |");
        sb.AppendLine("|---|---:|");
        foreach (var t in tokens)
            sb.AppendLine($"| {t} | {CountingRules.Exact(q, t)} |");
        sb.AppendLine();
    }

    private static void DivineNames(StringBuilder sb, QuranText q)
    {
        const string llh = "لله";
        sb.AppendLine("## Divine-name rules");
        sb.AppendLine();
        sb.AppendLine("### الله — every token ending in لله");
        sb.AppendLine();
        sb.AppendLine("| Token | Count | Counted by the rule? |");
        sb.AppendLine("|---|---:|:---:|");
        var forms = CountingRules.AllTokens(q)
            .Where(t => t.EndsWith(llh, StringComparison.Ordinal))
            .GroupBy(t => t).OrderByDescending(g => g.Count());
        foreach (var g in forms)
        {
            bool counted = CountingRules.AllahForms(q) > 0 &&
                           g.Key.EndsWith(llh, StringComparison.Ordinal) &&
                           !g.Key.Contains("خلل") && !g.Key.Contains("ضلل") && !g.Key.Contains("ظلل") &&
                           g.Key is not "تالله" and not "وتالله" and not "ابالله";
            sb.AppendLine($"| {g.Key} | {g.Count()} | {(counted ? "yes" : "**no**")} |");
        }
        sb.AppendLine($"| **naive suffix total** | **{CountingRules.EndsWith(q, llh)}** | |");
        sb.AppendLine($"| **rule total** | **{CountingRules.AllahForms(q)}** | |");
        sb.AppendLine($"| **alternative F11 rule (adds تالله, وتالله, ابالله)** | **{CountingRules.AllahFormsWithOaths(q)}** | |");
        sb.AppendLine($"| **alternative N20 rule (1:1–9:127)** | **{CountingRules.AllahFormsWithOathsTo9v127(q)}** | |");
        sb.AppendLine();

        sb.AppendLine("### الرحمن — tokens containing رحمن");
        sb.AppendLine();
        sb.AppendLine("| Token | Count |");
        sb.AppendLine("|---|---:|");
        foreach (var g in CountingRules.AllTokens(q).Where(t => t.Contains("رحمن", StringComparison.Ordinal))
                     .GroupBy(t => t).OrderByDescending(g => g.Count()))
            sb.AppendLine($"| {g.Key} | {g.Count()} |");
        sb.AppendLine($"| **total** | **{CountingRules.Contains(q, "رحمن")}** |");
        sb.AppendLine();

        sb.AppendLine("### رحيم — tokens containing رحيم");
        sb.AppendLine();
        sb.AppendLine("| Token | Count |");
        sb.AppendLine("|---|---:|");
        foreach (var g in CountingRules.AllTokens(q).Where(t => t.Contains("رحيم", StringComparison.Ordinal))
                     .GroupBy(t => t).OrderByDescending(g => g.Count()))
            sb.AppendLine($"| {g.Key} | {g.Count()} |");
        sb.AppendLine($"| **total** | **{CountingRules.Contains(q, "رحيم")}** |");
        sb.AppendLine();

        sb.AppendLine("### اسم — exact forms");
        sb.AppendLine();
        sb.AppendLine($"اسم = {CountingRules.Exact(q, "اسم")}, اسمه = {CountingRules.Exact(q, "اسمه")}, " +
                      $"sum = **{CountingRules.Exact(q, "اسم") + CountingRules.Exact(q, "اسمه")}**");
        sb.AppendLine();
    }

    private static void WordCounts(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Word counts");
        sb.AppendLine();
        sb.AppendLine("| Claim | Rule | Value |");
        sb.AppendLine("|---|---|---:|");

        int s96 = q[96].Where(v => v.Number is >= 1 and <= 5).Sum(v => v.WordCount);
        int s96v9 = q[96].Where(v => v.Number is >= 1 and <= 9).Sum(v => v.WordCount);
        int s73 = q[73].Where(v => v.Number is >= 1 and <= 10).Sum(v => v.WordCount);

        sb.AppendLine($"| F03 | Q 96:1–5 tokens | {s96} |");
        sb.AppendLine($"| FX10 | Q 96:1–9 tokens | {s96v9} |");
        sb.AppendLine($"| F08 | Q 110 tokens (numbered) | {CountingRules.WordsInSura(q, 110)} |");
        sb.AppendLine($"| F17 | Q 73:1–10 tokens | {s73} |");
        sb.AppendLine($"| P02 | يوم tokens (rule) | {CountingRules.YawmTokens(q)} |");
        sb.AppendLine($"| P02 | يوم tokens (naive contains) | {CountingRules.Contains(q, "يوم")} |");
        sb.AppendLine($"| P02 (alternative) | whole-token list of ten forms | {CountingRules.YawmWholeTokens(q)} |");
        sb.AppendLine($"| P05 | قل exact (primary) | {CountingRules.Exact(q, "قل")} |");
        sb.AppendLine($"| P05 (alternative) | قل + وقل + فقل | {CountingRules.QulWithPrefixes(q)} |");
        sb.AppendLine($"| P05 | قالوا contains | {CountingRules.Contains(q, "قالوا")} |");
        sb.AppendLine($"| P03 | أيام tokens (contains ايام) | {CountingRules.Contains(q, "ايام")} |");
        sb.AppendLine($"| P04 | شهر tokens (contains) | {CountingRules.Contains(q, "شهر")} |");
        sb.AppendLine($"| P09 | صلاة tokens (rule) | {CountingRules.SalatTokens(q)} |");
        sb.AppendLine($"| P09 | صلاة tokens (naive صلوت+صلات) | {CountingRules.Contains(q, "صلوت") + CountingRules.Contains(q, "صلات")} |");
        sb.AppendLine($"| P09 (alternative) | صلاة with ة kept, from verse text | {CountingRules.SalatWithTaMarbuta(q)} |");
        sb.AppendLine($"| N15 | ومن exact | {CountingRules.Exact(q, "ومن")} |");
        sb.AppendLine($"| N16 | وان exact | {CountingRules.Exact(q, "وان")} |");
        sb.AppendLine($"| N19 | شيء exact | {CountingRules.Exact(q, "شيء")} |");
        sb.AppendLine($"| N24 | وهو exact | {CountingRules.Exact(q, "وهو")} |");
        sb.AppendLine($"| N25 | انزل exact | {CountingRules.Exact(q, "انزل")} |");
        sb.AppendLine($"| N14 | وما exact | {CountingRules.Exact(q, "وما")} |");
        sb.AppendLine($"| N14 | هذا exact | {CountingRules.Exact(q, "هذا")} |");
        sb.AppendLine();
    }

    private static void LetterCounts(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Letter counts");
        sb.AppendLine();
        sb.AppendLine("| Claim | Rule | Value |");
        sb.AppendLine("|---|---|---:|");
        sb.AppendLine($"| N06 | ع in corpus | {CountingRules.LetterInCorpus(q, 'ع')} |");
        sb.AppendLine($"| N07 | ط in corpus | {CountingRules.LetterInCorpus(q, 'ط')} |");
        sb.AppendLine($"| N08 | ا in 29 initialed | {CountingRules.LetterInSuras(q, PhysicalFacts.InitialedSuras, 'ا')} |");
        sb.AppendLine($"| N09 | ص in 29 initialed | {CountingRules.LetterInSuras(q, PhysicalFacts.InitialedSuras, 'ص')} |");
        sb.AppendLine($"| F23a | ق in Q 42 | {CountingRules.LetterInSura(q, 42, 'ق')} |");
        sb.AppendLine($"| F23b | ق in Q 50 | {CountingRules.LetterInSura(q, 50, 'ق')} |");
        sb.AppendLine($"| F24 | ن in Q 68 | {CountingRules.LetterInSura(q, 68, 'ن')} |");
        sb.AppendLine($"| N17 | ر in Q 7 | {CountingRules.LetterInSura(q, 7, 'ر')} |");
        sb.AppendLine($"| N18 | ي in Q 41 | {CountingRules.LetterInSura(q, 41, 'ي')} |");
        sb.AppendLine();
    }

    private static void Muqattaat(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Muqattaʿāt letter sets");
        sb.AppendLine();
        sb.AppendLine("| Set | Suras | Per-sura totals |");
        sb.AppendLine("|---|---|---|");

        void Row(string name, int[] suras, char[] letters)
        {
            var parts = suras.Select(s =>
            {
                int t = letters.Sum(l => CountingRules.LetterInSura(q, s, l));
                return $"S{s}={t} (rem {t % 19})";
            });
            sb.AppendLine($"| {name} | {string.Join(",", suras)} | {string.Join("; ", parts)} |");
        }

        Row("ALM", [2, 3, 29, 30, 31, 32], ['ا', 'ل', 'م']);
        Row("ALR", [10, 11, 12, 14, 15], ['ا', 'ل', 'ر']);
        Row("ALMR", [13], ['ا', 'ل', 'م', 'ر']);
        Row("ALMSS", [7], ['ا', 'ل', 'م', 'ص']);
        Row("KHYAS", [19], ['ك', 'ه', 'ي', 'ع', 'ص']);
        Row("THSM", [19, 20, 26, 27, 28], ['ط', 'ه', 'س', 'م']);
        Row("HM", [40, 41, 42, 43, 44, 45, 46], ['ح', 'م']);
        Row("Q", [42], ['ق']);
        Row("Q", [50], ['ق']);
        Row("S", [7, 19, 38], ['ص']);
        Row("ASQ", [42], ['ع', 'س', 'ق']);
        sb.AppendLine();
    }

    private static void Abjad(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Abjad values");
        sb.AppendLine();
        sb.AppendLine("| Word | Value |");
        sb.AppendLine("|---|---:|");
        foreach (var w in new[] { "واحد", "عشر", "سبعة" })
            sb.AppendLine($"| {w} | {CountingRules.Abjad(w)} |");
        sb.AppendLine($"| Q 57 total (numbered only) | {CountingRules.AbjadInSura(q, 57)} |");
        sb.AppendLine($"| Q 57 total (incl. verse-0 Bismillah) | {q[57].Sum(v => v.AbjadValue)} |");
        sb.AppendLine($"| Q 87 total (numbered only) | {CountingRules.AbjadInSura(q, 87)} |");
        sb.AppendLine($"| Q 87 total (incl. verse-0 Bismillah) | {q[87].Sum(v => v.AbjadValue)} |");
        sb.AppendLine();
    }

    private static void Volumes(StringBuilder sb, QuranText q)
    {
        sb.AppendLine("## Sura volumes");
        sb.AppendLine();
        sb.AppendLine("| Sura | Letters | Words |");
        sb.AppendLine("|---|---:|---:|");
        foreach (var s in new[] { 9, 96, 107, 110 })
            sb.AppendLine($"| {s} | {CountingRules.LettersInSura(q, s)} | {CountingRules.WordsInSura(q, s)} |");
        sb.AppendLine();
    }

}
