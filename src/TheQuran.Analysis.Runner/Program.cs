using System.Numerics;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.GoldenRatio;
using TheQuran.Analysis.Metrics;
using TheQuran.Analysis.Output;
using TheQuran.Analysis.Patterns;
using TheQuran.Analysis.WordAnalysis;

var runner = new AnalysisRunner();
await runner.RunAsync(args);

public class AnalysisRunner
{
    public async Task RunAsync(string[] args)
    {
        string resourcesDir = GetArg(args, "--resources", FindResourcesDir());
        string outputBase   = GetArg(args, "--output", Path.Combine(AppContext.BaseDirectory, "output"));
        string inputFile    = HasArg(args, "--file")
            ? GetArg(args, "--file", "")
            : ResolveQuranFile(resourcesDir);

        Console.WriteLine("=== Code 19 ===");
        Console.WriteLine("Quran Mathematical Analysis Engine\n");

        string outputDir = Path.Combine(outputBase, "output");
        try
        {
            await RunOneAsync(inputFile, outputDir, []);
            Console.WriteLine($"\nComplete. Output in {outputDir}/");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }

    private static async Task<List<FactResult>> RunOneAsync(string inputFile, string outputDir,
        (int Sura, int Verse)[] exclusions)
    {
        List<VerseMetrics>?  verses      = null;
        List<SuraMetrics>?   suras       = null;
        List<FactResult>?    facts       = null;
        List<WordStats>?     words       = null;
        PatternReport?       patterns    = null;
        StatisticsReport?    stats       = null;
        Dictionary<string, (int, int, bool)>? syndrome  = null;
        List<CompositeLetterResult>?      composite     = null;
        List<VerseHit>?                   verseHits     = null;
        List<NullModelRow>?               nullModel     = null;
        List<LetterStat>?                 letterStats   = null;
        LinearCodeResult?                 gf19          = null;
        ExtendedCodeResult?               gf19Ext       = null;
        CoreCoverageMatrix?               coverage      = null;
        GoldenRatioReport?                goldenRatio   = null;

        Console.WriteLine("Loading Quran data...");
        var quranFull = QuranLoader.Load(inputFile);
        var quran     = exclusions.Length > 0
            ? quranFull.Without(exclusions)
            : quranFull;

        Console.WriteLine("Normaliser validation...");
        ValidateNormaliser(quranFull, exclusions.Length > 0);

        Console.WriteLine("Computing verse & sura metrics...");
        (verses, suras) = MetricsEngine.ComputeAll(quran);

        Console.WriteLine("Checking physical facts...");
        facts = PhysicalFacts.CheckAll(quran);

        Console.WriteLine("Computing Code-19 hash syndrome...");
        syndrome = HashEngine.ComputeSyndrome(quran);
        coverage = HashEngine.ComputeCoreCoverageMatrix(quran);

        Console.WriteLine("Analysing word frequencies...");
        words = WordFrequencyEngine.Analyze(quran);

        Console.WriteLine("Searching for novel patterns...");
        patterns = PatternEngine.FindAll(quran, suras);

        Console.WriteLine("Running statistical tests...");
        stats = StatisticsEngine.RunAll(suras, words);

        Console.WriteLine("Composite letter analysis...");
        composite = CompositeLetterEngine.FindAll(suras);

        Console.WriteLine("Verse-level divisibility scan...");
        verseHits = VerseDiscoveryEngine.FindAll(quran);

        Console.WriteLine("Letter distribution statistics...");
        letterStats = LetterStatsEngine.Compute(suras);
        nullModel   = NullModelEngine.Compute(quran, patterns.Discovery.Letters, patterns.Discovery.SuraRanges);

        Console.WriteLine("GF(19) parity-check matrix...");
        gf19    = GF19LinearCode.Compute(quran, suras);
        gf19Ext = GF19LinearCode.ComputeExtended(quran, suras, gf19);

        Console.WriteLine("Golden Ratio & Fibonacci analysis...");
        goldenRatio = GoldenRatioEngine.AnalyzeAll(quran, suras);

        Console.WriteLine("Exporting output files...");
        await CsvExporter.ExportAll(quran, verses, suras, facts,
            words, patterns, syndrome,
            composite, verseHits, nullModel, letterStats, gf19, gf19Ext!,
            coverage!, outputDir, goldenRatio);

        PrintSummary(facts!, syndrome!, words!, patterns!, stats!, composite!, verseHits!, nullModel!, gf19!, gf19Ext!, coverage!, goldenRatio!, outputDir);
        return facts!;
    }

    private static void ValidateNormaliser(QuranText q, bool hasExclusions)
    {
        if (q.SuraCount != 114)
            throw new Exception($"Expected 114 suras, got {q.SuraCount}");
        if (!hasExclusions && q.TotalVerseCount != 6236 && q.TotalVerseCount != 6348)
            throw new Exception($"Unexpected verse count: {q.TotalVerseCount}");
        if (q[1][0].LetterCount != 19)
            throw new Exception($"Bismillah (1:1) must be 19 letters, got {q[1][0].LetterCount}");
        if (q.NumberedCount(96) != 19)
            throw new Exception($"Sura 96 must have 19 numbered verses, got {q.NumberedCount(96)}");
        var refC2 = BigInteger.Parse("119171211191843");
        var actualC2 = BigInteger.Parse(string.Concat("1", string.Concat(q[1].Select(v => v.LetterCount.ToString()))));
        if (actualC2 != refC2)
            Console.WriteLine($"[WARNING] C2 differs from Khalifa reference: actual={actualC2} ref={refC2} (expected with simple-clean text)");
    }

    private static void PrintSummary(
        List<FactResult> facts,
        Dictionary<string, (int, int, bool)> syndrome,
        List<WordStats> words,
        PatternReport patterns,
        StatisticsReport stats,
        List<CompositeLetterResult> composite,
        List<VerseHit> verseHits,
        List<NullModelRow> nullModel,
        LinearCodeResult gf19,
        ExtendedCodeResult gf19Ext,
        CoreCoverageMatrix coverage,
        GoldenRatioReport goldenRatio,
        string outputDir)
    {
        int factsPassing = facts.Count(f => f.IsAssertion && f.Passes);
        int factsAsserted = facts.Count(f => f.IsAssertion);
        int factsProbes  = facts.Count(f => !f.IsAssertion);
        int syndromeOk   = syndrome.Count(kv => kv.Value.Item3);
        int div19Words   = words.Count(w => w.CountDivisibleBy19 && w.Count >= 19);

        var disc         = patterns.Discovery;
        int coreCovered  = gf19.Coverage.WeightDistribution.Skip(1).Sum();
        int extCovered   = gf19Ext.Coverage.WeightDistribution.Skip(1).Sum();
        int coveredLetters = coverage.TotalLetters - coverage.UncoveredLetters;
        double covPct = coverage.TotalLetters > 0 ? (double)coveredLetters / coverage.TotalLetters * 100 : 0;

        Console.WriteLine();
        Console.WriteLine($"{"Metric",-40} Result");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"Physical Facts passing",-40} {factsPassing}/{factsAsserted}" + (factsProbes > 0 ? $"  (+{factsProbes} probe)" : ""));
        Console.WriteLine($"{"Hash syndrome (core 14)",-40} {syndromeOk}/14 ≡ 0 (mod 19)");
        Console.WriteLine($"{"Words with freq ÷19",-40} {div19Words}");
        Console.WriteLine($"{"Mirror pair patterns",-40} {patterns.SuraPairPatterns.Count}");
        Console.WriteLine($"{"Cumulative milestones",-40} {patterns.CumulativeMilestones.Count}");
        Console.WriteLine($"{"Letter×sura (single) ÷19",-40} {disc.Letters.SingleSura.Count}");
        Console.WriteLine($"{"Letter×range ÷19",-40} {disc.Letters.Ranges.Count}");
        Console.WriteLine($"{"Letter-pair×sura ÷19",-40} {disc.Letters.Pairs.Count}");
        Console.WriteLine($"{"Letter×group ÷19",-40} {disc.Letters.Groups.Count}");
        Console.WriteLine($"{"Metric×sura-range ÷19",-40} {disc.SuraRanges.Count}");
        Console.WriteLine($"{"Composite letter combos ÷19",-40} {composite.Count}");
        Console.WriteLine($"{"Verses with metric ÷19",-40} {verseHits.Count}");
        Console.WriteLine($"{"GF(19) core rank",-40} {gf19.Rank} / {gf19.Constraints.Count} constraints");
        Console.WriteLine($"{"GF(19) core covered cols",-40} {coreCovered} / {gf19.N}");
        Console.WriteLine($"{"GF(19) extended constraints",-40} {gf19Ext.TotalConstraints} (+A:{gf19Ext.TypeA_SuraTotal} +B:{gf19Ext.TypeB_AbjadWeighted} +C:{gf19Ext.TypeC_Specific})");
        Console.WriteLine($"{"GF(19) extended rank",-40} {gf19Ext.Rank}");
        Console.WriteLine($"{"GF(19) extended covered",-40} {extCovered} / {gf19.N}");
        Console.WriteLine($"{"GF(19) max avalanche depth",-40} {gf19Ext.Coverage.MaxWeight}");
        Console.WriteLine($"{"GF(19) syndrome all-zero",-40} {(gf19.AllPass ? "YES" : "NO")}");
        Console.WriteLine($"{"LC residue χ² significant",-40} {(stats.LcResidues.SignificantlyNonUniform ? "YES" : "NO")}");
        Console.WriteLine($"{"Coverage depth (max / mean)",-40} {coverage.MaxDepth} / {coverage.MeanDepthAll:F3}  ({covPct:F1}% covered)");
        Console.WriteLine($"{"Output directory",-40} {outputDir}");

        Console.WriteLine();
        Console.WriteLine("--- Golden Ratio & Fibonacci ---");
        Console.WriteLine($"{"Sura-sum ratio",-40} {goldenRatio.SuraSumRatio.Ratio:F6} (φ={goldenRatio.SuraSumRatio.Phi:F6}, dev={goldenRatio.SuraSumRatio.DeviationPercent:F4}%)");
        Console.WriteLine($"{"Even-sum = 6236?",-40} {(goldenRatio.EvenOddIdentity.EvenMatches ? "YES" : "NO")} ({goldenRatio.EvenOddIdentity.EvenSumTotal})");
        Console.WriteLine($"{"Odd-sum = 6555?",-40} {(goldenRatio.EvenOddIdentity.OddMatches ? "YES" : "NO")} ({goldenRatio.EvenOddIdentity.OddSumTotal})");
        Console.WriteLine($"{"57/57 median split",-40} {(goldenRatio.MedianSplit.IsExactSplit ? "YES" : "NO")} (>{goldenRatio.MedianSplit.Boundary}:{goldenRatio.MedianSplit.LongCount}, <:{goldenRatio.MedianSplit.ShortCount}, =:{goldenRatio.MedianSplit.AtBoundary})");
        Console.WriteLine($"{"Block symphony",-40} {(goldenRatio.BlockSymphony.AllPatternsHold ? "YES" : "NO")}");
        Console.WriteLine($"{"Fib verse-count suras",-40} {goldenRatio.FibonacciAnalysis.SurahsWithFibVerseCount.Count} suras: [{string.Join(", ", goldenRatio.FibonacciAnalysis.SurahsWithFibVerseCount)}]");
        Console.WriteLine($"{"Permutation test (φ)",-40} {goldenRatio.PermutationTest.Summary}");
    }

