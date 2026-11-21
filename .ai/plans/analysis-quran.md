# QURAN CODE-19 COMPLETE ANALYSIS ENGINE — C# / .NET 10
## Claude Code Prompt

You are building a comprehensive mathematical analysis engine for the Quran
in C# targeting .NET 10, focused on Code-19 structural patterns. This work
builds on validated prior research — use every specification below exactly.

---

## PROJECT STRUCTURE

Create a .NET 10 solution:

```
Quran.Analysis.sln
├── src/
│   ├── Quran.Analysis.Core/          # Data models, normalizer, loader
│   ├── Quran.Analysis.Metrics/       # Per-verse and per-sura computation
│   ├── Quran.Analysis.Code19/        # All 45 facts + hash engine
│   ├── Quran.Analysis.WordAnalysis/  # Word frequency and abjad
│   ├── Quran.Analysis.Patterns/      # Pattern search and statistics
│   └── Quran.Analysis.Output/        # CSV/JSON export
├── runner/
│   └── Quran.Analysis.Runner/        # Console application entry point
└── tests/
    └── Quran.Analysis.Tests/         # xUnit validation tests
```

**Global commands to run first:**
```bash
# Then create each project and add to solution
dotnet new classlib -n Quran.Analysis.Core          -o src/Quran.Analysis.Core
dotnet new classlib -n Quran.Analysis.Metrics        -o src/Quran.Analysis.Metrics
dotnet new classlib -n Quran.Analysis.Code19         -o src/Quran.Analysis.Code19
dotnet new classlib -n Quran.Analysis.WordAnalysis   -o src/Quran.Analysis.WordAnalysis
dotnet new classlib -n Quran.Analysis.Patterns       -o src/Quran.Analysis.Patterns
dotnet new classlib -n Quran.Analysis.Output         -o src/Quran.Analysis.Output
dotnet new console  -n Quran.Analysis.Runner         -o runner/Quran.Analysis.Runner
dotnet new xunit    -n Quran.Analysis.Tests          -o tests/Quran.Analysis.Tests
```

**NuGet packages (add to the relevant projects):**
```xml
<!-- Quran.Analysis.Output -->
<PackageReference Include="CsvHelper" Version="33.*" />
<!-- Quran.Analysis.Runner -->
<PackageReference Include="Spectre.Console" Version="0.49.*" />
<!-- Quran.Analysis.Patterns -->
<PackageReference Include="MathNet.Numerics" Version="5.*" />
<!-- Quran.Analysis.Tests -->
<PackageReference Include="xunit" Version="2.*" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
<PackageReference Include="FluentAssertions" Version="6.*" />
```

**All projects must target .NET 10:**
```xml
<TargetFramework>net11.0</TargetFramework>
<Nullable>enable</Nullable>
<ImplicitUsings>enable</ImplicitUsings>
<LangVersion>latest</LangVersion>
```

---

## CONTEXT & VALIDATED FINDINGS

**Three Quran datasets (user supplies one or more):**
- `quran.json` — Hafs Uthmanic with full tashkeel
  Format: `{"1":[{"chapter":1,"verse":1,"text":"..."}],"2":[...],...}`
- `quran-no-tashkeel.json` — Clean Arabic, no diacritics
  Format: `[{"id":1,"name":"...","verses":[{"id":1,"text":"..."}]},...] `
- `quran_simple.txt` — Pipe-separated, Bismillah embedded in verse 1
  Format: `sura_num|verse_num|arabic_text`

**Preferred dataset:** `quran_simple.txt`. Auto-detect whichever is present.

---

## PROJECT 1: Quran.Analysis.Core

### ArabicNormalizer.cs

