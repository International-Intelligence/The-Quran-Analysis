using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>One claim as the report shows it: its verdict on every text version and its book measurement.</summary>
/// <param name="Row">The claim's verdicts on versions A to D.</param>
/// <param name="Fact">The book measurement (version B) with the claim's tier and layer.</param>
/// <param name="Family">The family key from <see cref="ClaimSets"/>.</param>
/// <param name="Evidence">The evidence class assigned by <see cref="EvidenceClassifier"/>.</param>
/// <param name="Reference">The passage or source the claim is taken from.</param>
public sealed record ReportClaim(
    ClaimMatrixRow Row,
    FactResult Fact,
    string Family,
    EvidenceClass Evidence,
    string Reference)
{
    /// <summary>The claim identifier, for example F11 or N03.</summary>
    public string Id => Row.FactId;

    /// <summary>The claim as stated, typeset for the report.</summary>
    public string Description => Typeset.Clean(Row.Description);

    /// <summary>What the claim asserts, typeset for the report.</summary>
    public string Expected => Typeset.Clean(Row.Expected);

    /// <summary>The book verdict: the verdict and measured value on version B.</summary>
    public VersionVerdict Book => Row.Versions[TextVersions.B];

    /// <summary>The measured value on version B, typeset for the report.</summary>
    public string Measured => Typeset.Clean(Book.Computed);

    /// <summary>False for probes, which record a measurement and assert nothing.</summary>
    public bool IsAssertion => Book.Status != VerdictStatus.Probe;

    /// <summary>True when the book verdict holds.</summary>
    public bool Holds => Book.Status == VerdictStatus.Holds;

    /// <summary>True when the book verdict fails.</summary>
    public bool Fails => Book.Status == VerdictStatus.Fails;

    /// <summary>The verdict on another version.</summary>
    public VersionVerdict On(TextVersions version) => Row.Versions[version];
}
