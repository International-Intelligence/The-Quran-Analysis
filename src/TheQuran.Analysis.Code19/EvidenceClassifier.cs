namespace TheQuran.Analysis.Code19;

/// <summary>
/// Assigns each claim its evidential class, using the pre-registration ledger, the
/// family's observed-vs-chance ratio, and the specific unreproducibility findings.
/// </summary>
public static class EvidenceClassifier
{
    /// <summary>
    /// Claims whose published input cannot be derived from the text under any consistent
    /// counting rule. The Sura 2 alef figure of 4502 is the clearest case: lam and meem
    /// reproduce (off by 3 and exact) but alef is 425 lower than any convention gives.
    /// </summary>
    private static readonly HashSet<string> Unreproducible =
    [
        "F29", "F30", "F31", "F32", "F33", "F34",
    ];

    /// <summary>
    /// Claims that follow from the text being what it is, with no search space to correct for.
    /// </summary>
    private static readonly HashSet<string> Structural =
    [
        "F01", "F02", "F05", "F06", "F14", "F15", "F16", "F19", "N01",
    ];

    public static EvidenceClass Classify(FactResult fact, IReadOnlyList<FactResult> all)
    {
        if (!fact.IsAssertion) return EvidenceClass.Probe;

        if (Unreproducible.Contains(fact.FactId))
            return EvidenceClass.Unreproducible;

        if (Structural.Contains(fact.FactId))
            return EvidenceClass.PreRegistered;

        // A claim whose family under-performs chance cannot be evidence for the code,
        // whichever way its own arithmetic falls.
        var family = PreRegistration.FamilyOf(fact.FactId, all);
        if (family.Applies && family.Opportunities >= 5 && !family.AtOrAboveChance)
            return EvidenceClass.BelowChance;

        if (PreRegistration.IsPublished(fact.FactId))
            return EvidenceClass.Selected;

        return EvidenceClass.Selected;
    }

    /// <summary>Human-readable explanation of what the class means for this claim.</summary>
    public static string Explain(EvidenceClass cls, FactResult fact, IReadOnlyList<FactResult> all)
    {
        var family = PreRegistration.FamilyOf(fact.FactId, all);
        return cls switch
        {
            EvidenceClass.PreRegistered =>
                "Follows from the text being what it is; no search space to correct for.",
            EvidenceClass.Selected when !family.Applies =>
                "Found by searching the text or transcribed from the site. No 1-in-19 expectation applies to this " +
                "family, so no chance correction is made.",
            EvidenceClass.Selected =>
                $"One of {family.Opportunities} checks in its family; {family.ExpectedByChance:F1} hits expected by chance.",
            EvidenceClass.BelowChance =>
                $"Its family produced {family.ObservedHits} hits against {family.ExpectedByChance:F1} expected by chance " +
                $"(ratio {family.Ratio:F2}) — fewer than random text.",
            EvidenceClass.Unreproducible =>
                "The published input cannot be derived from this text under any consistent counting rule.",
            EvidenceClass.Probe =>
                "Recorded for reference; asserts nothing.",
            _ => "",
        };
    }

    /// <summary>Short label for the report.</summary>
    public static string Label(EvidenceClass cls) => cls switch
    {
        EvidenceClass.PreRegistered => "PRE-REGISTERED",
        EvidenceClass.Selected => "SELECTED",
        EvidenceClass.BelowChance => "BELOW CHANCE",
        EvidenceClass.Unreproducible => "UNREPRODUCIBLE",
        EvidenceClass.Probe => "PROBE",
        _ => "?",
    };
}
