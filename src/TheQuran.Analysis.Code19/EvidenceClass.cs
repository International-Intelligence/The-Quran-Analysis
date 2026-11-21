namespace TheQuran.Analysis.Code19;

/// <summary>
/// How much evidential weight a claim carries, independent of whether its arithmetic holds.
/// <para>
/// A claim can be arithmetically true and still prove nothing: any letter in any sura has a
/// 1-in-19 chance of landing on a multiple by accident. This axis records what a pass actually
/// establishes, so "HOLDS" is never mistaken for "validated".
/// </para>
/// </summary>
public enum EvidenceClass
{
    /// <summary>
    /// Stated before the count and structurally isolated: the number follows from the text
    /// being what it is, and there is no search space to correct for.
    /// Example: the Bismillah has 19 letters.
    /// </summary>
    PreRegistered = 0,

    /// <summary>
    /// One hit drawn from a large family of equally plausible checks. Consistent with chance
    /// once the number of opportunities is accounted for.
    /// </summary>
    Selected = 1,

    /// <summary>
    /// The family this claim belongs to produces <i>fewer</i> multiples of 19 than random
    /// text of the same letters would. The claim's pass, if any, is below chance expectation.
    /// </summary>
    BelowChance = 2,

    /// <summary>
    /// The input the claim depends on cannot be reproduced from the text — typically because
    /// the published figure cannot be derived under any consistent counting rule.
    /// </summary>
    Unreproducible = 3,

    /// <summary>
    /// Not an assertion: a measurement recorded for reference.
    /// </summary>
    Probe = 4,
}

/// <summary>How many opportunities a claim's family offered, and how the correction was applied.</summary>
/// <param name="Family">The family the correction is computed over.</param>
/// <param name="Opportunities">Number of checks in that family that could have produced a hit.</param>
/// <param name="ExpectedByChance">Opportunities ÷ 19 — the hits random text would give.</param>
/// <param name="ObservedHits">Hits the family actually produced.</param>
/// <param name="Ratio">Observed ÷ Expected. Below 1.0 means the family under-performs chance.</param>
public record FamilyEvidence(
    string Family,
    int    Opportunities,
    double ExpectedByChance,
    int    ObservedHits,
    double Ratio)
{
    /// <summary>True when the family produces at least as many hits as chance would.</summary>
    public bool AtOrAboveChance => Ratio >= 1.0;
}
