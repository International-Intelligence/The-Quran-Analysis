using TheQuran.Analysis.Core;
using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Computes distribution statistics for each of the 29 Arabic letters
/// across all 114 suras (mean, std-dev, min, max, div-19 sura count).
/// </summary>
public static class LetterStatsEngine
{
    private const int M = 19;

    public static List<LetterStat> Compute(List<SuraMetrics> suras)
    {
        char[] letters = [.. ArabicNormalizer.Abjad.Keys];
        var results = new List<LetterStat>(letters.Length);

        foreach (char ch in letters)
        {
            int[] counts = [.. suras.Select(s => s.LetterTotals.GetValueOrDefault(ch))];
            int nonZero  = counts.Count(c => c > 0);
            int div19    = counts.Count(c => c > 0 && c % M == 0);
            long total   = counts.Sum(c => (long)c);

            double mean  = counts.Length > 0 ? counts.Average() : 0;
            double var   = counts.Length > 0
                ? counts.Average(c => (double)(c - mean) * (c - mean))
                : 0;
            double std   = Math.Sqrt(var);

            results.Add(new LetterStat(
                ch,
                ArabicNormalizer.Abjad.GetValueOrDefault(ch),
                Math.Round(mean, 2),
                Math.Round(std, 2),
                counts.Min(),
                counts.Max(),
                nonZero,
                div19,
                total));
        }

        return results;
    }
}
