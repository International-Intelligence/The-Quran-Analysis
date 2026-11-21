# Plan: Quran Code-19 Analysis Engine

## Context
Build a standalone mathematical analysis engine (Code-19 patterns) as a new set of projects
added to the existing `Quran.slnx` solution. All projects go under `src/`, `runner/`, and
`tests/` using the existing Central Package Management (`Directory.Packages.props`) and
`Directory.Build.props` conventions.

---

## Solution Layout (additions only)

```
src/
  Quran.Analysis.Core/          classlib — data models, normalizer, loader
  Quran.Analysis.Metrics/       classlib — per-verse and per-sura metrics
  Quran.Analysis.Code19/        classlib — 45 facts + hash engine
  Quran.Analysis.WordAnalysis/  classlib — word frequency and abjad
  Quran.Analysis.Patterns/      classlib — pattern search and statistics
  Quran.Analysis.Output/        classlib — CSV/JSON export
runner/
  Quran.Analysis.Runner/        console  — Spectre.Console entry point
tests/
  Quran.Analysis.Tests/         xunit    — validation tests
```

`Quran.slnx` — add `/Analysis/` solution folder containing all 8 projects.

---

## Step-by-step

### 1. Update `Directory.Packages.props`
Add new package versions (Central Package Management):
- `CsvHelper` Version="33.0.1"
- `Spectre.Console` Version="0.49.1"
- `MathNet.Numerics` Version="5.0.0"
- `xunit` Version="2.9.3"
- `xunit.runner.visualstudio` Version="2.8.2"
- `FluentAssertions` Version="6.12.2"
- `Microsoft.NET.Test.Sdk` already present ✓

### 2. Create 8 project .csproj files
Use `dotnet new` via Bash for correct scaffold, then adjust TargetFramework.
All projects: `<TargetFramework>net11.0</TargetFramework>` (inherited LangVersion, Nullable,
ImplicitUsings from Directory.Build.props).

Project reference graph:
- **Core** — no deps
- **Metrics** → Core
- **Code19** → Core, Metrics
- **WordAnalysis** → Core
- **Patterns** → Core, Metrics, WordAnalysis + `MathNet.Numerics`
- **Output** → Core, Metrics, Code19, WordAnalysis, Patterns + `CsvHelper`
- **Runner** → Core, Metrics, Code19, WordAnalysis, Patterns, Output + `Spectre.Console`
- **Tests** → Core, Metrics, Code19, WordAnalysis, Patterns, Output + `xunit`, `FluentAssertions`

### 3. Add projects to `Quran.slnx`
Insert an `/Analysis/` folder with 8 `<Project>` entries.

### 4. Implement `Quran.Analysis.Core`
Files:
- `ArabicNormalizer.cs` — strip diacritics, alef normalisation, abjad table, letter list, word tokens
- `Models.cs` — `Verse` record (lazy LC/AV/Letters/Words), `Quran` class
- `QuranLoader.cs` — auto-detect .txt/.json, LoadSimpleClean (primary), LoadHafsJson, LoadNoTashkeelJson, Validate

Default resource path: `resources/quran_simple.txt` relative to working directory.

### 5. Implement `Quran.Analysis.Metrics`
Files:
- `VerseMetrics.cs` — record with all per-verse fields
- `SuraMetrics.cs` — record with all per-sura fields + C1/C2/C3 BigInteger claims
- `MetricsEngine.cs` — single O(N) pass; `ComputeClaims` for C1/C2/C3

### 6. Implement `Quran.Analysis.Code19`
Files:
- `FactResult.cs` — record
- `PhysicalFacts.cs` — letter freq helpers, `InitialedSuras` constant, all F01-F31 + N01-N14
  - F24 implemented as investigative placeholder (reports actual computed value, no expected)
- `HashEngine.cs` — 14-constraint syndrome, `ComputeSyndrome`, `TestAvalanche`

### 7. Implement `Quran.Analysis.WordAnalysis`
Files:
- `WordStats.cs` — record
- `WordFrequencyEngine.cs` — single-pass word frequency analysis

### 8. Implement `Quran.Analysis.Patterns`
Files:
- `PatternEngine.cs` — `FindSuraPairs` (57 mirror pairs), `FindCumulativeMilestones`,
  `FindSuraArithmetic`, `FindInitialedLetterPatterns`, `FindNovel`
- `StatisticsEngine.cs` — chi-squared uniformity test, binomial word-frequency test
- Support records: `SuraPairPattern`, `CumulativeMilestone`, `PatternReport`, `ChiSquaredResult`, `BinomialTestResult`

### 9. Implement `Quran.Analysis.Output`
Files:
- `CsvExporter.cs` — 10 output files: verses.csv, suras.csv, words.csv, facts.csv,
  letter_matrix.csv, running_totals.csv, patterns.csv, hash_syndrome.json, summary_report.md
- `JsonExporter.cs` — `WriteJson<T>` with UnsafeRelaxedJsonEscaping

### 10. Implement `Quran.Analysis.Runner`
Files:
- `Program.cs` — Spectre.Console with FigletText, Progress bar (9 tasks),
  `ValidateNormaliser` (Sura 1 reference values), `PrintSummary` table

Default file search: `resources/quran_simple.txt` → `resources/quran.json` → fail with message.

### 11. Implement `Quran.Analysis.Tests`
Files:
- `NormalizerTests.cs` — Sura 1 letter counts, abjad values, C2 divisibility, abjad of number words
- `HashEngineTests.cs` — core syndrome all-pass, Sura 9 letters=11115, Sura 107 letters=114, Q letter counts

### 12. Build & test
```
dotnet build Quran.slnx
dotnet test tests/IQuran.Analysis.Tests/IQuran.Analysis.Tests.csproj
```

---

## Key constraints / notes
- Central Package Management: versions go in `Directory.Packages.props` only; project files use `<PackageReference>` with no `Version` attribute
- `AssemblyOriginatorKeyFile` path `..\..\Quran.snk` works for all project depths (all are 2 levels from root)
- `BigInteger` (System.Numerics) for C1/C2/C3 — no float arithmetic anywhere
- Arabic text: all file writes use `Encoding.UTF8`; JSON uses `UnsafeRelaxedJsonEscaping`
- Quran data lives at `resources/quran_simple.txt` (pipe-separated format is the primary target)
- F24 is documented as "investigate" in the source — implement as placeholder returning actual counts with no pass/fail assertion
