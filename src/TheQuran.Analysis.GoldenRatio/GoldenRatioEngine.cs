using TheQuran.Analysis.Core;
using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.GoldenRatio;

/// <summary>Analyses Quranic structure for golden ratio (φ) and Fibonacci patterns.</summary>
public static class GoldenRatioEngine
{
    /// <summary>The golden ratio φ ≈ 1.6180339887.</summary>
    private static readonly double Phi = (1.0 + Math.Sqrt(5.0)) / 2.0;

    // Fibonacci numbers up to 300 (covers all possible surah/verse values)
    private static readonly HashSet<int> FibonacciNumbers = GenerateFibonacciUpTo(300);

    /// <summary>Run all golden ratio and Fibonacci analyses.</summary>
    public static GoldenRatioReport AnalyzeAll(QuranText quran, List<SuraMetrics> suraMetrics)
    {
        // Use numbered verse counts only (exclude unnumbered Bismillahs at verse 0)
        int[] verseCounts = Enumerable.Range(1, 114).Select(s => quran.NumberedCount(s)).ToArray();
        int totalVerses = verseCounts.Sum();

        return new GoldenRatioReport(
            SuraSumRatio: ComputeSuraSumRatio(verseCounts),
            EvenOddIdentity: ComputeEvenOddIdentity(verseCounts, totalVerses),
            MedianSplit: ComputeMedianSplit(verseCounts),
            BlockSymphony: ComputeBlockSymphony(verseCounts),
            FibonacciAnalysis: ComputeFibonacciAnalysis(verseCounts),
            PermutationTest: RunPermutationTest(verseCounts, trials: 100_000)
        );
    }

    /// <summary>
    /// Compute the ratio of repeated to unique (position + verseCount) sums.
    /// Claim: this ratio approximates the golden ratio φ ≈ 1.618.
    /// </summary>
    public static SuraSumRatioResult ComputeSuraSumRatio(int[] verseCounts)
    {
        var sums = new int[verseCounts.Length];
        var frequencies = new Dictionary<int, int>();

        for (int i = 0; i < verseCounts.Length; i++)
        {
            sums[i] = (i + 1) + verseCounts[i];
            frequencies[sums[i]] = frequencies.GetValueOrDefault(sums[i]) + 1;
        }

        int repeatedSum = 0, uniqueSum = 0;
        for (int i = 0; i < verseCounts.Length; i++)
        {
            if (frequencies[sums[i]] > 1)
                repeatedSum += sums[i];
            else
                uniqueSum += sums[i];
        }

        double ratio = uniqueSum > 0 ? (double)repeatedSum / uniqueSum : 0;
        double deviation = Math.Abs(ratio - Phi) / Phi * 100;

        return new SuraSumRatioResult(
            RepeatedSum: repeatedSum,
            UniqueSum: uniqueSum,
            Ratio: ratio,
            Phi: Phi,
            DeviationPercent: deviation,
            IsCloseToPhi: deviation < 0.1);
    }

    /// <summary>
    /// Check the even-sum identity over the values (sura number + verse count):
    /// the sum of the values that are even numbers should equal the total verse count (6236 in the book method);
    /// the sum of the values that are odd numbers should equal 6555 (sum of 1..114). These are one fact: the sum
    /// of all 114 values is 6555 + total verses.
    /// </summary>
    public static EvenOddIdentityResult ComputeEvenOddIdentity(int[] verseCounts, int totalVerses)
    {
        int evenSum = 0, oddSum = 0;

        for (int i = 0; i < verseCounts.Length; i++)
        {
            int sum = (i + 1) + verseCounts[i];
            if (sum % 2 == 0)
                evenSum += sum;
            else
                oddSum += sum;
        }

        int expectedEven = totalVerses; // total verses from the data
        const int expectedOdd = 6555;   // sum 1..114 = 114*115/2

        return new EvenOddIdentityResult(
            EvenSumTotal: evenSum,
            OddSumTotal: oddSum,
            ExpectedEvenSum: expectedEven,
            ExpectedOddSum: expectedOdd,
            EvenMatches: evenSum == expectedEven,
            OddMatches: oddSum == expectedOdd);
    }

    /// <summary>
    /// Check the 57/57 median split: 57 surahs above 39 verses,
    /// 57 surahs below 39 verses, zero at exactly 39.
    /// </summary>
    public static MedianSplitResult ComputeMedianSplit(int[] verseCounts, int boundary = 39)
    {
        int above = 0, below = 0, at = 0;

        foreach (var vc in verseCounts)
        {
            if (vc > boundary) above++;
            else if (vc < boundary) below++;
            else at++;
        }

        return new MedianSplitResult(
            Boundary: boundary,
            LongCount: above,
            ShortCount: below,
            AtBoundary: at,
            IsExactSplit: above == 57 && below == 57 && at == 0);
    }

