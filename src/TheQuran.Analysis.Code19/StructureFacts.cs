using System.Globalization;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.GoldenRatio;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Structure claims G01–G10: the golden-ratio ratio and the sum identities of sura numbers and verse counts
/// (measured by <see cref="GoldenRatioEngine"/>), the 57/57 median split, the 6×19 parity pattern, a Fibonacci
/// probe, and the structure claims of quranic-miracles.com (16:18, and the sums of verse numbers).
/// <para>
/// Verse counts are numbered verses only, taken from each version (<see cref="QuranText.NumberedCount"/>). The
/// verse-0 Bismillahs are not numbered, so versions A and B have the same counts, and so do C and D. The
/// verse-number sums (G08–G10) add the verse numbers; a verse-0 Bismillah adds 0.
/// </para>
/// </summary>
public static class StructureFacts
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static readonly double Phi = (1.0 + Math.Sqrt(5.0)) / 2.0;

    /// <summary>All structure claims and probes, in identifier order.</summary>
    public static List<FactResult> CheckAll(QuranText q) =>
    [
        G01_GoldenRatioSuraSums(q),
        G02_EvenSumsEqualTotalVerses(q),
        G03_OddSumsEqual6555(q),
        G04_MedianSplit57(q),
        G05_BlockParityPattern(q),
        G06_FibonacciProbe(q),
        G07_Verse16v18Probe(),
        G08_VerseNumberTotal(q),
        G09_OddVerseNumberSum(q),
        G10_EvenVerseNumberSum(q),
    ];

    /// <summary>Numbered verse count of each sura 1–114 in the version.</summary>
    public static int[] VerseCounts(QuranText q) =>
        Enumerable.Range(1, 114).Select(s => q.NumberedCount(s)).ToArray();

    /// <summary>G01: the repeated/unique ratio of (sura number + verse count) is within 0.1% of φ.</summary>
    public static FactResult G01_GoldenRatioSuraSums(QuranText q)
    {
        var vc = VerseCounts(q);
        var r = GoldenRatioEngine.ComputeSuraSumRatio(vc);
        var perm = GoldenRatioEngine.RunPermutationTest(vc, 100_000);
        return new FactResult(
            "G01",
            "The ratio of repeated to unique sums of (sura number + numbered verse count) is within 0.1% of the golden " +
            "ratio φ = 1.6180. The metric is the engine's choice and is not corrected for.",
            "within 0.1% of 1.6180",
            $"{r.Ratio.ToString("F4", Inv)}, {r.DeviationPercent.ToString("F3", Inv)}% from φ",
            r.IsCloseToPhi,
            null,
            $"repeated sum {r.RepeatedSum}, unique sum {r.UniqueSum}. Shuffle test (seed 42, 100,000 shuffles): " +
            $"{perm.CloserCount} shuffles closer to φ, p = {perm.PValue.ToString("F6", Inv)}. The shuffle keeps the same " +
            "metric and so does not correct for its choice.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G02: the sum of the (sura + verse count) values that are even equals the total verse count.</summary>
    public static FactResult G02_EvenSumsEqualTotalVerses(QuranText q)
    {
        var vc = VerseCounts(q);
        int total = vc.Sum();
        var e = GoldenRatioEngine.ComputeEvenOddIdentity(vc, total);
        return new FactResult(
            "G02",
            "The sum of the (sura number + numbered verse count) values that are even equals the total number of " +
            "numbered verses.",
            "6236 (total verses)",
            $"{e.EvenSumTotal} (total {total})",
            e.EvenMatches,
            null,
            "Same fact as G03: the sum of all 114 values is 6555 + total, so the even sum equals the total exactly when " +
            "the odd sum is 6555.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G03: the sum of the odd (sura + verse count) values equals 6555 = 1 + … + 114.</summary>
    public static FactResult G03_OddSumsEqual6555(QuranText q)
    {
        var vc = VerseCounts(q);
        var e = GoldenRatioEngine.ComputeEvenOddIdentity(vc, vc.Sum());
        return new FactResult(
            "G03",
            "The sum of the (sura number + numbered verse count) values that are odd equals 6555 (the sum 1 + … + 114).",
            "6555",
            e.OddSumTotal.ToString(Inv),
            e.OddMatches,
            null,
            "One fact with G02 (see its note).",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G04: 57 suras have more than 39 numbered verses, 57 fewer, and none exactly 39.</summary>
    public static FactResult G04_MedianSplit57(QuranText q)
    {
        var m = GoldenRatioEngine.ComputeMedianSplit(VerseCounts(q));
        return new FactResult(
            "G04",
            "57 suras have more than 39 numbered verses, 57 have fewer, and none has exactly 39.",
            "57 / 57 / 0",
            $"{m.LongCount} / {m.ShortCount} / {m.AtBoundary}",
            m.IsExactSplit,
            null,
            "Counts are of numbered verses. Sura 9 has 129 numbered verses in versions A and B and 127 in C and D, " +
            "and stays above 39 in both.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>
    /// G05: the six blocks of 19 suras. Within a block a sura is homogeneous when its position and its verse count
    /// have the same parity, heterogeneous otherwise. Blocks 1, 3, 5 have homogeneous ≥ heterogeneous; 2, 4, 6 the reverse.
    /// </summary>
    public static FactResult G05_BlockParityPattern(QuranText q)
    {
        var b = GoldenRatioEngine.ComputeBlockSymphony(VerseCounts(q));
        string computed = string.Join("; ", b.Blocks.Select(x =>
            $"{x.BlockIndex}: {x.Homogeneous}/{x.Heterogeneous}"));
        return new FactResult(
            "G05",
            "Six blocks of 19 suras. In each block a sura is homogeneous when its position and its numbered verse count " +
            "have the same parity, heterogeneous otherwise. Blocks 1, 3, 5 have homogeneous ≥ heterogeneous; blocks 2, 4, 6 " +
            "have heterogeneous ≥ homogeneous.",
            "pattern holds in all six blocks",
            computed + " (homogeneous/heterogeneous)",
            b.AllPatternsHold,
            null,
            "The engine's definition, stated in full in the claim. The pattern is read off after the blocks are fixed, " +
            "so it is a choice among several block and parity patterns that could be read.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G06: probe. The suras whose verse count is a Fibonacci number.</summary>
    public static FactResult G06_FibonacciProbe(QuranText q)
    {
        var f = GoldenRatioEngine.ComputeFibonacciAnalysis(VerseCounts(q));
        int n = f.SurahsWithFibVerseCount.Count;
        return new FactResult(
            "G06",
            "Probe: suras whose numbered verse count is a Fibonacci number (engine list up to 300).",
            "n/a (probe)",
            $"{n} suras; verse counts {string.Join(", ", f.FibonacciVerseCounts)}",
            false,
            null,
            $"Under the engine's shuffle the multiset of verse counts is unchanged, so the expected count equals the " +
            $"observed {n}. The shuffle test cannot say anything about this count.",
            false,
            FactTiers.Independent,
            FactLayers.Structural,
            IsAssertion: false);
    }

    /// <summary>G07: probe. 16:18 is a verse reference, not a number in the text.</summary>
    public static FactResult G07_Verse16v18Probe() =>
        new(
            "G07",
            "Probe: the verse reference 16:18 is said to match the golden ratio (quranic-miracles.com, mathematical page). " +
            "A verse reference is not a number in the text; this row records the arithmetic only.",
            "n/a (not a claim about the text)",
            $"16/18 = {(16.0 / 18.0).ToString("F4", Inv)}; 18/16 = {(18.0 / 16.0).ToString("F4", Inv)}; φ = {Phi.ToString("F4", Inv)}",
            false,
            null,
            "Neither ratio is φ. Reaching 1.618 needs the colon read as a decimal point and a digit dropped. The verse " +
            "(16:18) is about the impossibility of counting God's favours.",
            false,
            FactTiers.Independent,
            FactLayers.Structural,
            IsAssertion: false);

    /// <summary>G08: the sum of all verse numbers (1 + 2 + … + n per sura) is 333,667.</summary>
    public static FactResult G08_VerseNumberTotal(QuranText q)
    {
        long sum = q.NumberedVerses.Sum(v => (long)v.Number);
        return new FactResult(
            "G08",
            "The sum of all verse numbers, 1 + 2 + … + n over every sura, is 333,667 (quranic-miracles.com, mathematical page).",
            "333,667",
            sum.ToString("N0", Inv),
            sum == 333_667,
            null,
            "Arithmetic on the verse counts. It holds where 9:128–129 are kept and fails where they are removed (C and D).",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G09: the sum of the odd verse numbers is 6,236 (the site's claim).</summary>
    public static FactResult G09_OddVerseNumberSum(QuranText q)
    {
        long odd = q.NumberedVerses.Where(v => v.Number % 2 == 1).Sum(v => (long)v.Number);
        long even = q.NumberedVerses.Where(v => v.Number % 2 == 0).Sum(v => (long)v.Number);
        return new FactResult(
            "G09",
            "The sum of the odd verse numbers equals 6,236, the total number of verses (quranic-miracles.com, mathematical page).",
            "6,236",
            odd.ToString("N0", Inv),
            odd == 6236,
            null,
            $"Measured difference from the even sum (G10): {(odd - even).ToString("N0", Inv)}. The site's two sums cannot both " +
            "be 6,236, because together they make the total of G08.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }

    /// <summary>G10: the sum of the even verse numbers is 6,236 (the site's claim).</summary>
    public static FactResult G10_EvenVerseNumberSum(QuranText q)
    {
        long even = q.NumberedVerses.Where(v => v.Number % 2 == 0).Sum(v => (long)v.Number);
        return new FactResult(
            "G10",
            "The sum of the even verse numbers equals 6,236, the total number of verses (quranic-miracles.com, mathematical page).",
            "6,236",
            even.ToString("N0", Inv),
            even == 6236,
            null,
            "See G09 for the odd sum and the difference.",
            false,
            FactTiers.Independent,
            FactLayers.Structural);
    }
}
