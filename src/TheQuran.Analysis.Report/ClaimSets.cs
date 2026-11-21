using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// The two claim sets the reports are built from.
/// </summary>
public enum ClaimEdition
{
    /// <summary>Claims published by Rashad Khalifa, measured against our text.</summary>
    Khalifa,

    /// <summary>Claims originated by this project, measured against our text.</summary>
    Project,
}

/// <summary>
/// Splits the checked claims into the two editions and groups them for the report.
/// </summary>
public static class ClaimSets
{
    // Khalifa's own published claims: his numbered facts (F01–F34) and the FX extras,
    // plus the 9:128–129 thesis his whole system rests on.
    private static readonly HashSet<string> KhalifaPrefixes = ["F", "A"];

    // Findings this project originated: the novel N-series, the concatenation search,
    // the site claims transcribed for comparison, and the PDF claim sheet.
    private static readonly HashSet<string> ProjectPrefixes = ["N", "SC", "P"];

    public static bool IsKhalifa(string factId) =>
        KhalifaPrefixes.Any(p => factId.StartsWith(p, StringComparison.Ordinal));

    public static bool IsProject(string factId) =>
        ProjectPrefixes.Any(p => factId.StartsWith(p, StringComparison.Ordinal));

    public static IReadOnlyList<FactResult> For(ClaimEdition edition, IReadOnlyList<FactResult> facts) =>
        facts.Where(f => edition == ClaimEdition.Khalifa ? IsKhalifa(f.FactId) : IsProject(f.FactId))
             .ToList();

    /// <summary>Families of the Khalifa edition, in report order.</summary>
    public static readonly (string Key, string Title, string Blurb)[] KhalifaFamilies =
    [
        ("A", "The 9:128–129 thesis",
            "The claim that two verses were added to Sura 9 — the foundation the rest of the system stands on."),
        ("F", "Khalifa's numbered facts",
            "F01–F34 plus the FX extras: the Bismillah, Sura 96, the divine names, and the muqattaʿāt letter sets."),
    ];

    /// <summary>Families of the project edition, in report order.</summary>
    public static readonly (string Key, string Title, string Blurb)[] ProjectFamilies =
    [
        ("N", "Novel findings",
            "N01–N25: word counts, letter counts, abjad values and sura volumes found by this project."),
        ("NC", "Numerical concatenations",
            "NC01–NC15: the whole Quran's verse structure written as one large integer."),
        ("SC", "Site claims",
            "SC01–SC06: claims transcribed from the reproducible-miracle site for comparison."),
        ("P", "Claim-sheet findings",
            "P01–P10: calendar words, prayer, and name-letter claims from the circulated claim sheet."),
    ];

    public static (string Key, string Title, string Blurb)[] FamiliesOf(ClaimEdition edition) =>
        edition == ClaimEdition.Khalifa ? KhalifaFamilies : ProjectFamilies;

    public static string Of(ClaimEdition edition, string factId)
    {
        foreach (var (key, _, _) in FamiliesOf(edition))
            if (factId.StartsWith(key, StringComparison.Ordinal))
                return key;
        return FamiliesOf(edition)[0].Key;
    }

    private static readonly Dictionary<FactLayers, string> LayerLabels = new()
    {
        [FactLayers.Structural] = "Structure",
        [FactLayers.Textual] = "Text",
        [FactLayers.LetterFrequency] = "Letters",
        [FactLayers.CorpusFrequency] = "Corpus",
        [FactLayers.Volume] = "Volume",
        [FactLayers.Abjad] = "Abjad",
        [FactLayers.Semantic] = "Words",
        [FactLayers.Statistical] = "Aggregate",
    };

    public static IEnumerable<(string Label, IReadOnlyList<FactResult> Facts)> Dimensions(
        IReadOnlyList<FactResult> facts)
    {
        foreach (var tier in Enum.GetValues<FactTiers>())
        {
            var subset = facts.Where(f => f.Tier == tier).ToList();
            if (subset.Count > 0)
                yield return ($"Tier — {tier}", subset);
        }

        foreach (var layer in Enum.GetValues<FactLayers>())
        {
            var subset = facts.Where(f => f.Layer == layer).ToList();
            if (subset.Count > 0)
                yield return ($"Layer — {LayerLabels[layer]}", subset);
        }
    }
}
