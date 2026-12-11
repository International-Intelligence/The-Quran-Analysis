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
/// Splits the claims into the two editions and groups them into families for the report.
/// </summary>
public static class ClaimSets
{
    /// <summary>The concatenation family (NC01–NC15). It shares the prefix N with the novel findings.</summary>
    public const string ConcatenationFamily = "NC";

    /// <summary>The novel-findings family (N01–N25), excluding the concatenations.</summary>
    public const string NovelFamily = "N";

    /// <summary>Site claims (SC01–SC06).</summary>
    public const string SiteFamily = "SC";

    /// <summary>Golden-ratio and structure claims (G01–G10).</summary>
    public const string StructureFamily = "G";

    /// <summary>Word-count claims (W01–W17).</summary>
    public const string WordFamily = "W";

    /// <summary>Claim-sheet claims (P01–P10).</summary>
    public const string ClaimSheetFamily = "P";

    // Khalifa's own published claims: the 9:128–129 thesis (A), his numbered facts and the FX extras (F).
    private static readonly string[] KhalifaPrefixes = ["F", "A"];

    // Findings this project originated (N, NC) and the site and claim-sheet claims transcribed for comparison (SC, P).
    private static readonly string[] ProjectPrefixes = ["N", "SC", "P", "G", "W"];

    /// <summary>Families of the Khalifa edition, in report order.</summary>
    private static readonly (string Key, string Title, string Blurb)[] KhalifaFamilies =
    [
        ("A", "The 9:128–129 thesis",
            "The claim that two verses were added to Sura 9."),
        ("F", "Khalifa's numbered facts",
            "The numbered facts and the FX extras: the Bismillah, Sura 96, the divine names, and the initial-letter sets."),
    ];

    /// <summary>Families of the project edition, in report order. NC is listed before N so that its claims are not matched by N.</summary>
    private static readonly (string Key, string Title, string Blurb)[] ProjectFamilies =
    [
        ("NC", "Numerical concatenations",
            "Each claim writes a sequence of verse and chapter numbers as one large integer and tests divisibility by 19."),
        ("N", "Novel findings",
            "Word, letter, abjad and sura-volume counts found by this project."),
        ("SC", "Site claims",
            "Claims transcribed from the reproducible-miracle site, for comparison."),
        ("P", "Claim-sheet findings",
            "Calendar-word, prayer and name-letter claims from the circulated claim sheet, transcribed for comparison."),
        ("G", "Golden ratio and structure",
            "Sura and verse-count structure: the golden-ratio ratio (G01), the sum identities (G02, G03), the 57/57 split (G04), the 6×19 parity pattern (G05), the Fibonacci probe (G06), and the site's 16:18 probe (G07) and verse-number sums (G08–G10). G01–G05 are this project's; G07–G10 are transcribed from quranic-miracles.com."),
        ("W", "Word-count claims",
            "Word counts stated as figures by quranic-miracles.com and the reproducible-miracle site, counted under one word rule (forms listed in each claim) and transcribed for comparison."),
    ];

    /// <summary>True when the claim belongs to the Khalifa edition.</summary>
    public static bool IsKhalifa(string factId) => KhalifaPrefixes.Any(p => factId.StartsWith(p, StringComparison.Ordinal));

    /// <summary>True when the claim belongs to the project edition.</summary>
    public static bool IsProject(string factId) => ProjectPrefixes.Any(p => factId.StartsWith(p, StringComparison.Ordinal));

    /// <summary>True when the claim belongs to the given edition.</summary>
    public static bool Belongs(ClaimEdition edition, string factId) =>
        edition == ClaimEdition.Khalifa ? IsKhalifa(factId) : IsProject(factId);

    /// <summary>Families of an edition, in report order.</summary>
    public static IReadOnlyList<(string Key, string Title, string Blurb)> FamiliesOf(ClaimEdition edition) =>
        edition == ClaimEdition.Khalifa ? KhalifaFamilies : ProjectFamilies;

    /// <summary>
    /// The family of a claim: the longest family key that is a prefix of its identifier. Matching the
    /// longest key keeps NC01 in NC rather than N.
    /// </summary>
    public static string Of(ClaimEdition edition, string factId)
    {
        var families = FamiliesOf(edition);
        return families
            .Select(f => f.Key)
            .Where(k => factId.StartsWith(k, StringComparison.Ordinal))
            .OrderByDescending(k => k.Length)
            .DefaultIfEmpty(families[0].Key)
            .First();
    }
}