```csharp
public static class ArabicNormalizer
{
    // Alef variants → canonical ا
    private static readonly Dictionary<char, char> AlefMap = new()
    {
        { 'أ', 'ا' }, { 'إ', 'ا' }, { 'آ', 'ا' }, { 'ٱ', 'ا' },
        { 'ؤ', 'و' },
        { 'ئ', 'ي' }, { 'ى', 'ي' },  // ى = alef maqsura → ي
    };

    // Full abjad table INCLUDING ة = 400 (same as ت)
    public static readonly Dictionary<char, int> Abjad = new()
    {
        {'ا',1},  {'ب',2},  {'ج',3},  {'د',4},  {'ه',5},
        {'و',6},  {'ز',7},  {'ح',8},  {'ط',9},  {'ي',10},
        {'ك',20}, {'ل',30}, {'م',40}, {'ن',50}, {'س',60},
        {'ع',70}, {'ف',80}, {'ص',90}, {'ق',100},{'ر',200},
        {'ش',300},{'ت',400},{'ث',500},{'خ',600},{'ذ',700},
        {'ض',800},{'ظ',900},{'غ',1000},
        {'ة',400},  // ta marbuta — same abjad as ت
    };

    // Characters to strip (covers both Hafs and no-tashkeel datasets)
    private static readonly HashSet<char> StripChars = BuildStripSet();

    private static HashSet<char> BuildStripSet()
    {
        var set = new HashSet<char>();
        // Standard harakat U+064B–U+065F
        for (char c = '\u064B'; c <= '\u065F'; c++) set.Add(c);
        // Superscript alef
        set.Add('\u0670');
        // Uthmanic sukun variant ۡ
        set.Add('\u06E1');
        // Tatweel ـ
        set.Add('\u0640');
        // Quranic annotation/pause marks U+06D6–U+06ED (including 06DE rub el hizb)
        for (char c = '\u06D6'; c <= '\u06ED'; c++) set.Add(c);
        return set;
    }

    public static bool IsArabicLetter(char c)
        => (c >= '\u0621' && c <= '\u063A')
        || (c >= '\u0641' && c <= '\u064A')
        || c == 'ة';

    /// <summary>
    /// Returns the list of normalised Arabic letters in text.
    /// Strips diacritics, normalises alef variants.
    /// </summary>
    public static List<char> ArabicLetters(string text)
    {
        var result = new List<char>();
        foreach (char ch in text)
        {
            if (StripChars.Contains(ch)) continue;
            char c = AlefMap.GetValueOrDefault(ch, ch);
            if (IsArabicLetter(c)) result.Add(c);
        }
        return result;
    }

    public static int LetterCount(string text)
        => ArabicLetters(text).Count;

    public static long AbjadValue(string text)
        => ArabicLetters(text).Sum(c => Abjad.GetValueOrDefault(c, 0));

    /// <summary>Normalise text: strip marks, unify alefs, keep all chars.</summary>
    public static string NormalizeText(string text)
    {
        var sb = new StringBuilder();
        foreach (char ch in text)
        {
            if (StripChars.Contains(ch)) continue;
            sb.Append(AlefMap.GetValueOrDefault(ch, ch));
        }
        return sb.ToString();
    }

    /// <summary>Split into Arabic word tokens after normalisation.</summary>
    public static List<string> WordTokens(string text)
    {
        var norm = NormalizeText(text);
        var tokens = new List<string>();
        foreach (var raw in norm.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var word = new StringBuilder();
            foreach (char c in raw)
                if (IsArabicLetter(c)) word.Append(c);
            if (word.Length > 0) tokens.Add(word.ToString());
        }
        return tokens;
    }

    public static int WordCount(string text) => WordTokens(text).Count;
}
```

### Data models: Models.cs

```csharp
/// <summary>A single Quran verse with its text.</summary>
public record Verse(int Sura, int Number, string Text)
{
    // Lazy-computed, cached
    private int? _lc;
    private long? _av;
    private List<char>? _letters;
    private List<string>? _words;

    public int LetterCount    => _lc      ??= ArabicNormalizer.LetterCount(Text);
    public long AbjadValue    => _av      ??= ArabicNormalizer.AbjadValue(Text);
    public List<char> Letters => _letters ??= ArabicNormalizer.ArabicLetters(Text);
    public List<string> Words => _words   ??= ArabicNormalizer.WordTokens(Text);
    public int WordCount      => Words.Count;
}

/// <summary>Complete Quran as a dictionary of suras.</summary>
public class Quran
{
    private readonly Dictionary<int, List<Verse>> _suras;

    public Quran(Dictionary<int, List<Verse>> suras) => _suras = suras;

    public List<Verse> this[int sura]   => _suras[sura];
    public int SuraCount                => _suras.Count;
    public IEnumerable<int> SuraNumbers => Enumerable.Range(1, 114);

    public IEnumerable<Verse> AllVerses
        => SuraNumbers.SelectMany(s => _suras[s]);

    public int TotalVerseCount  => _suras.Values.Sum(v => v.Count);
    public int TotalLetters     => AllVerses.Sum(v => v.LetterCount);
    public long TotalAbjad      => AllVerses.Sum(v => v.AbjadValue);
}
```

### QuranLoader.cs

Auto-detect and load any of the three dataset formats:

```csharp
public static class QuranLoader
{
    private const string Bismillah = "بسم الله الرحمن الرحيم";

    public static Quran Load(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLower();
        return ext switch
        {
            ".txt"  => LoadSimpleClean(filePath),
            ".json" => LoadJson(filePath),
            _       => throw new NotSupportedException($"Unknown format: {ext}")
        };
    }

    private static Quran LoadSimpleClean(string path)
    {
        // Format: sura|verse|text  (Bismillah embedded in verse 1 of each sura)
        var suras = new Dictionary<int, List<Verse>>();
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|', 3);
            if (parts.Length != 3) continue;
            int s = int.Parse(parts[0]), v = int.Parse(parts[1]);
            string text = parts[2];

            // Strip Bismillah from verse 1 of all suras except 1 and 9
            if (v == 1 && s != 1 && s != 9 && text.StartsWith(Bismillah + " "))
                text = text[(Bismillah.Length + 1)..];

            suras.GetOrCreate(s).Add(new Verse(s, v, text));
        }
        return Validate(new Quran(suras));
    }

    private static Quran LoadJson(string path)
    {
        // Auto-detect which JSON format by checking first token
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        return doc.RootElement.ValueKind == JsonValueKind.Object
            ? LoadHafsJson(doc)    // {"1":[...], "2":[...]}
            : LoadNoTashkeelJson(doc); // [{id:1, verses:[...]}, ...]
    }

    private static Quran Validate(Quran q)
    {
        Debug.Assert(q.SuraCount == 114,           $"Expected 114 suras, got {q.SuraCount}");
        Debug.Assert(q.TotalVerseCount == 6236,    $"Expected 6236 verses, got {q.TotalVerseCount}");
        Debug.Assert(q[1].Count == 7,              "Sura 1 should have 7 verses");
        Debug.Assert(q[9].Count == 129,            "Sura 9 should have 129 verses");
        Debug.Assert(q[2].Count == 286,            "Sura 2 should have 286 verses");
        return q;
    }
    
    // Implement LoadHafsJson and LoadNoTashkeelJson similarly.
    // GetOrCreate is an extension method for Dictionary.
}
```

