using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.Report;

// Optional: --runs N sets the number of null-model runs for all four runs (default 10,000, the committed figure).
var runs = ParseRuns(args);

var repoRoot = QuranSource.RepositoryRoot();
var quranFile = QuranSource.Require("quran_simple.txt");
var analysisDir = Path.Combine(repoRoot, "documents", "analysis");
var markdownPath = Path.Combine(analysisDir, "claim-verdicts.md");

Console.WriteLine("Loading Quran data...");
var quran = QuranLoader.Load(quranFile);

Console.WriteLine("Checking claims on the four text versions...");
var matrix = ClaimVerdictMatrix.Evaluate(quran);

ClaimVerdictMarkdown.Write(matrix, markdownPath);
Console.WriteLine($"  wrote {markdownPath}");
foreach (var v in Enum.GetValues<TextVersions>())
    Console.WriteLine($"  version {v}: {matrix.Holds(v)} hold, {matrix.Fails(v)} fail, {matrix.NotApplicable(v)} not applicable");

// The book verdict is version B. The Word documents are built from version B; version A appears only as a comparison.
var textB = TextVersionFactory.Derive(quran, TextVersions.B);
var bookFacts = ClaimChecks.CheckAll(textB);
foreach (var edition in Enum.GetValues<ClaimEdition>())
{
    var model = new BookReportModel(edition, quran, matrix, bookFacts);
    Console.WriteLine($"{edition} (book verdict, version B): {model.HoldCount} hold, {model.FailCount} fail, {model.ProbeCount} probe");
}

Console.WriteLine($"Running the null-model test, four runs of {runs:N0} each...");
var nullSet = new NullModelSet(
    BookVersionB: PermutationTest.Run(textB, runs, reader: LetterReaders.Book),
    DefaultVersionB: PermutationTest.Run(textB, runs, reader: LetterReaders.Default),
    DefaultVersionA: PermutationTest.Run(quran, runs, reader: LetterReaders.Default),
    BookVersionA: PermutationTest.Run(quran, runs, reader: LetterReaders.Book));
Console.WriteLine($"  B, book letters (primary): {nullSet.BookVersionB.ObservedTotal} per-sura totals divisible by 19, null mean {nullSet.BookVersionB.NullMean:F2}, p = {nullSet.BookVersionB.PValue:F4}");
Console.WriteLine($"  B, default letters: {nullSet.DefaultVersionB.ObservedTotal}, null mean {nullSet.DefaultVersionB.NullMean:F2}, p = {nullSet.DefaultVersionB.PValue:F4}");
Console.WriteLine($"  A, default letters: {nullSet.DefaultVersionA.ObservedTotal}, null mean {nullSet.DefaultVersionA.NullMean:F2}, p = {nullSet.DefaultVersionA.PValue:F4}");
Console.WriteLine($"  A, book letters: {nullSet.BookVersionA.ObservedTotal}, null mean {nullSet.BookVersionA.NullMean:F2}, p = {nullSet.BookVersionA.PValue:F4}");

foreach (var (edition, fileName) in new[]
{
    (ClaimEdition.Khalifa, "Code19-Khalifa-Claims.docx"),
    (ClaimEdition.Project, "Code19-Project-Findings.docx"),
})
{
    var model = new BookReportModel(edition, quran, matrix, bookFacts,
        edition == ClaimEdition.Khalifa ? nullSet : null);
    var path = Path.Combine(analysisDir, fileName);
    Console.WriteLine($"{edition}: {model.HoldCount}/{model.AssertedCount} hold on version B, writing...");
    new WordReport(model).Generate(path);
    Console.WriteLine($"  wrote {path} ({new FileInfo(path).Length:N0} bytes)");
}

static int ParseRuns(string[] args)
{
    for (int i = 0; i < args.Length; i++)
    {
        if (args[i] != "--runs") continue;
        if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out int n) || n < 1)
            throw new ArgumentException("--runs needs a whole number of at least 1.");
        return n;
    }
    return 10_000;
}
