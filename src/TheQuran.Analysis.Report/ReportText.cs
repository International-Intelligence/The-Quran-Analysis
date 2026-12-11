using System.Globalization;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// The prose of the report. Every number and every claim identifier is computed from a
/// <see cref="BookReportModel"/>; nothing is typed in as a result. The text is plain English and
/// states what the engine measured.
/// </summary>
public static class ReportText
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>The title of an edition's report.</summary>
    public static string Title(ClaimEdition edition) =>
        edition == ClaimEdition.Khalifa ? "Khalifa's Code-19 Claims" : "Our Code-19 Findings";

    /// <summary>The subtitle of an edition's report.</summary>
    public static string Subtitle(ClaimEdition edition) =>
        edition == ClaimEdition.Khalifa
            ? "Rashad Khalifa's published claims, measured under the method of the book"
            : "Claims originated by this project, measured under the method of the book";

    /// <summary>Comma-separated identifiers, or "none".</summary>
    public static string Ids(IEnumerable<ReportClaim> claims)
    {
        var ids = claims.Select(c => c.Id).ToList();
        return ids.Count == 0 ? "none" : string.Join(", ", ids);
    }

    /// <summary>"1 claim" or "2 claims" with the matching word.</summary>
    public static string Plural(int n, string one, string many) =>
        $"{n.ToString(Inv)} {(n == 1 ? one : many)}";

    /// <summary>The verdict word for a status.</summary>
    public static string Word(VerdictStatus status) => status switch
    {
        VerdictStatus.Holds => "holds",
        VerdictStatus.Fails => "fails",
        VerdictStatus.NotApplicable => "is not applicable",
        VerdictStatus.Probe => "is a probe",
        _ => "is unknown",
    };

    /// <summary>A whole-number percentage, or "n/a" for an empty group.</summary>
    public static string Percent(int part, int whole) =>
        whole == 0 ? "n/a" : $"{(part * 100.0 / whole).ToString("F0", Inv)}%";

    /// <summary>The first paragraph under the title: what is counted and the verdict totals.</summary>
    public static string Intro(BookReportModel m)
    {
        var text = $"{Plural(m.AssertedCount, "claim is", "claims are")} asserted and measured on version B, under the method "
                 + $"of the book. {m.HoldCount.ToString(Inv)} hold and {m.FailCount.ToString(Inv)} fail.";
        if (m.ProbeCount > 0)
            text += $" {Plural(m.ProbeCount, "probe records", "probes record")} a measurement without asserting anything, "
                  + $"and {(m.ProbeCount == 1 ? "is" : "are")} excluded from the totals.";
        return text;
    }

    /// <summary>What the document covers, in two paragraphs.</summary>
    public static IReadOnlyList<string> Scope(BookReportModel m)
    {
        var first = m.Edition == ClaimEdition.Khalifa
            ? "These are the numbered claims Rashad Khalifa published in support of his Code 19 system. Sources and "
              + "the figures he states are in claims-overview.md."
            : "These are the findings this project originated (the N, NC, G and W series), with the site claims (SC), the "
              + "claim-sheet claims (P) and the structure and word claims of quranic-miracles.com (G07–G10, W15–W16) transcribed "
              + "for comparison.";
        var second = "Every claim is measured on quran_simple.txt, read from the app repository and never altered. The "
                   + "verdicts are for one fixed method, the method of the book. The report also shows which verdicts "
                   + "change when a single counting choice changes.";
        return [first, second];
    }

    /// <summary>The "How to read the verdicts" paragraphs.</summary>
    public static IReadOnlyList<string> HowToRead(BookReportModel m) =>
    [
        "HOLDS: the value measured on version B satisfies the claim as stated. FAILS: it does not. "
        + "PROBE: a measurement recorded for reference that asserts nothing and is excluded from the totals. "
        + "The Measured column is the value on version B.",
        "The Reference column gives the passage the claim turns on or the source it is taken from. Q is the Quran "
        + "(sura:verse). Khalifa App. 1 and App. 24 are the appendices cited in claims-overview.md. Site is the "
        + "reproducible-miracle site, PDF the circulated claim sheet, QM quranic-miracles.com's mathematical page and QV its verified page.",
        $"A verdict changes with a counting choice when another text version or an alternative rule gives a different "
        + $"verdict. {Plural(m.ChangesOnAnyOtherVersion.Count, "asserted claim changes", "asserted claims change")} verdict "
        + $"on at least one other text version, and {Plural(m.ChangesUnderRule.Count, "asserted claim changes", "asserted claims change")} "
        + "verdict under at least one alternative rule. Both lists are in the summary.",
    ];

    /// <summary>The hold and fail lists shown in the summary. Each line is "label (count): identifiers."</summary>
    public static IReadOnlyList<string> HeadlineLines(BookReportModel m) =>
    [
        $"Hold on version B ({m.HoldCount.ToString(Inv)}): {Ids(m.Holding)}.",
        $"Fail on version B ({m.FailCount.ToString(Inv)}): {Ids(m.Failing)}.",
    ];

    /// <summary>The findings of the edition, as (heading, paragraph) pairs. Each figure is computed.</summary>
    public static IEnumerable<(string Heading, string Text)> Findings(BookReportModel m)
    {
        if (m.Edition == ClaimEdition.Khalifa)
        {
            foreach (var finding in KhalifaSpecific(m)) yield return finding;
        }
        else
        {
            foreach (var finding in ProjectSpecific(m)) yield return finding;
        }

        yield return ("Text-version dependence", VersionFinding(m));
        yield return ("Counting-rule dependence", RuleFinding(m));
    }

    private static IEnumerable<(string Heading, string Text)> KhalifaSpecific(BookReportModel m)
    {
        var a1 = m.Find("A1");
        if (a1 is not null)
        {
            var text = $"A1 {Word(a1.Book.Status)} on version B. The measured value is {a1.Measured}; the claim expects {a1.Expected}. "
                     + $"Versions C and D remove 9:128–129, so A1 {Word(a1.On(TextVersions.C).Status)} there.";
            var hamza = m.AlternativesFor("A1").FirstOrDefault(a => a.Kind == ReportAlternativeKind.PreviousHamza);
            if (hamza is not null)
                text += $" Under the previous hamza rule it measures {Typeset.Clean(hamza.OnBook.Computed)}.";
            yield return ("The 9:128–129 thesis (A1)", text);
        }

        var sets = m.InitialSets;
        if (sets.Count > 0)
        {
            yield return ("Initial-letter sets",
                $"{sets.Count(c => c.Holds).ToString(Inv)} of {sets.Count.ToString(Inv)} initial-letter claims hold on version B. "
                + $"They hold: {Ids(sets.Where(c => c.Holds))}. They fail: {Ids(sets.Where(c => c.Fails))}.");
        }

        var axiom = m.AxiomDerived;
        if (axiom.Count > 0)
        {
            yield return ("Claims from the root axioms",
                $"The engine classes {Plural(axiom.Count, "asserted claim", "asserted claims")} as following from the root axioms "
                + $"(the 114 suras and the 19-letter Bismillah). {axiom.Count(c => c.Holds).ToString(Inv)} hold: "
                + $"{Ids(axiom.Where(c => c.Holds))}.");
        }
    }

    private static IEnumerable<(string Heading, string Text)> ProjectSpecific(BookReportModel m)
    {
        var nc = m.Asserted.Where(c => c.Family == ClaimSets.ConcatenationFamily).ToList();
        if (nc.Count > 0)
        {
            var remainders = nc.Where(c => c.Fact.Remainder is not null).Select(c => c.Fact.Remainder!.Value).ToList();
            var range = remainders.Count > 0
                ? $", with remainders from {remainders.Min().ToString(Inv)} to {remainders.Max().ToString(Inv)}"
                : string.Empty;
            yield return ($"The concatenations ({nc.Count.ToString(Inv)} claims)",
                $"On version B, {nc.Count(c => c.Fails).ToString(Inv)} of {nc.Count.ToString(Inv)} fail{range}. "
                + $"On version C, which removes 9:128–129, {nc.Count(c => c.On(TextVersions.C).Status == VerdictStatus.Holds).ToString(Inv)} "
                + $"of {nc.Count.ToString(Inv)} hold. On version D, which removes 9:128–129 and the verse-0 Bismillahs, "
                + $"{nc.Count(c => c.On(TextVersions.D).Status == VerdictStatus.Holds).ToString(Inv)} of {nc.Count.ToString(Inv)} hold. "
                + "For these claims the measured value is the remainder on division by 19.");
        }

        var novel = m.Asserted.Where(c => c.Family == ClaimSets.NovelFamily).ToList();
        if (novel.Count > 0)
        {
            var n04 = m.Find("N04");
            var sentence = n04 is null ? string.Empty
                : $" N04, the letter count of 9:128 and 9:129, measures {n04.Measured} against {n04.Expected}.";
            yield return ("Novel counts (N-series)",
                $"{novel.Count(c => c.Holds).ToString(Inv)} of {novel.Count.ToString(Inv)} hold on version B: {Ids(novel.Where(c => c.Holds))}. "
                + $"{novel.Count(c => c.Fails).ToString(Inv)} fail: {Ids(novel.Where(c => c.Fails))}.{sentence}");
        }

        var site = m.Asserted.Where(c => c.Family == ClaimSets.SiteFamily).ToList();
        var sheet = m.Asserted.Where(c => c.Family == ClaimSets.ClaimSheetFamily).ToList();
        if (site.Count > 0 || sheet.Count > 0)
        {
            yield return ("Site and claim-sheet claims",
                $"Site claims (SC): {site.Count(c => c.Holds).ToString(Inv)} of {site.Count.ToString(Inv)} hold: {Ids(site.Where(c => c.Holds))}. "
                + $"Claim-sheet claims (P): {sheet.Count(c => c.Holds).ToString(Inv)} of {sheet.Count.ToString(Inv)} hold: "
                + $"{Ids(sheet.Where(c => c.Holds))}.");
        }

        var structure = m.Claims.Where(c => c.Family == ClaimSets.StructureFamily).ToList();
        if (structure.Count > 0)
        {
            var asserted = structure.Where(c => c.IsAssertion).ToList();
            var g01 = m.Find("G01");
            var g08 = m.Find("G08");
            var probes = structure.Where(c => !c.IsAssertion).ToList();
            yield return ("Golden ratio and structure (G-series)",
                $"{asserted.Count(c => c.Holds).ToString(Inv)} of {asserted.Count.ToString(Inv)} hold on version B: {Ids(asserted.Where(c => c.Holds))}. "
                + $"{asserted.Count(c => c.Fails).ToString(Inv)} fail: {Ids(asserted.Where(c => c.Fails))}. "
                + (g01 is null ? string.Empty
                    : $"G01 measures {g01.Measured} on version B (the claim: within 0.1% of φ), {Typeset.Clean(g01.On(TextVersions.C).Computed)} on version C "
                      + $"and {Typeset.Clean(g01.On(TextVersions.D).Computed)} on version D. The shuffle test does not correct for the metric. ")
                + (g08 is null ? string.Empty
                    : $"G08 {Word(g08.Book.Status)} on version B and {Word(g08.On(TextVersions.C).Status)} on version C, because removing 9:128–129 changes the total. ")
                + $"Probes: {Ids(probes)}.");
        }

        var words = m.Claims.Where(c => c.Family == ClaimSets.WordFamily).ToList();
        if (words.Count > 0)
        {
            var wa = words.Where(c => c.IsAssertion).ToList();
            var p02 = m.Find("P02");
            var p04 = m.Find("P04");
            yield return ("Word-count claims (W-series)",
                $"{wa.Count(c => c.Holds).ToString(Inv)} of {wa.Count.ToString(Inv)} hold on version B: {Ids(wa.Where(c => c.Holds))}. "
                + $"{wa.Count(c => c.Fails).ToString(Inv)} fail: {Ids(wa.Where(c => c.Fails))}. "
                + (p02 is null || p04 is null ? string.Empty
                    : $"P02 (day, يوم) measures {p02.Measured} and P04 (month, شهر) {p04.Measured}. The 365 is reached only under the word rule, "
                      + "which was written after the counts had been seen: it includes the و, ف, ب and ل prefixed forms (91 tokens). "
                      + "The book repository's C-550 gives the site's own forms as 274. ")
                + "Each claim lists its forms; the source figure and the book repository's figure are in the claim's notes.");
        }

        var hamza = m.ChangesUnderPreviousHamzaRule;
        if (hamza.Count > 0)
        {
            yield return ("Hamza carrier rule",
                $"{Plural(hamza.Count, "asserted claim changes", "asserted claims change")} value or verdict under the previous "
                + $"hamza rule: {Ids(hamza)}. Verdict changes: {Ids(m.VerdictChangesUnderPreviousHamzaRule)}.");
        }
    }

    private static string VersionFinding(BookReportModel m) =>
        $"{Plural(m.ChangesOnAnyOtherVersion.Count, "asserted claim changes", "asserted claims change")} verdict on at least one "
        + $"other text version: {Ids(m.ChangesOnAnyOtherVersion)}. Against version B, version A changes "
        + $"{m.ChangesOn(TextVersions.A).Count.ToString(Inv)} verdicts, version C {m.ChangesOn(TextVersions.C).Count.ToString(Inv)}, "
        + $"and version D {m.ChangesOn(TextVersions.D).Count.ToString(Inv)}. Version A is the text as loaded, with the "
        + "verse-0 Bismillahs counted. Version C removes 9:128–129. Version D removes 9:128–129 and the verse-0 Bismillahs.";

    private static string RuleFinding(BookReportModel m) =>
        $"{Plural(m.ChangesUnderRule.Count, "asserted claim has", "asserted claims have")} an alternative counting rule that "
        + $"changes its verdict on version B: {Ids(m.ChangesUnderRule)}. Fails under the book rule but holds under an alternative: "
        + $"{Ids(m.HoldsOnlyUnderRule)}. Holds under the book rule but fails under an alternative: {Ids(m.FailsOnlyUnderRule)}. "
        + "The alternatives are listed in the section on alternative counting rules.";

    /// <summary>The caveats of the edition, as (heading, paragraph) pairs.</summary>
    public static IEnumerable<(string Heading, string Text)> Caveats(BookReportModel m)
    {
        if (m.Edition == ClaimEdition.Khalifa)
        {
            var f11 = m.Find("F11");
            if (f11 is not null)
            {
                yield return ("Stated figures and measured figures",
                    $"Khalifa states {f11.Expected} for F11, every form of the name of God. The book method measures "
                    + $"{f11.Measured} on version B, and version D measures {Typeset.Clean(f11.On(TextVersions.D).Computed)}. "
                    + "The stated figures are the expected values in the claim tables.");
            }
            yield return ("Text provenance",
                "Every claim is measured on quran_simple.txt. method-for-chapter.md reports that a later study ties Khalifa's "
                + "counts to another printed edition. That is not established for the file used here, and this report does not test it.");
            yield return ("Two letter readers in the null test",
                "The null-model test is primarily run with the book's letter rules. It is also shown with the engine's default "
                + "reader, which folds ة to ت and ى to ا, on versions A and B, so every figure is reported whatever its size.");
        }
        else
        {
            yield return ("Chance",
                "About one arbitrary number in 19 is a multiple of 19. The N, NC and SC claims were searched for among many "
                + "candidate counts, so a pass there is one hit from a large family. The G and W claims are sums, ratios and word "
                + "counts, not 1-in-19 checks, so no chance expectation applies to them and none is computed. The evidence section "
                + "gives each family's size and the hits chance gives, or marks the figures not applicable.");
            yield return ("The shuffle test does not correct for the metric",
                "G01's shuffle test (the engine's permutation test, 100,000 shuffles, fixed seed) asks whether the observed ratio is "
                + "closer to φ than shuffled verse counts. It keeps the metric fixed, the sum of sura number and verse count, so it "
                + "does not correct for choosing that metric. The deviation from φ is reported on each text version in the table.");
        }

        yield return ("The book method is primary",
            "The method of the book was adopted by the author on 2026-12-05 (method-for-chapter.md). Alternative rules are "
            + "shown beside its verdicts for comparison. They do not replace those verdicts.");
        yield return ("The word rule was fixed after the counts were seen",
            "The word rule in method-for-chapter.md was written down after the counts had been seen. It is not a prediction "
            + "made in advance.");
        yield return ("The 256-method comparison is not recomputed here",
            "method-for-chapter.md compares 256 counting methods (method-check.py). This report does not recompute that comparison.");
        yield return ("What a pass proves",
            "A pass shows that the measured value satisfies the claim under the stated rules on this text. It does not show "
            + "that the rules were chosen before the count, and a count that matches a claim does not show intent.");
    }

    /// <summary>The method paragraphs, computed where a figure is stated.</summary>
    public static IReadOnlyList<string> Method(BookReportModel m)
    {
        string Jummal(string letter) => BookRules.Jummal(letter).ToString(Inv);
        return
        [
            $"Text: quran_simple.txt, read from the app repository. Version B has {m.VerseCounts[TextVersions.B].ToString(Inv)} "
            + "verses, numbered only: the verse-0 Bismillahs above the suras are not counted, and 9:128–129 are kept.",
            "The Arabic is not altered: no verse is removed, no letter added, replaced or reinterpreted. Letters and words are "
            + "counted as written. ة is not ه, and the initial of sura 68 is one ن.",
            "Hamza: the hamza is a sound mark. The carrier counts and the hamza itself never does. ؤ counts as و "
            + $"(value {Jummal("ؤ")}), ئ counts as ي (value {Jummal("ئ")}), and ء is not a letter "
            + $"(letter count {BookRules.LetterCount("ء").ToString(Inv)}).",
            $"Letter values are ḥisāb al-jummal (abjad numerals). ة has the value {Jummal("ة")}, as ت. "
            + $"ى has the value {Jummal("ى")}, as ي.",
            "Word rule: a word is counted in its singular, with any attached particle (و ف ب ك ل), the article and the "
            + "accusative alif. Forms with a pronoun suffix, duals, plurals and other words sharing the letters are not counted. "
            + "For the name of God, every form containing the name counts, including the oath forms and اللهم. A claim about a "
            + "plural counts that plural under the same particles.",
        ];
    }

    /// <summary>The paragraph above the four-version tables.</summary>
    public static string VersionsIntro(BookReportModel m)
    {
        var v = m.VerseCounts;
        return "Each claim is measured on four versions. The book verdict is version B. A, C and D show how the verdict depends "
             + "on the text version. A is the text as loaded, C removes 9:128–129, and D removes 9:128–129 and the verse-0 "
             + "Bismillahs. N/A means the claim's subject, 9:128–129, is absent from that version, so nothing is measured; it is "
             + $"not a failure. Verses per version: A {v[TextVersions.A].ToString(Inv)}, B {v[TextVersions.B].ToString(Inv)}, "
             + $"C {v[TextVersions.C].ToString(Inv)}, D {v[TextVersions.D].ToString(Inv)}.";
    }

    /// <summary>The paragraph above the alternative-rule table.</summary>
    public static string AlternativesIntro(BookReportModel m)
    {
        int disputed = m.Alternatives.Count(a => a.Kind == ReportAlternativeKind.Disputed);
        int primary = m.Alternatives.Count(a => a.Kind == ReportAlternativeKind.PreviousPrimary);
        int hamza = m.Alternatives.Count(a => a.Kind == ReportAlternativeKind.PreviousHamza);
        return $"{m.Alternatives.Count.ToString(Inv)} alternative readings are shown beside the book verdict and do not replace it: "
             + $"{disputed.ToString(Inv)} disputed readings, {primary.ToString(Inv)} previous primary rules and "
             + $"{hamza.ToString(Inv)} previous hamza rules. The previous rules are kept for comparison.";
    }

    /// <summary>The paragraphs of the evidence section.</summary>
    public static IReadOnlyList<string> EvidenceIntro(BookReportModel m) =>
    [
        "Any arbitrary number is a multiple of 19 with probability about 1 in 19, and a search over many counts produces "
        + "hits by construction. This section records what kind of claim each is. It does not change a verdict.",
    ];

    /// <summary>What an evidence class means in this report, with the figure it is computed from.</summary>
    public static string EvidenceMeaning(BookReportModel m, EvidenceClass cls)
    {
        switch (cls)
        {
            case EvidenceClass.PreRegistered:
                return "Structural claim: follows from the sura and verse structure or from the Bismillah. The engine applies no search correction.";
            case EvidenceClass.Selected:
                return "Drawn from a family of checks, or found by search or transcribed from the site. The family table gives the "
                     + "family's size and the hits chance gives, or marks them not applicable where no 1-in-19 expectation exists.";
            case EvidenceClass.BelowChance:
                return "Its family produced fewer multiples of 19 than chance gives on this text. The family table gives the ratio.";
            case EvidenceClass.Unreproducible:
                var alternatives = m.Alternatives
                    .Count(a => m.Find(a.Id)?.Evidence == EvidenceClass.Unreproducible && a.OnBook.Status == VerdictStatus.Holds);
                return "No alternative counting rule in this report makes it hold. Alternatives that hold: "
                     + $"{alternatives.ToString(Inv)}.";
            case EvidenceClass.Probe:
                return "Recorded for reference; asserts nothing.";
            default:
                return string.Empty;
        }
    }

    /// <summary>The paragraph introducing the null-model test.</summary>
    public static string NullModelIntro(PermutationTest.Report nullModel) =>
        "Each run replaces every letter of each sura used in the initial-letter sets with a letter drawn from the "
        + "distribution of letters in the whole text, keeping the sura's letter count, and then recounts each sura's "
        + "letters for each set. The count is the number of per-sura totals divisible by 19; a sura listed in two sets "
        + "counts twice. The test asks whether the real text gives more such totals than letter-matched random text does. "
        + "Combined totals, such as the letters of suras 7, 19 and 38 taken together, are not tested. "
        + "Letters are counted with the book's letter rules on version B, and the test ran "
        + $"{nullModel.Runs.ToString("N0", Inv)} times."
        + (nullModel.Runs == 10_000 ? "" : $" These figures come from {nullModel.Runs.ToString("N0", Inv)} runs, not the 10,000 runs of the committed report.");

    /// <summary>
    /// The verdict paragraphs of the null-model test. The primary result is version B with the book's letter
    /// rules; the three comparisons follow, whatever their figures.
    /// </summary>
    public static IReadOnlyList<string> NullModelResult(NullModelSet set)
    {
        var b = set.BookVersionB;
        return
        [
            b.PValue < 0.05
                ? $"On version B, with the book's letter rules, the real text gives {Totals(b)}. p = {P(b)}, below 0.05."
                : $"On version B, with the book's letter rules, the real text gives {Totals(b)}. p = {P(b)}, which is not below 0.05.",
            "A result below 0.05 says that the real text has more per-sura totals divisible by 19 than letter-matched random text. "
            + "It does not show intent, which counting cannot show (method-for-chapter.md).",
            $"Comparison, version B with the default letter reader: {Totals(set.DefaultVersionB)}, p = {P(set.DefaultVersionB)}.",
            $"Comparison, version A as loaded with the default letter reader: {Totals(set.DefaultVersionA)}, p = {P(set.DefaultVersionA)}.",
            $"Comparison, version A as loaded with the book's letter rules: {Totals(set.BookVersionA)}, p = {P(set.BookVersionA)}.",
        ];
    }

    private static string Totals(PermutationTest.Report r) =>
        $"{r.ObservedTotal.ToString(Inv)} per-sura totals divisible by 19, against a null mean of {r.NullMean.ToString("F2", Inv)}";

    private static string P(PermutationTest.Report r) => r.PValue.ToString("F4", Inv);

    /// <summary>The paragraph introducing the claim tables.</summary>
    public static string ClaimTablesIntro() =>
        "Grouped by family. Expected is the value the claim states. Measured is the value on version B; for a "
        + "congruence it is the remainder. Evidence is the class from the evidence section.";

    /// <summary>The heading of one family's claim table.</summary>
    public static string FamilyHeading(string title, IReadOnlyList<ReportClaim> claims) =>
        $"{title}: {claims.Count(c => c.Holds).ToString(Inv)} of {claims.Count(c => c.IsAssertion).ToString(Inv)} hold on version B";

    /// <summary>The label of a verdict in a table.</summary>
    public static string VerdictLabel(ReportClaim claim) =>
        !claim.IsAssertion ? "PROBE" : claim.Holds ? "HOLDS" : "FAILS";

    /// <summary>The cell text for one verdict on one version: status and value.</summary>
    public static string VersionCell(VersionVerdict v) => v.Status switch
    {
        VerdictStatus.Holds => $"HOLDS {Typeset.Clean(v.Computed)}",
        VerdictStatus.Fails => $"FAILS {Typeset.Clean(v.Computed)}",
        VerdictStatus.NotApplicable => "N/A",
        VerdictStatus.Probe => $"PROBE {Typeset.Clean(v.Computed)}",
        _ => "?",
    };
}