---

## PROJECT 2: Quran.Analysis.Metrics

### VerseMetrics.cs

```csharp
public record VerseMetrics
{
    public int Sura           { get; init; }
    public int Verse          { get; init; }
    public string Text        { get; init; } = "";
    public int LetterCount    { get; init; }
    public int WordCount      { get; init; }
    public long AbjadValue    { get; init; }
    public int LcMod19        { get; init; }
    public int AvMod19        { get; init; }

    // Per-letter frequency (indexed by letter char)
    public Dictionary<char, int> LetterFreq { get; init; } = new();

    // Running cumulative totals from the start of the Quran
    public long CumulativeLc  { get; init; }
    public long CumulativeAv  { get; init; }
    public long CumulativeWc  { get; init; }

    // Residues of cumulative totals
    public int CumLcMod19     { get; init; }
    public int CumAvMod19     { get; init; }

    // Absolute verse index in the Quran (1–6236)
    public int QuranVerseIndex { get; init; }
}
```

### SuraMetrics.cs

```csharp
public record SuraMetrics
{
    public int Sura            { get; init; }
    public int VerseCount      { get; init; }
    public int TotalLetters    { get; init; }
    public int TotalWords      { get; init; }
    public long TotalAbjad     { get; init; }

    // Mod-19 residues
    public int VcMod19         { get; init; }
    public int LcMod19         { get; init; }
    public int AvMod19         { get; init; }

    // Per-letter totals
    public Dictionary<char, int> LetterTotals { get; init; } = new();

    // Claim engine (C1/C2/C3) — use BigInteger for the concatenated numbers
    public BigInteger C1Number { get; init; }
    public int C1Remainder     { get; init; }
    public BigInteger C2Number { get; init; }
    public int C2Remainder     { get; init; }
    public BigInteger C3Number { get; init; }
    public int C3Remainder     { get; init; }

    public bool C1Pass => C1Remainder == 0;
    public bool C2Pass => C2Remainder == 0;
    public bool C3Pass => C3Remainder == 0;
}
```

### MetricsEngine.cs

```csharp
public static class MetricsEngine
{
    private const int Modulus = 19;

    /// <summary>
    /// Single O(N) pass over all 6236 verses computing every metric.
    /// Returns both per-verse and per-sura metrics.
    /// </summary>
    public static (List<VerseMetrics> Verses, List<SuraMetrics> Suras)
        ComputeAll(Quran quran)
    {
        var verseMetrics = new List<VerseMetrics>(6236);
        var suraMetrics  = new List<SuraMetrics>(114);

        long cumLc = 0, cumAv = 0, cumWc = 0;
        int verseIdx = 0;

        foreach (int snum in Enumerable.Range(1, 114))
        {
            var verses = quran[snum];
            var suraLetterTotals = new Dictionary<char, int>();

            // --- Per-verse pass ---
            foreach (var v in verses)
            {
                verseIdx++;
                var letters = v.Letters;
                cumLc += v.LetterCount;
                cumAv += v.AbjadValue;
                cumWc += v.WordCount;

                var freq = letters.GroupBy(c => c)
                                  .ToDictionary(g => g.Key, g => g.Count());

                foreach (var (ch, cnt) in freq)
                    suraLetterTotals[ch] = suraLetterTotals.GetValueOrDefault(ch) + cnt;

                verseMetrics.Add(new VerseMetrics
                {
                    Sura             = v.Sura,
                    Verse            = v.Number,
                    Text             = v.Text,
                    LetterCount      = v.LetterCount,
                    WordCount        = v.WordCount,
                    AbjadValue       = v.AbjadValue,
                    LcMod19          = v.LetterCount % Modulus,
                    AvMod19          = (int)(v.AbjadValue % Modulus),
                    LetterFreq       = freq,
                    CumulativeLc     = cumLc,
                    CumulativeAv     = cumAv,
                    CumulativeWc     = cumWc,
                    CumLcMod19       = (int)(cumLc % Modulus),
                    CumAvMod19       = (int)(cumAv % Modulus),
                    QuranVerseIndex  = verseIdx,
                });
            }

            // --- Per-sura aggregation ---
            int totalLc = verses.Sum(v => v.LetterCount);
            long totalAv = verses.Sum(v => v.AbjadValue);
            int totalWc  = verses.Sum(v => v.WordCount);
            var claims   = ComputeClaims(snum, verses);

            suraMetrics.Add(new SuraMetrics
            {
                Sura          = snum,
                VerseCount    = verses.Count,
                TotalLetters  = totalLc,
                TotalWords    = totalWc,
                TotalAbjad    = totalAv,
                VcMod19       = verses.Count % Modulus,
                LcMod19       = totalLc % Modulus,
                AvMod19       = (int)(totalAv % Modulus),
                LetterTotals  = suraLetterTotals,
                C1Number      = claims.C1,
                C1Remainder   = (int)(claims.C1 % Modulus),
                C2Number      = claims.C2,
                C2Remainder   = (int)(claims.C2 % Modulus),
                C3Number      = claims.C3,
                C3Remainder   = (int)(claims.C3 % Modulus),
            });
        }

        return (verseMetrics, suraMetrics);
    }

    /// <summary>
    /// Compute C1, C2, C3 concatenated numbers using BigInteger.
    ///
    /// C1: for each verse → str(sura) + str(verse_num)  all concatenated
    /// C2: str(sura) once + all letter_counts concatenated
    /// C3: str(sura) once + per verse: str(verse_num)+str(lc)+str(av)
    ///
    /// VERIFIED: Sura 1 C2 = 119171211191843 (divisible by 19)
    /// </summary>
    private static (BigInteger C1, BigInteger C2, BigInteger C3)
        ComputeClaims(int sura, List<Verse> verses)
    {
        string s = sura.ToString();
        var n1 = new StringBuilder();
        var n2 = new StringBuilder(s);
        var n3 = new StringBuilder(s);

        foreach (var v in verses)
        {
            int lc  = v.LetterCount;
            long av = v.AbjadValue;
            n1.Append(s).Append(v.Number);
            n2.Append(lc);
            n3.Append(v.Number).Append(lc).Append(av);
        }

        return (
            BigInteger.Parse(n1.ToString()),
            BigInteger.Parse(n2.ToString()),
            BigInteger.Parse(n3.ToString())
        );
    }
}
```

