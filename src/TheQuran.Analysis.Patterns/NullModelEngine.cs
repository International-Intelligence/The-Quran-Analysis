using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Compares observed divisibility-by-19 hit counts against the analytic
/// null-model expectation (~1/19 of non-zero checks). A ratio near 1.0
/// means the text is no more structured than chance for that metric.
/// </summary>
public static class NullModelEngine
{
    public static List<NullModelRow> Compute(QuranText quran, LetterDiscovery disc, List<SuraRangePattern> suraRanges)
    {
        int totalSingleSura = 29 * 114;

        // Count non-zero (letter, sura) pairs by scanning the actual text
        char[] letters = [.. ArabicNormalizer.Abjad.Keys];
        int nonZeroSingleSura = 0;
        for (int s = 1; s <= 114; s++)
        {
            foreach (char ch in letters)
            {
                int cnt = quran[s].Sum(v => v.Letters.Count(c => c == ch));
                if (cnt > 0) nonZeroSingleSura++;
            }
        }

        // Estimate non-zero ratio for range/pair/group checks from single-sura data
        double nzRatio = totalSingleSura > 0 ? (double)nonZeroSingleSura / totalSingleSura : 0;

        return
        [
            MakeRow("letter × single sura",    totalSingleSura,  nonZeroSingleSura,               disc.SingleSura.Count),
            MakeRow("letter × sura range",     29L * 6555,       (long)(29L * 6555 * nzRatio),    disc.Ranges.Count),
            MakeRow("letter pair × sura",      406L * 114,       (long)(406L * 114 * nzRatio),     disc.Pairs.Count),
            MakeRow("letter × named group",    29L * 7,          (long)(29L * 7 * nzRatio),        disc.Groups.Count),
            MakeRow("metric × sura range",     4L * 6555,        (long)(4L * 6555 * nzRatio),      suraRanges.Count),
        ];
    }

    private static NullModelRow MakeRow(string type, long totalChecks, long nonZeroChecks, long actualDiv19)
    {
        double expected = nonZeroChecks / 19.0;
        double ratio    = expected > 0 ? actualDiv19 / expected : 0;
        return new NullModelRow(type, totalChecks, nonZeroChecks, actualDiv19, expected, ratio);
    }
}
