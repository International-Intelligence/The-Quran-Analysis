using Syncfusion.Licensing;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.Report;

var repoRoot = FindRepoRoot();
var quranFile = Path.Combine(repoRoot, "resources", "Quran", "quran_simple.txt");
var fontDir = Path.Combine(repoRoot, "assets", "fonts", "ttf");
var outputDir = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(repoRoot, "documents", "analysis");

SyncfusionLicenseProvider.RegisterLicense(ReadLicenseKey());

Console.WriteLine("Loading Quran data...");
var quran = QuranLoader.Load(quranFile);

Console.WriteLine("Checking claims...");
var facts = PhysicalFacts.CheckAll(quran);

Console.WriteLine("Running the null-model test (10,000 runs)...");
var permutation = PermutationTest.Run(quran, 10_000);
Console.WriteLine($"  {permutation.ObservedTotal} divisible vs null mean {permutation.NullMean:F2}, p = {permutation.PValue:F4}");

Directory.CreateDirectory(outputDir);

foreach (var (edition, fileName) in new[]
{
    (ClaimEdition.Khalifa, "Code19-Khalifa-Claims.pdf"),
    (ClaimEdition.Project, "Code19-Project-Findings.pdf"),
})
{
    var report = new VerdictReport(edition, facts, fontDir, permutation);
    var path = Path.Combine(outputDir, fileName);
    Console.WriteLine($"{edition}: {report.Passing}/{report.Passing + report.Failing} hold — rendering...");
    report.Generate(path);
    Console.WriteLine($"  wrote {path} ({new FileInfo(path).Length:N0} bytes)");
}

// The Syncfusion license key is supplied via the SYNCFUSION_LICENSE_KEY environment variable.
static string ReadLicenseKey()
{
    var key = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
    if (string.IsNullOrWhiteSpace(key))
        throw new InvalidOperationException(
            "The SYNCFUSION_LICENSE_KEY environment variable is not set. Set it to a valid Syncfusion license key before running the report.");
    return key;
}

static string FindRepoRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        if (File.Exists(Path.Combine(dir.FullName, "resources", "Quran", "quran_simple.txt")))
            return dir.FullName;
        dir = dir.Parent;
    }
    throw new DirectoryNotFoundException(
        "Cannot locate resources/Quran/quran_simple.txt from " + AppContext.BaseDirectory);
}