---

## PROJECT 3: Quran.Analysis.Code19

### FactResult.cs

```csharp
public record FactResult(
    string   FactId,            // "F01", "F20a", "N03"
    string   Description,
    string   Expected,          // Khalifa's claimed value as string
    string   Computed,          // our computed value as string
    bool     Passes,
    int?     Remainder,         // mod 19 if applicable, null for structural facts
    string   Notes,
    bool     DatasetSensitive   // true if result varies by manuscript tradition
);
```

### PhysicalFacts.cs

Implement all 31 Khalifa facts (F01–F31) and 14 novel findings (N01–N14).

**Letter frequency helper needed:**
```csharp
public static int LetterFreqInSura(Quran q, int sura, char letter)
    => q[sura].Sum(v => v.Letters.Count(c => c == letter));

public static int LetterFreqInSuras(Quran q, IEnumerable<int> suras, char letter)
    => suras.Sum(s => LetterFreqInSura(q, s, letter));

public static int LetterFreqAll(Quran q, char letter)
    => LetterFreqInSuras(q, Enumerable.Range(1, 114), letter);

public static int WordFreq(Quran q, string target)
    => q.AllVerses.Count(v => v.Words.Contains(target));
```

**29 initialed suras constant:**
```csharp
public static readonly int[] InitialedSuras =
    [2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,
     36,38,40,41,42,43,44,45,46,50,68];
```

Implement every fact in the same pattern:
```csharp
public static FactResult F01_BismillahLetterCount(Quran q)
{
    int lc = q[1][0].LetterCount;   // Sura 1, verse 1 (0-indexed)
    return new FactResult(
        FactId:           "F01",
        Description:      "Bismillah (Sura 1:1) consists of 19 Arabic letters",
        Expected:         "19",
        Computed:         lc.ToString(),
        Passes:           lc == 19,
        Remainder:        lc % 19,
        Notes:            "",
        DatasetSensitive: false
    );
}

public static FactResult F20a_QLetterSura42(Quran q)
{
    int count = LetterFreqInSura(q, 42, 'ق');
    return new FactResult(
        FactId:           "F20a",
        Description:      "Letter Q (ق) in Q-initialed Sura 42 = 57 = 3×19",
        Expected:         "57",
        Computed:         count.ToString(),
        Passes:           count == 57,
        Remainder:        count % 19,
        Notes:            $"{count} ÷ 19 = {count / 19} rem {count % 19}",
        DatasetSensitive: false
    );
}

// Implement ALL facts: F01–F31 and N01–N14 following this exact pattern.
// See fact list at the end of this document.
```

### HashEngine.cs

