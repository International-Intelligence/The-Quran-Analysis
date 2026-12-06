using System.Text.RegularExpressions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Everything a report says, computed from the engine's results. The book verdict of every claim is its
/// verdict on version B under the method of the book. Other versions and alternative rules are kept
/// beside it for comparison. No count in the report is typed in: it comes from this model.
/// </summary>
public sealed class BookReportModel
{
    private static readonly Regex InitialSetId = new(@"^F(2[3-9]|3[0-4])[a-c]?$", RegexOptions.Compiled);

    private static readonly Dictionary<FactLayers, string> LayerLabels = new()
    {
        [FactLayers.Structural] = "Structure",
        [FactLayers.Textual] = "Text",
        [FactLayers.LetterFrequency] = "Letters",
        [FactLayers.CorpusFrequency] = "Corpus",
        [FactLayers.Volume] = "Volume",
        [FactLayers.Abjad] = "Abjad",
        [FactLayers.Semantic] = "Words",
        [FactLayers.Statistical] = "Aggregate",
    };

    /// <summary>Builds the model for one edition.</summary>
    /// <param name="edition">The edition the claims belong to.</param>
    /// <param name="quran">The loaded text (version A); verses are quoted from it.</param>
    /// <param name="matrix">The four-version verdicts and the alternative readings.</param>
    /// <param name="bookFacts">The checks run on version B (<see cref="ClaimChecks.CheckAll"/>).</param>
    /// <param name="nullModels">The four null-model runs, if the test was run.</param>
    public BookReportModel(
        ClaimEdition edition,
        QuranText quran,
        ClaimVerdictMatrix matrix,
        IReadOnlyList<FactResult> bookFacts,
        NullModelSet? nullModels = null)
    {
        ArgumentNullException.ThrowIfNull(quran);
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(bookFacts);

        Edition = edition;
        VerseCounts = matrix.VerseCounts;
        NullModels = nullModels;
        Quotes = edition == ClaimEdition.Khalifa ? ReportVerses.Khalifa(quran) : [];

        var factsById = bookFacts.ToDictionary(f => f.FactId, StringComparer.Ordinal);
        var rows = matrix.Rows.Where(r => ClaimSets.Belongs(edition, r.FactId)).ToList();
        EditionFacts = rows.Select(r => factsById[r.FactId]).ToList();

        Claims = rows.Select(r =>
        {
            var fact = factsById[r.FactId];
            return new ReportClaim(
                r,
                fact,
                ClaimSets.Of(edition, r.FactId),
                EvidenceClassifier.Classify(fact, EditionFacts),
                Typeset.Clean(ClaimReferences.For(r.FactId)));
        }).ToList();

        var claimsById = Claims.ToDictionary(c => c.Id, StringComparer.Ordinal);
        Alternatives = matrix.Alternatives
            .Where(a => claimsById.ContainsKey(a.FactId))
            .Select(a => new ReportAlternative(a, KindOf(a.Rule), claimsById[a.FactId].Book))
            .ToList();
    }

    /// <summary>The edition this model describes.</summary>
    public ClaimEdition Edition { get; }

    /// <summary>Every claim of the edition, in matrix order, probes included.</summary>
    public IReadOnlyList<ReportClaim> Claims { get; }

    /// <summary>The alternative readings of the edition's claims.</summary>
    public IReadOnlyList<ReportAlternative> Alternatives { get; }

    /// <summary>The verses quoted in the report (Khalifa edition only).</summary>
    public IReadOnlyList<VerseQuote> Quotes { get; }

    /// <summary>Verses per text version.</summary>
    public IReadOnlyDictionary<TextVersions, int> VerseCounts { get; }

    /// <summary>The four null-model runs, or null when the test was not run.</summary>
    public NullModelSet? NullModels { get; }

    /// <summary>The checks of the edition on version B, in matrix order.</summary>
    public IReadOnlyList<FactResult> EditionFacts { get; }

    /// <summary>Claims that assert something (every claim except probes).</summary>
    public IReadOnlyList<ReportClaim> Asserted => Claims.Where(c => c.IsAssertion).ToList();

    /// <summary>Number of asserted claims.</summary>
    public int AssertedCount => Asserted.Count;

    /// <summary>Number of asserted claims that hold on version B.</summary>
    public int HoldCount => Asserted.Count(c => c.Holds);

    /// <summary>Number of asserted claims that fail on version B.</summary>
    public int FailCount => Asserted.Count(c => c.Fails);

    /// <summary>Number of probes.</summary>
    public int ProbeCount => Claims.Count(c => !c.IsAssertion);

    /// <summary>Asserted claims that hold on version B, in matrix order.</summary>
    public IReadOnlyList<ReportClaim> Holding => Asserted.Where(c => c.Holds).ToList();

    /// <summary>Asserted claims that fail on version B, in matrix order.</summary>
    public IReadOnlyList<ReportClaim> Failing => Asserted.Where(c => c.Fails).ToList();

    /// <summary>The claim with the given identifier, or null when it is not in this edition.</summary>
    public ReportClaim? Find(string id) => Claims.FirstOrDefault(c => c.Id == id);

    /// <summary>True for the initial-letter claims (F23a to F34), whose letter sets come from the muqattaʿāt.</summary>
    public static bool IsInitialSet(string id) => InitialSetId.IsMatch(id);

    /// <summary>The alternatives of one claim.</summary>
    public IReadOnlyList<ReportAlternative> AlternativesFor(string id) =>
        Alternatives.Where(a => a.Id == id).ToList();

