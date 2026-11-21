namespace TheQuran.Analysis.Metrics;

/// <summary>Computed metrics for a single verse.</summary>
public record VerseMetrics
{
    public int    Sura             { get; init; }
    public int    Verse            { get; init; }
    public string Text             { get; init; } = "";
    public int    LetterCount      { get; init; }
    public int    WordCount        { get; init; }
    public long   AbjadValue       { get; init; }
    public int    LcMod19          { get; init; }
    public int    AvMod19          { get; init; }

    /// <summary>Per-letter frequency within this verse.</summary>
    public Dictionary<char, int> LetterFreq { get; init; } = [];

    public long CumulativeLc  { get; init; }
    public long CumulativeAv  { get; init; }
    public long CumulativeWc  { get; init; }
    public int  CumLcMod19    { get; init; }
    public int  CumAvMod19    { get; init; }

    /// <summary>Absolute index in the Quran (1–6236).</summary>
    public int QuranVerseIndex { get; init; }
}
