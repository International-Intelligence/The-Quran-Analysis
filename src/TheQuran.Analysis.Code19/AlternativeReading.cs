namespace TheQuran.Analysis.Code19;

/// <summary>
/// A disputed claim measured under an alternative counting rule, reported beside its primary
/// verdict. The primary rule is unchanged; the alternative is shown so a reader can see which
/// convention reproduces the published figure.
/// </summary>
/// <param name="FactId">The claim the alternative applies to.</param>
/// <param name="Rule">The alternative counting rule, in words.</param>
/// <param name="Expected">The figure the claim states.</param>
/// <param name="Versions">The verdict under the alternative on each text version.</param>
public sealed record AlternativeReading(
    string FactId,
    string Rule,
    string Expected,
    IReadOnlyDictionary<TextVersions, VersionVerdict> Versions);