    /// <summary>
    /// 6×19 block symphony: divide 114 surahs into 6 blocks of 19.
    /// For each block, count parity combinations of (position % 2, verseCount % 2).
    /// </summary>
    public static BlockSymphonyResult ComputeBlockSymphony(int[] verseCounts, int blockSize = 19)
    {
        int numBlocks = verseCounts.Length / blockSize; // 6
        var blocks = new List<BlockParityData>();
        bool allHold = true;

        for (int b = 0; b < numBlocks; b++)
        {
            int start = b * blockSize + 1;
            int end = (b + 1) * blockSize;
            int oo = 0, ee = 0, oe = 0, eo = 0;

            for (int i = b * blockSize; i < (b + 1) * blockSize; i++)
            {
                int pos = i + 1;
                bool posOdd = pos % 2 == 1;
                bool vcOdd = verseCounts[i] % 2 == 1;

                if (posOdd && vcOdd) oo++;
                else if (!posOdd && !vcOdd) ee++;
                else if (posOdd && !vcOdd) oe++;
                else eo++;
            }

            int homo = oo + ee;
            int hetero = oe + eo;

            blocks.Add(new BlockParityData(b + 1, start, end, oo, ee, oe, eo, homo, hetero));

            // Check the alternating homo/hetero pattern
            // Block 1,3,5 should be homogeneous > heterogeneous; Block 2,4,6 the reverse
            if (b % 2 == 0)
                allHold &= homo >= hetero;
            else
                allHold &= hetero >= homo;
        }

        return new BlockSymphonyResult(blockSize, blocks, allHold);
    }

    /// <summary>
    /// Analyse Fibonacci patterns in surah verse counts.
    /// </summary>
    public static FibonacciAnalysisResult ComputeFibonacciAnalysis(int[] verseCounts)
    {
        var fibVcs = new List<int>();
        var surahsWithFib = new List<int>();
        var ratios = new List<(int, int, double)>();
        int fibTotal = 0;

        for (int i = 0; i < verseCounts.Length; i++)
        {
            int vc = verseCounts[i];
            if (FibonacciNumbers.Contains(vc))
            {
                fibVcs.Add(vc);
                surahsWithFib.Add(i + 1);
                fibTotal += vc;
            }

            // Consecutive surah verse count ratios
            if (i > 0)
            {
                int prev = verseCounts[i - 1];
                double ratio = prev > 0 ? (double)vc / prev : 0;
                ratios.Add((i, i + 1, ratio));
            }
        }

        double meanRatio = ratios.Count > 0 ? ratios.Average(r => r.Item3) : 0;

        return new FibonacciAnalysisResult(
            FibonacciVerseCounts: fibVcs,
            SurahsWithFibVerseCount: surahsWithFib,
            SurahVerseRatioMean: meanRatio,
            ConsecutiveRatios: ratios,
            FibVerseCountTotal: fibTotal);
    }

    /// <summary>
    /// Permutation test: shuffle verse counts among positions and count how many
    /// times the shuffled repeated/unique ratio is closer to φ than the observed.
    /// </summary>
    public static PermutationTestResult RunPermutationTest(int[] verseCounts, int trials = 100_000)
    {
        var observed = ComputeSuraSumRatio(verseCounts);
        double obsDeviation = observed.DeviationPercent;

        var rng = new Random(42); // fixed seed for reproducibility
        int closer = 0;
        var vc = (int[])verseCounts.Clone();

        for (int t = 0; t < trials; t++)
        {
            // Fisher-Yates shuffle
            for (int i = vc.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (vc[i], vc[j]) = (vc[j], vc[i]);
            }

            // Compute same metric on shuffled data (inline for speed)
            var sums = new int[vc.Length];
            var freqs = new Dictionary<int, int>();
            for (int i = 0; i < vc.Length; i++)
            {
                sums[i] = (i + 1) + vc[i];
                freqs[sums[i]] = freqs.GetValueOrDefault(sums[i]) + 1;
            }

            int rep = 0, uniq = 0;
            for (int i = 0; i < vc.Length; i++)
            {
                if (freqs[sums[i]] > 1) rep += sums[i];
                else uniq += sums[i];
            }

            if (uniq > 0)
            {
                double ratio = (double)rep / uniq;
                double dev = Math.Abs(ratio - Phi) / Phi * 100;
                if (dev < obsDeviation) closer++;
            }
        }

        double pValue = (double)closer / trials;

        return new PermutationTestResult(
            Trials: trials,
            CloserCount: closer,
            PValue: pValue,
            ObservedDeviation: obsDeviation,
            Summary: $"{closer}/{trials} shuffles closer to φ (p = {pValue:F6})");
    }

    private static HashSet<int> GenerateFibonacciUpTo(int max)
    {
        var fib = new HashSet<int> { 0, 1 };
        int a = 0, b = 1;
        while (true)
        {
            int next = a + b;
            if (next > max) break;
            fib.Add(next);
            a = b;
            b = next;
        }
        return fib;
    }
}
