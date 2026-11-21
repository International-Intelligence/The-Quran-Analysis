using System.Numerics;

namespace TheQuran.Analysis.Metrics;

/// <summary>Computed metrics for a sura, including Code-19 claim numbers.</summary>
public record SuraMetrics
{
    public int  Sura          { get; init; }
    public int  VerseCount    { get; init; }
    public int  TotalLetters  { get; init; }
    public int  TotalWords    { get; init; }
    public long TotalAbjad    { get; init; }

    public int VcMod19 { get; init; }
    public int LcMod19 { get; init; }
    public int AvMod19 { get; init; }

    /// <summary>Per-letter totals across all verses in this sura.</summary>
    public Dictionary<char, int> LetterTotals { get; init; } = [];

    /// <summary>C1: sura+verseNum concatenated for every verse, as one big integer.</summary>
    public BigInteger C1Number    { get; init; }
    public int        C1Remainder { get; init; }

    /// <summary>C2: sura once + letter_counts concatenated.</summary>
    public BigInteger C2Number    { get; init; }
    public int        C2Remainder { get; init; }

    /// <summary>C3: sura once + per verse: verseNum+lc+av concatenated.</summary>
    public BigInteger C3Number    { get; init; }
    public int        C3Remainder { get; init; }

    public bool C1Pass => C1Remainder == 0;
    public bool C2Pass => C2Remainder == 0;
    public bool C3Pass => C3Remainder == 0;
}