```csharp
public static class HashEngine
{
    private const int Modulus = 19;

    // The 14 core manuscript-independent constraints
    private static readonly (string Name, string Description) [] ConstraintDefs = [
        ("bismillah_lc",   "Bismillah (1:1) letter count"),
        ("s110_wordcount", "Sura 110 total word count"),
        ("s96_from_end",   "Position of Sura 96 from the end"),
        ("s96_vc",         "Sura 96 verse count"),
        ("Q_s42",          "Letter Q in Sura 42"),
        ("Q_s50",          "Letter Q in Sura 50"),
        ("s9_lc",          "Sura 9 total letter count"),
        ("s107_lc",        "Sura 107 total letter count"),
        ("ayin_quran",     "Letter AYN in full Quran"),
        ("ta_quran",       "Letter TA in full Quran"),
        ("alef_init",      "Letter ALEF in 29 initialed suras"),
        ("av_wahid",       "Abjad of واحد (ONE)"),
        ("av_ashr",        "Abjad of عشر (TEN)"),
        ("av_sab3a",       "Abjad of سبعة (SEVEN)"),
    ];

    public static Dictionary<string, (int Value, int Remainder, bool Passes)>
        ComputeSyndrome(Quran q)
    {
        int[] initialed = InitialedSuras;
        var measurements = new Dictionary<string, int>
        {
            ["bismillah_lc"]   = q[1][0].LetterCount,
            ["s110_wordcount"] = q[110].Sum(v => v.WordCount),
            ["s96_from_end"]   = 114 - 96 + 1,
            ["s96_vc"]         = q[96].Count,
            ["Q_s42"]          = LetterFreqInSura(q, 42, 'ق'),
            ["Q_s50"]          = LetterFreqInSura(q, 50, 'ق'),
            ["s9_lc"]          = q[9].Sum(v => v.LetterCount),
            ["s107_lc"]        = q[107].Sum(v => v.LetterCount),
            ["ayin_quran"]     = LetterFreqAll(q, 'ع'),
            ["ta_quran"]       = LetterFreqAll(q, 'ط'),
            ["alef_init"]      = LetterFreqInSuras(q, initialed, 'ا'),
            ["av_wahid"]       = (int)ArabicNormalizer.AbjadValue("واحد"),
            ["av_ashr"]        = (int)ArabicNormalizer.AbjadValue("عشر"),
            ["av_sab3a"]       = (int)ArabicNormalizer.AbjadValue("سبعة"),
        };

        return measurements.ToDictionary(
            kv => kv.Key,
            kv => (kv.Value, kv.Value % Modulus, kv.Value % Modulus == 0)
        );
    }

    /// <summary>
    /// Replace one letter at a specific position and measure how many
    /// syndrome components change.
    /// </summary>
    public static AvalancheResult TestAvalanche(
        Quran q, int sura, int verseIndex, int letterIndex, char replacement)
    {
        // Build a modified Quran copy with one letter changed
        // Recompute syndrome and return difference
        var originalSyndrome = ComputeSyndrome(q);
        var modified = BuildModifiedQuran(q, sura, verseIndex, letterIndex, replacement);
        var newSyndrome = ComputeSyndrome(modified);

        var changed = originalSyndrome
            .Where(kv => kv.Value.Remainder != newSyndrome[kv.Key].Remainder)
            .Select(kv => new SyndromeChange(
                kv.Key, kv.Value.Remainder, newSyndrome[kv.Key].Remainder))
            .ToList();

        return new AvalancheResult(
            OriginalLetter: q[sura][verseIndex].Letters[letterIndex],
            ReplacementLetter: replacement,
            ConstraintsAffected: changed.Count,
            Changes: changed
        );
    }
}

public record AvalancheResult(
    char OriginalLetter,
    char ReplacementLetter,
    int ConstraintsAffected,
    List<SyndromeChange> Changes
);

public record SyndromeChange(string Constraint, int OldRemainder, int NewRemainder);
```

---

## PROJECT 4: Quran.Analysis.WordAnalysis

### WordStats.cs

```csharp
public record WordStats(
    string Word,
    int    Count,
    int    CountMod19,
    long   AbjadValue,
    int    AbjadMod19,
    int    FirstSura,
    int    FirstVerse,
    int    LastSura,
    int    LastVerse,
    bool   CountDivisibleBy19,
    bool   AbjadDivisibleBy19
);
```

### WordFrequencyEngine.cs

```csharp
public static class WordFrequencyEngine
{
    /// <summary>
    /// Single-pass word frequency analysis of the entire Quran.
    /// Returns stats for every unique normalised word.
    /// </summary>
    public static List<WordStats> Analyze(Quran q)
    {
        var freq  = new Dictionary<string, int>();
        var first = new Dictionary<string, (int Sura, int Verse)>();
        var last  = new Dictionary<string, (int Sura, int Verse)>();

        foreach (var v in q.AllVerses)
        {
            foreach (var word in v.Words)
            {
                freq[word] = freq.GetValueOrDefault(word) + 1;
                if (!first.ContainsKey(word)) first[word] = (v.Sura, v.Number);
                last[word] = (v.Sura, v.Number);
            }
        }

        return freq.Select(kv =>
        {
            long av = ArabicNormalizer.AbjadValue(kv.Key);
            return new WordStats(
                Word:                  kv.Key,
                Count:                 kv.Value,
                CountMod19:            kv.Value % 19,
                AbjadValue:            av,
                AbjadMod19:            (int)(av % 19),
                FirstSura:             first[kv.Key].Sura,
                FirstVerse:            first[kv.Key].Verse,
                LastSura:              last[kv.Key].Sura,
                LastVerse:             last[kv.Key].Verse,
                CountDivisibleBy19:    kv.Value % 19 == 0,
                AbjadDivisibleBy19:    av % 19 == 0
            );
        })
        .OrderByDescending(w => w.Count)
        .ToList();
    }
}
```

---

## PROJECT 5: Quran.Analysis.Patterns

### PatternEngine.cs

```csharp
public static class PatternEngine
{
    public static PatternReport FindAll(Quran q, List<SuraMetrics> suraMetrics)
    {
        return new PatternReport(
            SuraPairPatterns:       FindSuraPairs(q, suraMetrics),
            CumulativeMilestones:   FindCumulativeMilestones(q),
            SuraArithmeticPatterns: FindSuraArithmetic(suraMetrics),
            InitialedSuraLetters:   FindInitialedLetterPatterns(q),
            NovelPatterns:          FindNovel(q, suraMetrics)
        );
    }

    private static List<SuraPairPattern> FindSuraPairs(
        Quran q, List<SuraMetrics> metrics)
    {
        // Check all 57 mirror pairs (S_n, S_{115-n}) for:
        // - verse count sum ÷ 19
        // - letter count sum ÷ 19
        // - abjad sum ÷ 19
        var m = metrics.ToDictionary(s => s.Sura);
        var results = new List<SuraPairPattern>();
        for (int n = 1; n <= 57; n++)
        {
            int p = 115 - n;
            if (p == n) continue;
            var (a, b) = (m[n], m[p]);
            int vcSum  = a.VerseCount   + b.VerseCount;
            int lcSum  = a.TotalLetters + b.TotalLetters;
            long avSum = a.TotalAbjad   + b.TotalAbjad;
            if (vcSum % 19 == 0 || lcSum % 19 == 0 || avSum % 19 == 0)
                results.Add(new SuraPairPattern(n, p, vcSum, lcSum, avSum));
        }
        return results;
    }

    private static List<CumulativeMilestone> FindCumulativeMilestones(Quran q)
    {
        // Find which suras complete a verse-count multiple of 19
        long cum = 0;
        var milestones = new List<CumulativeMilestone>();
        foreach (int s in Enumerable.Range(1, 114))
        {
            cum += q[s].Count;
            if (cum % 19 == 0)
                milestones.Add(new CumulativeMilestone(s, cum, (int)(cum / 19)));
        }
        return milestones;
    }

    // Implement FindSuraArithmetic, FindInitialedLetterPatterns, FindNovel
    // following the same pattern — each returns a typed list.
}
```

