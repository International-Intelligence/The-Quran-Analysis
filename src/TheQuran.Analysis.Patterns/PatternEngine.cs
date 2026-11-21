using TheQuran.Analysis.Core;
using TheQuran.Analysis.Metrics;
using TheQuran.Analysis.WordAnalysis;

namespace TheQuran.Analysis.Patterns;

/// <summary>Searches for Code-19 structural patterns across suras.</summary>
public static class PatternEngine
{
    private const int M = 19;

    /// <summary>Run all pattern searches and return a combined report.</summary>
    public static PatternReport FindAll(QuranText q, List<SuraMetrics> suraMetrics)
    {
        var letterDisc = LetterDiscoveryEngine.FindAll(q);
        var suraRanges = SuraDiscoveryEngine.FindAll(suraMetrics);

        return new PatternReport(
            SuraPairPatterns:        FindSuraPairs(suraMetrics),
            CumulativeMilestones:    FindCumulativeMilestones(q),
            SuraArithmeticPatterns:  FindSuraArithmetic(suraMetrics),
            InitialedSuraLetters:    FindInitialedLetterPatterns(q),
            NovelPatterns:           FindNovel(q, suraMetrics),
            Discovery:               new DiscoveryReport(letterDisc, suraRanges)
        );
    }

    private static List<SuraPairPattern> FindSuraPairs(List<SuraMetrics> metrics)
    {
        var m       = metrics.ToDictionary(s => s.Sura);
        var results = new List<SuraPairPattern>();
        for (int n = 1; n <= 57; n++)
        {
            int p = 115 - n;
            if (p == n) continue;
            var (a, b) = (m[n], m[p]);
            int  vcSum = a.VerseCount   + b.VerseCount;
            int  lcSum = a.TotalLetters + b.TotalLetters;
            long avSum = a.TotalAbjad   + b.TotalAbjad;
            if (vcSum % M == 0 || lcSum % M == 0 || avSum % M == 0)
                results.Add(new SuraPairPattern(n, p, vcSum, lcSum, avSum));
        }
        return results;
    }

    private static List<CumulativeMilestone> FindCumulativeMilestones(QuranText q)
    {
        long cum        = 0;
        var  milestones = new List<CumulativeMilestone>();
        foreach (int s in Enumerable.Range(1, 114))
        {
            cum += q[s].Count;
            if (cum % M == 0)
                milestones.Add(new CumulativeMilestone(s, cum, cum / M));
        }
        return milestones;
    }

    private static List<SuraArithmeticPattern> FindSuraArithmetic(List<SuraMetrics> metrics)
    {
        var results = new List<SuraArithmeticPattern>();

        // Suras whose verse count is divisible by 19
        foreach (var sm in metrics.Where(s => s.VerseCount % M == 0))
            results.Add(new SuraArithmeticPattern($"S{sm.Sura} verse count ÷19", sm.VerseCount, 0));

        // Suras whose letter count is divisible by 19
        foreach (var sm in metrics.Where(s => s.TotalLetters % M == 0))
            results.Add(new SuraArithmeticPattern($"S{sm.Sura} letter count ÷19", sm.TotalLetters, 0));

        return results;
    }

    private static List<InitialedLetterPattern> FindInitialedLetterPatterns(QuranText q)
    {
        // For each initialed sura, check every Arabic letter for ÷19 count
        int[] initials = [2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,
                          36,38,40,41,42,43,44,45,46,50,68];

        var results = new List<InitialedLetterPattern>();
        foreach (int sura in initials)
        {
            foreach (char letter in ArabicNormalizer.Abjad.Keys)
            {
                int cnt = q[sura].Sum(v => v.Letters.Count(c => c == letter));
                if (cnt > 0 && cnt % M == 0)
                    results.Add(new InitialedLetterPattern(sura, letter, cnt, cnt / M));
            }
        }
        return results;
    }

    private static List<NovelPattern> FindNovel(QuranText q, List<SuraMetrics> metrics)
    {
        var results = new List<NovelPattern>();

        // Cumulative letter count divisible by 19 at each sura boundary
        long cumLc = 0;
        foreach (int s in Enumerable.Range(1, 114))
        {
            cumLc += q[s].Sum(v => v.LetterCount);
            if (cumLc % M == 0)
                results.Add(new NovelPattern(
                    $"NP-CLc-{s}",
                    $"Cumulative letter count through Sura {s} ÷19",
                    cumLc, 0, true));
        }

        // Sura-index × verse-count products divisible by 19
        foreach (var sm in metrics)
        {
            long product = (long)sm.Sura * sm.VerseCount;
            if (product % M == 0)
                results.Add(new NovelPattern(
                    $"NP-SxV-{sm.Sura}",
                    $"Sura {sm.Sura} × verse count = {product} ÷19",
                    product, 0, true));
        }

        return results;
    }
}
