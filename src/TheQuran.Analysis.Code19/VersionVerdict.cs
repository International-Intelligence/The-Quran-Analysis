namespace TheQuran.Analysis.Code19;

/// <summary>One claim's verdict on one text version.</summary>
/// <param name="Status">Holds, fails, not applicable, or probe.</param>
/// <param name="Computed">The value measured on this version, as shown in the report.</param>
public sealed record VersionVerdict(VerdictStatus Status, string Computed);