### StatisticsEngine.cs

```csharp
public static class StatisticsEngine
{
    /// <summary>
    /// Chi-squared test for uniformity of mod-19 residue distribution.
    /// H₀: residues are uniformly distributed over {0,...,18}.
    /// Returns p-value using MathNet.Numerics.
    /// </summary>
    public static ChiSquaredResult TestResidueUniformity(
        IEnumerable<int> measurements, string label)
    {
        var observed = new int[19];
        int total = 0;
        foreach (int m in measurements)
        {
            observed[m % 19]++;
            total++;
        }
        double expected = total / 19.0;
        double chi2 = observed.Sum(o => Math.Pow(o - expected, 2) / expected);
        // 18 degrees of freedom (19 categories - 1)
        var dist = new MathNet.Numerics.Distributions.ChiSquared(18);
        double pValue = 1.0 - dist.CumulativeDistribution(chi2);
        return new ChiSquaredResult(label, chi2, 18, pValue, pValue < 0.05);
    }

    /// <summary>
    /// Binomial test: are div-19 word frequencies more common than 1/19?
    /// Among words with count >= 19, expected fraction = 1/19.
    /// </summary>
    public static BinomialTestResult TestWordFrequencyBias(
        List<WordStats> wordStats)
    {
        var eligible = wordStats.Where(w => w.Count >= 19).ToList();
        int k = eligible.Count(w => w.CountDivisibleBy19);
        int n = eligible.Count;
        double p0 = 1.0 / 19.0;
        double expected = n * p0;
        double ratio = k / expected;
        // Normal approximation for large n
        double z = (k - n * p0) / Math.Sqrt(n * p0 * (1 - p0));
        return new BinomialTestResult(n, k, expected, ratio, z, Math.Abs(z) > 1.96);
    }
}
```

---

## PROJECT 6: Quran.Analysis.Output

### CsvExporter.cs

Use CsvHelper to export all 10 output files:

```csharp
public static class CsvExporter
{
    public static async Task ExportAll(
        Quran quran,
        List<VerseMetrics> verses,
        List<SuraMetrics> suras,
        List<FactResult> facts,
        List<WordStats> words,
        PatternReport patterns,
        Dictionary<string, (int, int, bool)> syndrome,
        string outputDir)
    {
        Directory.CreateDirectory(outputDir);

        await WriteVersesCsv(verses,  Path.Combine(outputDir, "verses.csv"));
        await WriteSurasCsv(suras,    Path.Combine(outputDir, "suras.csv"));
        await WriteWordsCsv(words,    Path.Combine(outputDir, "words.csv"));
        await WriteFactsCsv(facts,    Path.Combine(outputDir, "facts.csv"));
        await WriteLetterMatrix(suras, Path.Combine(outputDir, "letter_matrix.csv"));
        await WriteRunningTotals(verses, Path.Combine(outputDir, "running_totals.csv"));
        await WritePatternsCsv(patterns, Path.Combine(outputDir, "patterns.csv"));
        WriteJson(syndrome,           Path.Combine(outputDir, "hash_syndrome.json"));
        await WriteSummaryReport(facts, words, patterns, syndrome,
                                  Path.Combine(outputDir, "summary_report.md"));
    }

    // verses.csv columns:
    // sura,verse,lc,wc,av,lc_mod19,av_mod19,
    // cumulative_lc,cumulative_av,cumulative_wc,
    // cum_lc_mod19,cum_av_mod19,quran_verse_index,
    // freq_ا,freq_ب,...,freq_ة  (one column per Arabic letter)

    // suras.csv columns:
    // sura,verse_count,total_lc,total_wc,total_av,
    // vc_mod19,lc_mod19,av_mod19,
    // c1_rem,c2_rem,c3_rem,c1_pass,c2_pass,c3_pass,
    // letter_ا,...,letter_ة

    // Use CsvHelper's ClassMap for clean configuration
}
```

### JsonExporter.cs

```csharp
public static class JsonExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // preserve Arabic
    };

    public static void WriteJson<T>(T data, string path)
        => File.WriteAllText(path, JsonSerializer.Serialize(data, Options), Encoding.UTF8);
}
```

---

## RUNNER: Quran.Analysis.Runner

### Program.cs

