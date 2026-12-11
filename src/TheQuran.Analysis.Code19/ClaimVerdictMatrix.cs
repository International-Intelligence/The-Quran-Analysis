using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Every claim's verdict on each of the four text versions, plus the alternative counting rules.
/// <para>
/// Version A is the loaded text, so its verdicts equal <see cref="ClaimChecks.CheckAll"/> on the
/// loaded text. The other versions run the same checks on the derived texts. A claim whose subject
/// is absent from a version is <see cref="VerdictStatus.NotApplicable"/>, not a failure.
/// </para>
/// </summary>
public sealed class ClaimVerdictMatrix
{
    private static readonly string[] NeedsNine128To129 = ["N04", "A1"];

    private ClaimVerdictMatrix(
        IReadOnlyList<ClaimMatrixRow> rows,
        IReadOnlyList<AlternativeReading> alternatives,
        IReadOnlyDictionary<TextVersions, int> verseCounts)
    {
        Rows = rows;
        Alternatives = alternatives;
        VerseCounts = verseCounts;
    }

    /// <summary>One row per claim, in the order <see cref="ClaimChecks.CheckAll"/> returns them.</summary>
    public IReadOnlyList<ClaimMatrixRow> Rows { get; }

    /// <summary>The disputed claims under their alternative counting rules, including the previous rule of every changed claim.</summary>
    public IReadOnlyList<AlternativeReading> Alternatives { get; }

    /// <summary>Total verses per version, including verse-0 Bismillahs where they are present.</summary>
    public IReadOnlyDictionary<TextVersions, int> VerseCounts { get; }

    /// <summary>The text derived for each version, keyed by version.</summary>
    public static IReadOnlyDictionary<TextVersions, QuranText> DeriveAll(QuranText loaded) =>
        Enum.GetValues<TextVersions>().ToDictionary(v => v, v => TextVersionFactory.Derive(loaded, v));

    /// <summary>
    /// Evaluates every claim and alternative on all four versions, under the book method and its hamza carrier rule.
    /// The book verdict of a claim is its verdict on version B.
    /// </summary>
    public static ClaimVerdictMatrix Evaluate(QuranText loaded)
    {
        ArgumentNullException.ThrowIfNull(loaded);

        var texts = DeriveAll(loaded);
        var resultsByVersion = texts.ToDictionary(
            kv => kv.Key,
            kv => ClaimChecks.CheckAll(kv.Value).ToDictionary(f => f.FactId));
        var ordered = ClaimChecks.CheckAll(texts[TextVersions.A]);

        var outRows = new List<ClaimMatrixRow>(ordered.Count);
        foreach (var a in ordered)
        {
            var versions = Enum.GetValues<TextVersions>().ToDictionary(
                v => v,
                v => VerdictFor(a, resultsByVersion[v][a.FactId], texts[v]));
            outRows.Add(new ClaimMatrixRow(a.FactId, a.Description, a.Expected, versions));
        }

        var verses = texts.ToDictionary(kv => kv.Key, kv => kv.Value.TotalVerseCount);
        var alternatives = AlternativeReadings.Evaluate(texts);

        return new ClaimVerdictMatrix(outRows, alternatives, verses);
    }

    /// <summary>The book verdict of a row: its verdict on version B.</summary>
    public static VersionVerdict BookVerdict(ClaimMatrixRow row) => row.Versions[TextVersions.B];

    /// <summary>Number of rows that hold on <paramref name="version"/>.</summary>
    public int Holds(TextVersions version) => Count(version, VerdictStatus.Holds);

    /// <summary>Number of rows that fail on <paramref name="version"/>.</summary>
    public int Fails(TextVersions version) => Count(version, VerdictStatus.Fails);

    /// <summary>Number of rows not applicable on <paramref name="version"/>.</summary>
    public int NotApplicable(TextVersions version) => Count(version, VerdictStatus.NotApplicable);

    private int Count(TextVersions version, VerdictStatus status) =>
        Rows.Count(r => r.Versions[version].Status == status);

    /// <summary>
    /// The verdict for one claim on one version. Probes are never evaluated; claims that need 9:128–129 are
    /// not applicable where those verses are absent.
    /// </summary>
    private static VersionVerdict VerdictFor(FactResult loaded, FactResult onVersion, QuranText text)
    {
        if (!loaded.IsAssertion)
            return new VersionVerdict(VerdictStatus.Probe, onVersion.Computed);

        if (NeedsNine128To129.Contains(loaded.FactId, StringComparer.Ordinal) &&
            !TextVersionFactory.HasNine128To129(text))
            return new VersionVerdict(VerdictStatus.NotApplicable, "n/a");

        return new VersionVerdict(
            onVersion.Passes ? VerdictStatus.Holds : VerdictStatus.Fails,
            onVersion.Computed);
    }
}
