using ISynergy.Framework.Mathematics.Functions;
using TheQuran.Analysis.Metrics;
using TheQuran.Analysis.WordAnalysis;

namespace TheQuran.Analysis.Patterns;

/// <summary>Statistical tests for mod-19 patterns.</summary>
public static class StatisticsEngine
{
    /// <summary>Run all statistical tests and return a combined summary.</summary>
    public static StatisticsReport RunAll(List<SuraMetrics> suras, List<WordStats> words)
    {
        return new StatisticsReport(
            LcResidues:   TestResidueUniformity(suras.Select(s => s.LcMod19), "Sura letter count mod-19"),
            VcResidues:   TestResidueUniformity(suras.Select(s => s.VcMod19), "Sura verse count mod-19"),
            WordBias:     TestWordFrequencyBias(words)
        );
    }

    /// <summary>
    /// Chi-squared test for uniformity of mod-19 residue distribution.
    /// H₀: residues are uniformly distributed over {0,…,18}.
    /// </summary>
    public static ChiSquaredResult TestResidueUniformity(
        IEnumerable<int> measurements, string label)
    {
        var observed = new int[19];
        int total    = 0;
        foreach (int m in measurements)
        {
            observed[((m % 19) + 19) % 19]++;
            total++;
        }
        double expected = total / 19.0;
        double chi2     = observed.Sum(o => Math.Pow(o - expected, 2) / expected);
        double pValue   = 1.0 - Gamma.LowerIncomplete(9.0, chi2 / 2.0);
        return new ChiSquaredResult(label, chi2, 18, pValue, pValue < 0.05);
    }

    /// <summary>
    /// Binomial test: are div-19 word frequencies more common than 1/19?
    /// Includes only words with count ≥ 19.
    /// </summary>
    public static BinomialTestResult TestWordFrequencyBias(List<WordStats> wordStats)
    {
        var eligible = wordStats.Where(w => w.Count >= 19).ToList();
        int k        = eligible.Count(w => w.CountDivisibleBy19);
        int n        = eligible.Count;
        double p0    = 1.0 / 19.0;
        double mu    = n * p0;
        double sigma = Math.Sqrt(n * p0 * (1 - p0));
        double z     = sigma > 0 ? (k - mu) / sigma : 0;
        return new BinomialTestResult(n, k, mu, k / mu, z, Math.Abs(z) > 1.96);
    }
}

/// <summary>Chi-squared uniformity test result.</summary>
public record ChiSquaredResult(
    string Label,
    double Chi2,
    int    DegreesOfFreedom,
    double PValue,
    bool   SignificantlyNonUniform
);

/// <summary>Binomial frequency-bias test result.</summary>
public record BinomialTestResult(
    int    N,
    int    K,
    double Expected,
    double ObservedToExpectedRatio,
    double ZScore,
    bool   SignificantBias
);

/// <summary>Combined statistics report.</summary>
public record StatisticsReport(
    ChiSquaredResult  LcResidues,
    ChiSquaredResult  VcResidues,
    BinomialTestResult WordBias
);
