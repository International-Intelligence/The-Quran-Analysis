using System.Text;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Renders the four-version verdict matrix and the alternative readings as Markdown. This is the
/// report that needs no licence; the Word documents carry the same figures.
/// </summary>
public static class ClaimVerdictMarkdown
{
    private static readonly TextVersions[] Versions = Enum.GetValues<TextVersions>();

    /// <summary>Renders the matrix to Markdown.</summary>
    public static string Render(ClaimVerdictMatrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        var sb = new StringBuilder();
        sb.AppendLine("# Claim verdicts across four text versions");
        sb.AppendLine();
        sb.AppendLine($"Generated {DateTime.Today:dd MMMM yyyy} by `TheQuran.Analysis.Report` from `quran_simple.txt` in the app repository (`The Quran/resources/Quran/`, or the folder named by `QURAN_SOURCE`). " +
                      "Each figure is computed by the engine; nothing is typed in. The primary verdicts use the primary counting rules. " +
                      "The alternative readings are listed separately and do not replace them.");
        sb.AppendLine();

        sb.AppendLine("## Method");
        sb.AppendLine();
        sb.AppendLine("The book verdict of each claim is its verdict on version B, under the method of the book " +
                      "(`documents/analysis/method-for-chapter.md`): the text is never altered, numbered verses only, " +
                      "9:128–129 kept, words identified as written, one word rule. " +
                      "Hamza carrier rule: the hamza is a sound mark, so the carrier counts and the hamza itself never does. " +
                      "ؤ counts as و (6), ئ as ي (10, counted with ي and ى), and ء is not a letter (0). " +
                      "ى is yā' (10) and ة is 400. A and C and D are sensitivity columns under the same rules. " +
                      "Figures are ḥisāb al-jummal (abjad numerals) where a claim uses letter values.");
        sb.AppendLine();

        sb.AppendLine("## The four versions");
        sb.AppendLine();
        sb.AppendLine("| Version | Verse-0 Bismillahs | 9:128–129 | Verses |");
        sb.AppendLine("|---|---|---|---|");
        foreach (var v in Versions)
        {
            sb.AppendLine($"| {v} | {(TextVersionFactory.WithoutBismillahs(v) ? "removed" : "counted")} | " +
                          $"{(TextVersionFactory.WithoutNine128To129(v) ? "removed" : "included")} | {matrix.VerseCounts[v]} |");
        }
        sb.AppendLine();

        sb.AppendLine("## Summary");
        sb.AppendLine();
        sb.AppendLine("| Version | Hold | Fail | Not applicable | Probe |");
        sb.AppendLine("|---|---|---|---|---|");
        foreach (var v in Versions)
        {
            int probes = matrix.Rows.Count(r => r.Versions[v].Status == VerdictStatus.Probe);
            sb.AppendLine($"| {v} | {matrix.Holds(v)} | {matrix.Fails(v)} | {matrix.NotApplicable(v)} | {probes} |");
        }
        sb.AppendLine();
        sb.AppendLine("Not applicable is not a failure. N04 and A1 concern 9:128–129, which versions C and D do not contain, " +
                      "so nothing is measured there. Probes assert nothing and are excluded from the hold and fail counts.");
        sb.AppendLine();

        sb.AppendLine("## Verdicts");
        sb.AppendLine();
        sb.AppendLine("| ID | Claim | Expected | Book (B) | A | C | D |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var r in matrix.Rows)
        {
            sb.Append($"| {r.FactId} | {Escape(r.Description)} | {Escape(r.Expected)} | {Cell(r.Versions[TextVersions.B])} |");
            foreach (var v in new[] { TextVersions.A, TextVersions.C, TextVersions.D })
                sb.Append($" {Cell(r.Versions[v])} |");
            sb.AppendLine();
        }
        sb.AppendLine();

        sb.AppendLine("## Alternative counting rules");
        sb.AppendLine();
        sb.AppendLine("Alternative rules are shown beside the book verdict and do not replace it. Two kinds appear: the six disputed " +
                      "readings (P02's list was selected with the target known, so its match is not independent evidence; N20's " +
                      "range is 1:1 to 9:127 only), the previous primary rule of every claim whose book verdict changed (default " +
                      "normaliser: ة folded to ت, ى to ا), and the previous hamza rule (ء counted as a letter, ؤ and ئ not folded) " +
                      "for every claim whose value or verdict changed under the carrier rule. The previous rules are kept for comparison.");
        sb.AppendLine();
        sb.AppendLine("| ID | Book (B) | Alternative rule | Expected | A | B | C | D |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var alt in matrix.Alternatives)
        {
            var primary = matrix.Rows.First(r => r.FactId == alt.FactId).Versions[TextVersions.B];
            sb.Append($"| {alt.FactId} | {Cell(primary)} | {Escape(alt.Rule)} | {Escape(alt.Expected)} |");
            foreach (var v in Versions)
                sb.Append($" {Cell(alt.Versions[v])} |");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    /// <summary>Renders the matrix and writes it to <paramref name="path"/> as UTF-8.</summary>
    public static void Write(ClaimVerdictMatrix matrix, string path)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        File.WriteAllText(path, Render(matrix), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static string Cell(VersionVerdict verdict) => verdict.Status switch
    {
        VerdictStatus.Holds => $"HOLDS: {Escape(verdict.Computed)}",
        VerdictStatus.Fails => $"FAILS: {Escape(verdict.Computed)}",
        VerdictStatus.NotApplicable => "N/A",
        VerdictStatus.Probe => $"PROBE: {Escape(verdict.Computed)}",
        _ => "?",
    };

    private static string Escape(string text) => text.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
}
