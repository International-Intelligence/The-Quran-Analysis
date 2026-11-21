namespace TheQuran.Analysis.Patterns;

/// <summary>A mirror sura-pair (n, 115-n) where at least one combined metric is ÷19.</summary>
public record SuraPairPattern(
    int  SuraA,
    int  SuraB,
    int  VcSum,
    int  LcSum,
    long AvSum)
{
    public bool VcDiv19 => VcSum % 19 == 0;
    public bool LcDiv19 => LcSum % 19 == 0;
    public bool AvDiv19 => AvSum % 19 == 0;
}

/// <summary>A sura that completes a cumulative verse-count multiple of 19.</summary>
public record CumulativeMilestone(int Sura, long CumulativeVerses, long Multiple);

/// <summary>Arithmetic pattern found across sura metrics.</summary>
public record SuraArithmeticPattern(string Description, int Value, int Remainder);

/// <summary>A letter in an initialed sura whose count is ÷19.</summary>
public record InitialedLetterPattern(int Sura, char Letter, int Count, int Multiple);

/// <summary>A novel pattern not in the original Khalifa list.</summary>
public record NovelPattern(string Id, string Description, long Value, int Remainder, bool Passes);

/// <summary>Combined result of all pattern searches.</summary>
public record PatternReport(
    List<SuraPairPattern>         SuraPairPatterns,
    List<CumulativeMilestone>     CumulativeMilestones,
    List<SuraArithmeticPattern>   SuraArithmeticPatterns,
    List<InitialedLetterPattern>  InitialedSuraLetters,
    List<NovelPattern>            NovelPatterns,
    DiscoveryReport               Discovery
);

// ---------------------------------------------------------------------------
// Letter discovery record types (LetterDiscoveryEngine output)
// ---------------------------------------------------------------------------

/// <summary>A single letter in one sura whose count is ÷19.</summary>
public record LetterSuraPattern(char Letter, int Sura, int Count, int Multiple);

/// <summary>A single letter across a consecutive sura range whose total is ÷19.</summary>
public record LetterRangePattern(char Letter, int SuraFrom, int SuraTo, int RangeLen, int Count, int Multiple);

/// <summary>Two letters combined in one sura whose total is ÷19.</summary>
public record LetterPairSuraPattern(
    char LetterA, char LetterB,
    int Sura, int CountA, int CountB, int Combined, int Multiple);

/// <summary>A letter across a named sura group whose total is ÷19.</summary>
public record LetterGroupPattern(char Letter, string GroupName, int SuraCount, int Count, int Multiple);

/// <summary>All letter-based divisibility-by-19 discoveries.</summary>
public record LetterDiscovery(
    List<LetterSuraPattern>     SingleSura,
    List<LetterRangePattern>    Ranges,
    List<LetterPairSuraPattern> Pairs,
    List<LetterGroupPattern>    Groups);

// ---------------------------------------------------------------------------
// Sura-range discovery record types (SuraDiscoveryEngine output)
// ---------------------------------------------------------------------------

/// <summary>A metric (verses/letters/words/abjad) across a consecutive sura range that is ÷19.</summary>
public record SuraRangePattern(string Metric, int SuraFrom, int SuraTo, int RangeLen, long Value, long Multiple);

/// <summary>Combined letter and sura-range discovery results.</summary>
public record DiscoveryReport(LetterDiscovery Letters, List<SuraRangePattern> SuraRanges);

// ---------------------------------------------------------------------------
// Composite letter analysis (CompositeLetterEngine output)
// ---------------------------------------------------------------------------

/// <summary>A multi-letter combination across a named sura group whose total is ÷19.</summary>
public record CompositeLetterResult(
    string Combination,  // "ا+ل+م"
    string Group,        // "ALM-6"
    int    GroupSize,    // number of suras in group
    long   Total,
    long   Multiple,
    bool   Passes);

// ---------------------------------------------------------------------------
// Verse-level divisibility (VerseDiscoveryEngine output)
// ---------------------------------------------------------------------------

/// <summary>A verse where at least one metric (lc, wc, av) is divisible by 19.</summary>
public record VerseHit(
    int  Sura,  int  Verse,
    int  Lc,    int  Wc,    long Av,
    bool LcDiv19, bool WcDiv19, bool AvDiv19);

// ---------------------------------------------------------------------------
// Statistical null model (NullModelEngine output)
// ---------------------------------------------------------------------------

/// <summary>Expected vs actual count of ÷19 hits for a category of checks.</summary>
public record NullModelRow(
    string CheckType,
    long   TotalChecks,
    long   NonZeroChecks,
    long   ActualDiv19,
    double ExpectedDiv19,   // ≈ NonZeroChecks / 19
    double Ratio);          // ActualDiv19 / ExpectedDiv19

// ---------------------------------------------------------------------------
// Per-letter statistics (LetterStatsEngine output)
// ---------------------------------------------------------------------------

/// <summary>Distribution statistics for one letter across all 114 suras.</summary>
public record LetterStat(
    char   Letter,
    int    AbjadValue,
    double Mean,
    double StdDev,
    int    Min,
    int    Max,
    int    SurasWithCount, // suras where count > 0
    int    SurasDiv19,     // suras where count > 0 && count % 19 == 0
    long   TotalInQuran);
