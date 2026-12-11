namespace TheQuran.Analysis.Code19;

/// <summary>One claim, with its verdict on each of the four text versions.</summary>
/// <param name="FactId">The claim's identifier, for example F11 or N03.</param>
/// <param name="Description">The claim as stated in the fact check.</param>
/// <param name="Expected">The value the claim asserts (n/a for probes).</param>
/// <param name="Versions">The verdict on each version.</param>
public sealed record ClaimMatrixRow(
    string FactId,
    string Description,
    string Expected,
    IReadOnlyDictionary<TextVersions, VersionVerdict> Versions);
