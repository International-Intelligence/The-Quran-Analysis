using System.Linq;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.GoldenRatio;
using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.Tests;

[TestClass]
public class GoldenRatioEngineTests
{
    private QuranText _quran = null!;
    private List<SuraMetrics> _suraMetrics = null!;
    private int[] _verseCounts = null!;
    private int _totalVerses;

    [TestInitialize]
    public void Setup()
    {
        _quran = TestHelper.LoadQuran();
        (_, _suraMetrics) = MetricsEngine.ComputeAll(_quran);
        _verseCounts = Enumerable.Range(1, 114).Select(s => _quran.NumberedCount(s)).ToArray();
        _totalVerses = _verseCounts.Sum();
    }

    [TestMethod]
    public void SuraSumRatio_ComputesCorrectly()
    {
        var result = GoldenRatioEngine.ComputeSuraSumRatio(_verseCounts);

        Assert.IsTrue(result.UniqueSum > 0);
        Assert.IsTrue(result.Ratio > 1.5 && result.Ratio < 1.7,
            $"Ratio {result.Ratio:F6} should be near φ (1.618)");
        Assert.IsTrue(result.DeviationPercent < 1.0,
            $"Deviation {result.DeviationPercent:F4}% should be < 1%");
        Console.WriteLine($"RepeatedSum={result.RepeatedSum}, UniqueSum={result.UniqueSum}, " +
                          $"Ratio={result.Ratio:F6}, φ={result.Phi}, Dev={result.DeviationPercent:F4}%");
    }

    [TestMethod]
    public void EvenOddIdentity_MatchesExpected()
    {
        var result = GoldenRatioEngine.ComputeEvenOddIdentity(_verseCounts, _totalVerses);

        Assert.AreEqual(_totalVerses, result.EvenSumTotal, "Even sums should equal total verses");
        Assert.AreEqual(6555, result.OddSumTotal, "Odd sums should equal 6555");
        Assert.IsTrue(result.EvenMatches);
        Assert.IsTrue(result.OddMatches);
    }

    [TestMethod]
    public void MedianSplit_IsExact57_57()
    {
        var result = GoldenRatioEngine.ComputeMedianSplit(_verseCounts);

        Assert.AreEqual(57, result.LongCount);
        Assert.AreEqual(57, result.ShortCount);
        Assert.AreEqual(0, result.AtBoundary);
        Assert.IsTrue(result.IsExactSplit);
    }

    [TestMethod]
    public void BlockSymphony_HasSixBlocks()
    {
        var result = GoldenRatioEngine.ComputeBlockSymphony(_verseCounts);

        Assert.AreEqual(6, result.Blocks.Count);
        foreach (var block in result.Blocks)
        {
            Assert.AreEqual(19, block.OddOdd + block.EvenEven + block.OddEven + block.EvenOdd,
                $"Block {block.BlockIndex} should have 19 surahs");
        }
    }

    [TestMethod]
    public void FibonacciAnalysis_FindsSurahs()
    {
        var result = GoldenRatioEngine.ComputeFibonacciAnalysis(_verseCounts);

        Assert.IsTrue(result.SurahsWithFibVerseCount.Count > 0,
            "Some surahs should have Fibonacci-numbered verse counts");
        Assert.IsTrue(result.FibonacciVerseCounts.Count == result.SurahsWithFibVerseCount.Count);
        Console.WriteLine($"Fibonacci surahs: [{string.Join(", ", result.SurahsWithFibVerseCount)}]");
        Console.WriteLine($"Fibonacci verse counts: [{string.Join(", ", result.FibonacciVerseCounts)}]");
    }

    [TestMethod]
    public void PermutationTest_ExtremelySignificant()
    {
        var result = GoldenRatioEngine.RunPermutationTest(_verseCounts, trials: 10_000);

        Assert.IsTrue(result.CloserCount < 100,
            $"Should have very few closer matches, got {result.CloserCount}/{result.Trials}");
        Assert.IsTrue(result.PValue < 0.01,
            $"p-value {result.PValue:F6} should be < 0.01");
        Console.WriteLine(result.Summary);
    }

    [TestMethod]
    public void AnalyzeAll_ProducesCompleteReport()
    {
        var report = GoldenRatioEngine.AnalyzeAll(_quran, _suraMetrics);

        Assert.IsNotNull(report.SuraSumRatio);
        Assert.IsNotNull(report.EvenOddIdentity);
        Assert.IsNotNull(report.MedianSplit);
        Assert.IsNotNull(report.BlockSymphony);
        Assert.IsNotNull(report.FibonacciAnalysis);
        Assert.IsNotNull(report.PermutationTest);
    }
}
