using CsvHelper;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Whether a fact is a mathematical consequence of the two root axioms
/// (114 suras, 19-letter Bismillah) or genuinely requires counting the text.
/// </summary>
public enum FactTiers
{
    /// <summary>Follows automatically from: Quran has 114=6×19 suras, Bismillah has 19 letters.</summary>
    AxiomDerived = 0,
    /// <summary>Requires actually measuring the text; independent of the axioms.</summary>
    Independent = 1
}

/// <summary>Which dimension of the text is being measured.</summary>
public enum FactLayers
{
    Structural = 0,      // sura count, verse counts, positional ordering
    Textual = 1,         // Bismillah / word / character counts within passages
    LetterFrequency = 2, // specific letters counted inside their designated suras
    CorpusFrequency = 3, // letters measured across the entire Quran
    Volume = 4,          // total letter count of whole suras
    Abjad = 5,           // gematrical (abjad) values of words
    Semantic = 6,        // word frequencies in context
    Statistical = 7      // distributional / multi-fact aggregate patterns
}

/// <summary>Result of checking a single Code-19 physical fact.</summary>
/// <param name="IsAssertion">
/// False for investigative probes that record a measurement without asserting a claim.
/// Such results are excluded from pass/fail counts.
/// </param>
[CsvRecord]
public partial record FactResult(
    string    FactId,
    string    Description,
    string    Expected,
    string    Computed,
    bool      Passes,
    int?      Remainder,
    string    Notes,
    bool      DatasetSensitive,
    FactTiers  Tier  = FactTiers.Independent,
    FactLayers Layer = FactLayers.Textual,
    bool      IsAssertion = true
);