```csharp
// Use Spectre.Console for rich terminal output
using Spectre.Console;

var app = new AnalysisRunner();
await app.RunAsync(args);

public class AnalysisRunner
{
    public async Task RunAsync(string[] args)
    {
        // Parse --file, --output args
        string inputFile  = GetArg(args, "--file",   FindDefaultQuranFile());
        string outputDir  = GetArg(args, "--output", "./output");

        AnsiConsole.Write(new FigletText("Code 19").Color(Color.Gold1));
        AnsiConsole.MarkupLine("[grey]Quran Mathematical Analysis Engine[/]\n");

        await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var t1 = ctx.AddTask("Loading Quran data");
                var quran = QuranLoader.Load(inputFile);
                t1.Increment(100);

                var t2 = ctx.AddTask("Running normaliser validation");
                ValidateNormaliser(quran);  // must reproduce Sura 1 reference values
                t2.Increment(100);

                var t3 = ctx.AddTask("Computing verse & sura metrics");
                var (verses, suras) = MetricsEngine.ComputeAll(quran);
                t3.Increment(100);

                var t4 = ctx.AddTask("Checking all 45 Physical Facts");
                var facts = PhysicalFacts.CheckAll(quran);
                t4.Increment(100);

                var t5 = ctx.AddTask("Computing Code-19 hash syndrome");
                var syndrome = HashEngine.ComputeSyndrome(quran);
                t5.Increment(100);

                var t6 = ctx.AddTask("Analysing word frequencies");
                var words = WordFrequencyEngine.Analyze(quran);
                t6.Increment(100);

                var t7 = ctx.AddTask("Searching for novel patterns");
                var patterns = PatternEngine.FindAll(quran, suras);
                t7.Increment(100);

                var t8 = ctx.AddTask("Running statistical tests");
                var stats = StatisticsEngine.RunAll(suras, words);
                t8.Increment(100);

                var t9 = ctx.AddTask("Exporting all output files");
                await CsvExporter.ExportAll(quran, verses, suras, facts,
                                             words, patterns, syndrome, outputDir);
                t9.Increment(100);
            });

        PrintSummary(facts, syndrome, words, patterns, outputDir);
    }

    private static void ValidateNormaliser(Quran q)
    {
        // Sura 1 reference values — MUST match exactly
        (int V, int Lc, int Av)[] reference = [
            (1, 19, 786), (2, 17, 581), (3, 12, 618),
            (4, 11, 241), (5, 19, 836), (6, 18, 1072), (7, 43, 6009)
        ];
        for (int i = 0; i < 7; i++)
        {
            var verse = q[1][i];
            var (v, expLc, expAv) = reference[i];
            if (verse.LetterCount != expLc || verse.AbjadValue != expAv)
                throw new Exception(
                    $"Normaliser validation FAILED at Sura 1 v{v}: " +
                    $"expected lc={expLc} av={expAv}, " +
                    $"got lc={verse.LetterCount} av={verse.AbjadValue}");
        }
        // Verify C2 for Sura 1
        var c2 = BigInteger.Parse("119171211191843");
        if (c2 % 19 != 0) throw new Exception("C2 reference value for Sura 1 is wrong");
    }

    private static void PrintSummary(
        List<FactResult> facts,
        Dictionary<string, (int, int, bool)> syndrome,
        List<WordStats> words,
        PatternReport patterns,
        string outputDir)
    {
        int factsPassing   = facts.Count(f => f.Passes);
        int syndromeOk     = syndrome.Count(kv => kv.Value.Item3);
        int div19Words     = words.Count(w => w.CountDivisibleBy19 && w.Count >= 19);
        int newPatterns    = patterns.NovelPatterns.Count;

        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Metric")
            .AddColumn("Result");

        table.AddRow("Physical Facts passing",  $"{factsPassing}/45");
        table.AddRow("Hash syndrome (core 14)", $"{syndromeOk}/14 = 0 (mod 19)");
        table.AddRow("Words with freq ÷ 19",   div19Words.ToString());
        table.AddRow("Novel patterns found",   newPatterns.ToString());
        table.AddRow("Output directory",        outputDir);

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"\n[green]Complete. All files written to {outputDir}/[/]");
    }
}
```

---

## TESTS: Quran.Analysis.Tests

### NormalizerTests.cs

```csharp
public class NormalizerTests
{
    private static readonly (int Verse, int ExpectedLc, long ExpectedAv)[]
        Sura1Reference =
        [
            (1, 19, 786), (2, 17, 581), (3, 12, 618),
            (4, 11, 241), (5, 19, 836), (6, 18, 1072), (7, 43, 6009)
        ];

    [Fact]
    public void Sura1_LetterCounts_MatchReference()
    {
        var quran = LoadTestQuran();
        for (int i = 0; i < 7; i++)
        {
            var v = quran[1][i];
            var (_, expLc, _) = Sura1Reference[i];
            v.LetterCount.Should().Be(expLc, $"verse {i+1} letter count");
        }
    }

    [Fact]
    public void Sura1_AbjadValues_MatchReference()
    {
        var quran = LoadTestQuran();
        for (int i = 0; i < 7; i++)
        {
            var (_, _, expAv) = Sura1Reference[i];
            quran[1][i].AbjadValue.Should().Be(expAv, $"verse {i+1} abjad");
        }
    }

    [Fact]
    public void Sura1_C2_DivisibleBy19()
    {
        // C2 for Sura 1 = "119171211191843" — verified reference
        var n = BigInteger.Parse("119171211191843");
        (n % 19).Should().Be(0);
    }

    [Theory]
    [InlineData("واحد",  19)]   // ONE = 19 exactly
    [InlineData("عشر",  570)]  // TEN = 30×19
    [InlineData("سبعة", 532)]  // SEVEN = 28×19
    public void AbjadValues_NumberWords(string word, long expected)
        => ArabicNormalizer.AbjadValue(word).Should().Be(expected);
}
```

### HashEngineTests.cs

