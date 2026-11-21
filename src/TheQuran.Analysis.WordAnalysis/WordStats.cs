using CsvHelper;

namespace TheQuran.Analysis.WordAnalysis;

/// <summary>Frequency and abjad statistics for a single normalised Arabic word.</summary>
[CsvRecord]
public partial record WordStats(
    string Word,
    int    Count,
    int    CountMod19,
    long   AbjadValue,
    int    AbjadMod19,
    int    FirstSura,
    int    FirstVerse,
    int    LastSura,
    int    LastVerse,
    bool   CountDivisibleBy19,
    bool   AbjadDivisibleBy19
);