    /// <summary>Asserted claims whose verdict on <paramref name="version"/> is decided and differs from version B.</summary>
    public IReadOnlyList<ReportClaim> ChangesOn(TextVersions version) =>
        Asserted.Where(c => DiffersOn(c, version)).ToList();

    /// <summary>Asserted claims whose verdict changes on at least one of versions A, C and D.</summary>
    public IReadOnlyList<ReportClaim> ChangesOnAnyOtherVersion =>
        Asserted.Where(c => DiffersOn(c, TextVersions.A) || DiffersOn(c, TextVersions.C) || DiffersOn(c, TextVersions.D))
                .ToList();

    /// <summary>Asserted claims with an alternative rule that changes the verdict on version B.</summary>
    public IReadOnlyList<ReportClaim> ChangesUnderRule =>
        Asserted.Where(c => AlternativesFor(c.Id).Any(a => a.ChangesBookVerdict)).ToList();

    /// <summary>Asserted claims that fail on version B but hold under some alternative.</summary>
    public IReadOnlyList<ReportClaim> HoldsOnlyUnderRule =>
        Asserted.Where(c => c.Fails && AlternativesFor(c.Id).Any(a => a.OnBook.Status == VerdictStatus.Holds)).ToList();

    /// <summary>Asserted claims that hold on version B but fail under some alternative.</summary>
    public IReadOnlyList<ReportClaim> FailsOnlyUnderRule =>
        Asserted.Where(c => c.Holds && AlternativesFor(c.Id).Any(a => a.OnBook.Status == VerdictStatus.Fails)).ToList();

    /// <summary>Asserted claims whose value or verdict changes under the previous hamza rule.</summary>
    public IReadOnlyList<ReportClaim> ChangesUnderPreviousHamzaRule =>
        Asserted.Where(c => AlternativesFor(c.Id).Any(a => a.Kind == ReportAlternativeKind.PreviousHamza
                                                          && (a.ChangesBookVerdict || a.ChangesBookValue))).ToList();

    /// <summary>Asserted claims whose verdict changes under the previous hamza rule.</summary>
    public IReadOnlyList<ReportClaim> VerdictChangesUnderPreviousHamzaRule =>
        ChangesUnderPreviousHamzaRule.Where(c => AlternativesFor(c.Id).Any(a => a.Kind == ReportAlternativeKind.PreviousHamza
                                                                              && a.ChangesBookVerdict)).ToList();

    /// <summary>Asserted claims the engine classes as following from the root axioms.</summary>
    public IReadOnlyList<ReportClaim> AxiomDerived =>
        Asserted.Where(c => c.Fact.Tier == FactTiers.AxiomDerived).ToList();

    /// <summary>Asserted claims of the initial-letter sets (F23a to F34).</summary>
    public IReadOnlyList<ReportClaim> InitialSets =>
        Asserted.Where(c => IsInitialSet(c.Id)).ToList();

    /// <summary>Families in report order, with their claims (probes included). Empty families are omitted.</summary>
    public IReadOnlyList<(string Key, string Title, string Blurb, IReadOnlyList<ReportClaim> Claims)> Families =>
        ClaimSets.FamiliesOf(Edition)
            .Select(f => (Key: f.Key, Title: f.Title, Blurb: f.Blurb,
                          Claims: (IReadOnlyList<ReportClaim>)Claims.Where(c => c.Family == f.Key).ToList()))
            .Where(g => g.Claims.Count > 0)
            .ToList();

    /// <summary>Tiers and layers of the asserted claims, in enum order. Empty groups are omitted.</summary>
    public IReadOnlyList<(string Label, IReadOnlyList<ReportClaim> Claims)> Dimensions
    {
        get
        {
            var groups = new List<(string Label, IReadOnlyList<ReportClaim> Claims)>();
            foreach (var tier in Enum.GetValues<FactTiers>())
            {
                var group = Asserted.Where(c => c.Fact.Tier == tier).ToList();
                if (group.Count > 0) groups.Add(($"Tier — {tier}", group));
            }
            foreach (var layer in Enum.GetValues<FactLayers>())
            {
                var group = Asserted.Where(c => c.Fact.Layer == layer).ToList();
                if (group.Count > 0) groups.Add(($"Layer — {LayerLabels[layer]}", group));
            }
            return groups;
        }
    }

    /// <summary>
    /// The chance evidence of the selected claims, one entry per distinct family: how many checks the family
    /// offered, how many hits chance gives, and how many it produced.
    /// </summary>
    public IReadOnlyList<FamilyEvidence> EvidenceFamilies =>
        Asserted
            .Where(c => c.Evidence is EvidenceClass.Selected or EvidenceClass.BelowChance)
            .Select(c => PreRegistration.FamilyOf(c.Id, EditionFacts))
            .DistinctBy(f => f.Family)
            .ToList();

    private static bool DiffersOn(ReportClaim claim, TextVersions version)
    {
        var other = claim.On(version).Status;
        var book = claim.Book.Status;
        bool decided = other is VerdictStatus.Holds or VerdictStatus.Fails;
        return decided && (book is VerdictStatus.Holds or VerdictStatus.Fails) && other != book;
    }

    private static ReportAlternativeKind KindOf(string rule) =>
        rule.StartsWith("Previous primary:", StringComparison.Ordinal) ? ReportAlternativeKind.PreviousPrimary
        : rule.StartsWith("Previous hamza rule:", StringComparison.Ordinal) ? ReportAlternativeKind.PreviousHamza
        : ReportAlternativeKind.Disputed;
}
