namespace TheQuran.Analysis.Code19;

/// <summary>
/// Which claims were published by Rashad Khalifa before this project counted them, and
/// which were found by searching the text.
/// <para>
/// This distinction is the difference between a prediction and a postdiction. A claim that
/// was stated first and then confirmed is evidence; a claim found by trying thousands of
/// combinations and keeping the ones that work is not, however exact the arithmetic.
/// </para>
/// </summary>
public static class PreRegistration
{
    /// <summary>
    /// Claims stated in Khalifa's published work (Appendix 1 and the verse footnotes).
    /// These are the only claims that can count as predictions.
    /// </summary>
    private static readonly HashSet<string> Published =
    [
        // The 9:128–129 thesis, published as the foundation of the system.
        "A1",

        // Appendix 1 numbered facts.
        "F01", "F02", "F03", "F04", "F05", "F06", "F07", "F08", "F09", "F10",
        "F11", "F12", "F13", "F14", "F15", "F16", "F17", "F18", "F19", "F20",
        "F21", "F22", "F23a", "F23b", "F23c", "F24", "F25", "F26", "F28",
        "F29", "F30", "F31", "F32", "F33", "F34",

        // The Bismillah word-count claims, stated in the 1:1 footnote.
        "FX08", "FX14",
    ];

    /// <summary>
    /// Claims this project originated by searching the text. They cannot count as predictions:
    /// the search that found them is itself the reason they are multiples of 19.
    /// </summary>
    private static readonly HashSet<string> Searched =
    [
        "N01", "N02", "N03", "N04", "N05", "N06", "N07", "N08", "N09", "N10",
        "N11", "N12", "N13", "N14", "N15", "N16", "N17", "N18", "N19", "N20",
        "N21", "N22", "N23", "N24", "N25",
        "NC01", "NC02", "NC03", "NC04", "NC05", "NC06", "NC07", "NC08",
        "NC09", "NC10", "NC11", "NC12", "NC13", "NC14", "NC15",
        "SC01", "SC02", "SC03", "SC04", "SC05", "SC06",
        "P01", "P02", "P03", "P04", "P05", "P06", "P07", "P08", "P09", "P10",
    ];

    /// <summary>
    /// Golden-ratio and structure claims (G01–G10) and word-count claims (W01–W17). Found by searching or
    /// transcribed from the site. They are not 1-in-19 checks (a sum, a ratio or a count of words), so no
    /// chance expectation applies to them and they are kept out of every 1-in-19 family.
    /// </summary>
    private static readonly HashSet<string> StructureAndWord =
        Enumerable.Range(1, 10).Select(i => $"G{i:D2}")
            .Concat(Enumerable.Range(1, 17).Select(i => $"W{i:D2}"))
            .ToHashSet();

    /// <summary>True when the claim was published by Khalifa before this analysis.</summary>
    public static bool IsPublished(string factId) => Published.Contains(factId);

    /// <summary>True when the claim was found by searching the text.</summary>
    public static bool IsSearched(string factId) => Searched.Contains(factId);

    /// <summary>Identifiers of the claims found by searching; the 1-in-19 search families are built from these.</summary>
    public static IReadOnlyCollection<string> SearchedIds => Searched;

    /// <summary>
    /// The number of opportunities a claim's family offered. A claim is only meaningful
    /// relative to how many equally plausible checks its family contained.
    /// </summary>
    public static FamilyEvidence FamilyOf(string factId, IReadOnlyList<FactResult> all)
    {
        // The muqattaʿāt are published as a set of 29 initialed suras. Khalifa's claim is
        // that each set is divisible; the correction is therefore within the sets he listed.
        if (factId is "F23a" or "F23b" or "F23c" or "F24" or "F25" or "F26" or "F28"
            or "F29" or "F30" or "F31" or "F32" or "F33" or "F34")
            return MuqattaatEvidence(all);

        // The whole published list is the strictest correction: every claim Khalifa made
        // competes against every other claim he made.
        if (IsPublished(factId))
            return PublishedListEvidence(all);

        // Structure and word claims are sums, ratios and word counts, not 1-in-19 checks: no expectation applies.
        if (StructureAndWord.Contains(factId))
            return FamilyEvidence.NotApplicable(StructureAndWordFamily);

        // The novel findings were searched for, so the search space is the whole set.
        return SearchedEvidence(all);
    }

    /// <summary>Family name for the golden-ratio, structure and word claims.</summary>
    public const string StructureAndWordFamily =
        "Structure and word claims: no 1-in-19 expectation applies, no chance correction";

    private static FamilyEvidence MuqattaatEvidence(IReadOnlyList<FactResult> all)
    {
        // The muqattaʿāt are 29 initialed suras. Each sura's letter set either divides by 19
        // or does not, so the honest unit is the sura, not the claim: F23a, F23b and F23c all
        // count ق and are not three independent chances.
        const int opportunities = 29;
        var ids = new[] { "F23a", "F23b", "F23c", "F24", "F25", "F26", "F28", "F29", "F30", "F31", "F32", "F33", "F34" };
        int hits = all.Where(f => ids.Contains(f.FactId) && f.Passes).Count();
        double expected = opportunities / 19.0;
        return new FamilyEvidence("Muqattaʿāt sets (29 published)", opportunities, expected, hits, hits / expected);
    }

    private static FamilyEvidence PublishedListEvidence(IReadOnlyList<FactResult> all)
    {
        // The published list mixes structural facts (which cannot miss) with counted ones.
        // Only the counted claims are independent 1-in-19 chances, so the correction is
        // computed over those alone; otherwise the ratio is meaningless.
        var counted = all
            .Where(f => f.IsAssertion && IsPublished(f.FactId) && !StructuralFacts.Contains(f.FactId))
            .ToList();
        int opportunities = counted.Count;
        int hits = counted.Count(f => f.Passes);
        double expected = opportunities / 19.0;
        return new FamilyEvidence("Khalifa's counted claims", opportunities, expected, hits, hits / expected);
    }

    private static FamilyEvidence SearchedEvidence(IReadOnlyList<FactResult> all)
    {
        var searched = all.Where(f => f.IsAssertion && IsSearched(f.FactId)).ToList();
        int opportunities = searched.Count;
        int hits = searched.Count(f => f.Passes);
        double expected = opportunities / 19.0;
        return new FamilyEvidence("Searched findings", opportunities, expected, hits, hits / expected);
    }

    /// <summary>Claims that cannot miss because they restate the text's own structure.</summary>
    private static readonly HashSet<string> StructuralFacts =
    [
        "F01", "F02", "F05", "F06", "F14", "F15", "F16", "F19",
    ];
}
