namespace TheQuran.Analysis.GoldenRatio;

/// <summary>Result of the sura position + verse count repeated/unique ratio analysis.</summary>
public record SuraSumRatioResult(
    int RepeatedSum,
    int UniqueSum,
    double Ratio,
    double Phi,
    double DeviationPercent,
    bool IsCloseToPhi);

/// <summary>Result of the even/odd sum identity check.</summary>
public record EvenOddIdentityResult(
    int EvenSumTotal,
    int OddSumTotal,
    int ExpectedEvenSum,   // 6236 = total verses
    int ExpectedOddSum,    // 6555 = sum(1..114)
    bool EvenMatches,
    bool OddMatches);

/// <summary>Result of the 57/57 median split check.</summary>
public record MedianSplitResult(
    int Boundary,
    int LongCount,      // verse count > boundary
    int ShortCount,     // verse count < boundary
    int AtBoundary,     // verse count == boundary
    bool IsExactSplit); // long == short == 57 && atBoundary == 0

/// <summary>Result of the 6×19 block symphony parity analysis.</summary>
public record BlockSymphonyResult(
    int BlockSize,
    List<BlockParityData> Blocks,
    bool AllPatternsHold);

/// <summary>Parity data for one block of 19 surahs.</summary>
public record BlockParityData(
    int BlockIndex,
    int SuraFrom,
    int SuraTo,
    int OddOdd,
    int EvenEven,
    int OddEven,
    int EvenOdd,
    int Homogeneous,    // O-O + E-E
    int Heterogeneous); // O-E + E-O

/// <summary>Fibonacci-related findings.</summary>
public record FibonacciAnalysisResult(
    List<int> FibonacciVerseCounts,          // verse counts that are Fibonacci numbers
    List<int> SurahsWithFibVerseCount,       // surah numbers whose verse count is Fibonacci
    double SurahVerseRatioMean,              // mean of consecutive surah verse count ratios
    List<(int SuraA, int SuraB, double Ratio)> ConsecutiveRatios,
    int FibVerseCountTotal);                 // total verses in surahs with Fibonacci verse counts

/// <summary>Combined report of all Golden Ratio / Fibonacci analyses.</summary>
public record GoldenRatioReport(
    SuraSumRatioResult SuraSumRatio,
    EvenOddIdentityResult EvenOddIdentity,
    MedianSplitResult MedianSplit,
    BlockSymphonyResult BlockSymphony,
    FibonacciAnalysisResult FibonacciAnalysis,
    PermutationTestResult PermutationTest);

/// <summary>Result of permutation testing for the golden ratio claim.</summary>
public record PermutationTestResult(
    int Trials,
    int CloserCount,
    double PValue,
    double ObservedDeviation,
    string Summary);
