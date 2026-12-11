using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>An alternative reading of a claim, with the primary book verdict it is compared against.</summary>
/// <param name="Reading">The alternative as the engine computed it.</param>
/// <param name="Kind">Where the alternative comes from.</param>
/// <param name="PrimaryBook">The claim's book verdict on version B.</param>
public sealed record ReportAlternative(AlternativeReading Reading, ReportAlternativeKind Kind, VersionVerdict PrimaryBook)
{
    /// <summary>The claim the alternative applies to.</summary>
    public string Id => Reading.FactId;

    /// <summary>The alternative rule, typeset for the report.</summary>
    public string Rule => Typeset.Clean(Reading.Rule);

    /// <summary>The figure the claim states, typeset for the report.</summary>
    public string Expected => Typeset.Clean(Reading.Expected);

    /// <summary>The alternative's verdict and value on version B.</summary>
    public VersionVerdict OnBook => Reading.Versions[TextVersions.B];

    /// <summary>The alternative's verdict and value on <paramref name="version"/>.</summary>
    public VersionVerdict On(TextVersions version) => Reading.Versions[version];

    /// <summary>True when both the primary and the alternative verdict on version B are decided and they differ.</summary>
    public bool ChangesBookVerdict =>
        IsDecided(PrimaryBook.Status) && IsDecided(OnBook.Status) && PrimaryBook.Status != OnBook.Status;

    /// <summary>True when the measured value on version B differs from the primary value.</summary>
    public bool ChangesBookValue => OnBook.Computed != PrimaryBook.Computed;

    private static bool IsDecided(VerdictStatus s) => s is VerdictStatus.Holds or VerdictStatus.Fails;
}