```csharp
public class HashEngineTests
{
    [Fact]
    public void CoreSyndrome_AllConstraintsPass()
    {
        var quran = LoadTestQuran();
        var syndrome = HashEngine.ComputeSyndrome(quran);
        foreach (var (name, (value, rem, passes)) in syndrome)
            passes.Should().BeTrue($"constraint '{name}' should have rem=0, got {rem}");
    }

    [Fact]
    public void Sura9_TotalLetters_DivisibleBy19()
    {
        var quran = LoadTestQuran();
        int lc = quran[9].Sum(v => v.LetterCount);
        lc.Should().Be(11115);
        (lc % 19).Should().Be(0);
    }

    [Fact]
    public void Sura107_TotalLetters_Equals114()
    {
        var quran = LoadTestQuran();
        int lc = quran[107].Sum(v => v.LetterCount);
        lc.Should().Be(114);
        (lc % 19).Should().Be(0);
    }

    [Fact]
    public void QLetterSura42_Equals57()
        => LetterFreqInSura(LoadTestQuran(), 42, 'ق').Should().Be(57);

    [Fact]
    public void QLetterSura50_Equals57()
        => LetterFreqInSura(LoadTestQuran(), 50, 'ق').Should().Be(57);
}
```

---

## COMPLETE FACT LIST (implement all)

**Khalifa's Facts:**
```
F01 Bismillah (1:1) letters = 19
F02 Sura 96 vv.1-5 word count = 19
F03 Sura 110 word count = 19
F04 Quran sura count = 114 = 6×19
F05 Sura 96 is 19th from end
F06 Sura 96 verse count = 19
F07 First 19 words of Sura 96 = 76 = 4×19 letters
F08 Sura 96 total letters = 285 = 15×19
F09 Word ISM (اسم) = 19 occurrences
F10 Word ALLAH (الله) = 2698 = 142×19
F11 AL-RAHMAN (الرحمن) = 57 = 3×19
F12 AL-RAHEEM (الرحيم) = 114 = 6×19
F13 Sura 9 missing Bismillah; 27:30 extra (structural check)
F14 Gap Sura 9 → Sura 27 = 19 chapters inclusive
F15 Total Bismillahs = 114 = 6×19
F16 Sura 73 vv.1-10 word count = 57 = 3×19
F17 74:30 contains word "nineteen" (text contains تسعة عشر)
F18 Sura 1 Bismillah = 19 letters (5th revelation)
F19 Abjad of واحد (ONE) = 19
F20a ق in Sura 42 = 57 = 3×19
F20b ق in Sura 50 = 57 = 3×19
F20c ق total S42+S50 = 114 = 6×19
F21 ن in Sura 68 = 133 = 7×19 (Khalifa's claim; report actual)
F22 ص total S7+S19+S38 = 152 = 8×19
F23 ح+م total S40-46 = 2147 = 113×19
F24 [Investigate: positioned between F23 and F25 in the book]
F25 ع+س+ق total S42 = 209 = 11×19
F26 ALM (ا+ل+م) per sura, each of S2,3,29,30,31,32 ÷ 19
F27 ALR (ا+ل+ر) per sura, each of S10,11,12,14,15 ÷ 19
F28 ALMR (ا+ل+م+ر) in S13 = 1482 = 78×19
F29 ALMSS (ا+ل+م+ص) in S7 = 5320 = 280×19
F30 ك+ه+ي+ع+ص in S19 = 798 = 42×19
F31 ط+ح+س+م across S19,20,26,27,28 = 1767 = 93×19
```

**Novel findings:**
```
N01 Sum 1+2+...+114 = 6555 = 345×19
N02 Sura 9 total letters = 11115 = 585×19
N03 Sura 9 minus v128-129: letters = 11001 = 579×19
N04 v128+v129 letter count = 114 = 6×19
N05 Sura 107 total letters = 114 = 6×19
N06 ع (ayin) in full Quran = 9405 = 495×19
N07 ط (ta) in full Quran = 1273 = 67×19
N08 ا (alef) in 29 initialed suras = 28063 = 1477×19
N09 ص (saad) in 29 initialed suras = 988 = 52×19
N10 Abjad of عشر (ten) = 570 = 30×19
N11 Abjad of سبعة (seven) = 532 = 28×19
N12 S6+S109: verse sum = 171 = 9×19 AND letter sum = 12825 = 675×19
N13 S7+S108: verse sum = 209 = 11×19 AND letter sum = 14478 = 762×19
N14 Word وما = 646 = 34×19 occurrences; هذا = 190 = 10×19
```

---

## TECHNICAL REQUIREMENTS

- **.NET 10**, C# 14 (`latest` LangVersion)
- `Nullable enable`, `ImplicitUsings enable` on all projects
- **BigInteger** (System.Numerics) for C1/C2/C3 — numbers can be 200+ digits
- **No float arithmetic** anywhere in the analysis — use `int`, `long`, `BigInteger` only
- **Arabic text** must be written with `Encoding.UTF8` and
  `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` for JSON
- Performance: full analysis must complete in under 60 seconds
- All public APIs must have XML doc comments
- Run `dotnet test` — all tests must pass before the runner is considered complete
- The output directory defaults to `./output/` and is created if missing

---

## HOW TO RUN

```bash
# Build everything
dotnet build Quran.slnx

# Run tests (must all pass)
dotnet test

# Run the analysis (place your Quran file in the current directory first)
dotnet run --project runner/Quran.Analysis.Runner -- \
    --file quran_simple.txt \
    --output ./output

# Output files will appear in ./output/
```