    private static string FindResourcesDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "resources");
            if (File.Exists(Path.Combine(candidate, "Quran", "quran_simple.txt")) ||
                File.Exists(Path.Combine(candidate, "quran_simple.txt")) ||
                File.Exists(Path.Combine(candidate, "quran.json")))
                return candidate;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Cannot locate resources/ from " + AppContext.BaseDirectory);
    }

    private static string ResolveQuranFile(string resourcesDir)
    {
        // Prefer Bismillah-inclusive editions (unnumbered Bismillahs in verse 1 text)
        var nestedBism = Path.Combine(resourcesDir, "Quran", "quran_simple_bismillah.txt");
        if (File.Exists(nestedBism)) return nestedBism;
        var simpleBism = Path.Combine(resourcesDir, "quran_simple_bismillah.txt");
        if (File.Exists(simpleBism)) return simpleBism;
        var nested = Path.Combine(resourcesDir, "Quran", "quran_simple.txt");
        if (File.Exists(nested)) return nested;
        var simple = Path.Combine(resourcesDir, "quran_simple.txt");
        if (File.Exists(simple)) return simple;
        var json = Path.Combine(resourcesDir, "quran.json");
        if (File.Exists(json)) return json;
        throw new FileNotFoundException(
            $"No Quran data file found in {resourcesDir}. Tried: quran_simple_bismillah.txt, quran_simple.txt, quran.json");
    }

    private static bool HasArg(string[] args, string flag)
        => args.Contains(flag);

    private static string GetArg(string[] args, string flag, string defaultValue)
    {
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == flag) return args[i + 1];
        return defaultValue;
    }

    private static (int Sura, int Verse)[] ParseExclusions(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return [];
        return [.. raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(token =>
            {
                var parts = token.Trim().Split(':');
                return (int.Parse(parts[0]), int.Parse(parts[1]));
            })];
    }
}
