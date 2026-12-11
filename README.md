# The Quran - Analytics

Standalone analysis code for the text of the Quran: Code 19 (GF(19)) checks, sura and verse metrics,
pattern searches, golden-ratio analysis, word frequencies, and Word verdict reports.

This repository holds only the analysis discipline. It is exploratory research code and is not part of
any application. The app, API, data layer, Aspire orchestration, store deployment, and the book live in
sibling repositories:

- `The Quran` — the app and API
- `The Quran - Only the Book` — the book

## Solution

- Solution file: `The Quran - Analytics.slnx`
- SDK: `global.json` pins .NET SDK `11.0.100` (`rollForward: disable`, prereleases allowed)
- Target framework: `net11.0` for every project
- Shared MSBuild settings: `Directory.Build.props`; package versions: `Directory.Packages.props` (Central Package Management)

## Projects

| Project | Purpose |
|---|---|
| `TheQuran.Analysis.Core` | `QuranLoader` (reads the pipe-separated `.txt` or JSON editions), `ArabicNormalizer` (diacritic and alef normalisation, letter/word/abjad counts), and shared models (`QuranText`, verses) |
| `TheQuran.Analysis.Code19` | Code 19 checks: `CountingRules`, `PhysicalFacts`, `TextVersions` and `TextVersionFactory` (the four text versions), `ClaimVerdictMatrix` and `AlternativeReadings` (verdicts per version and alternative counting rules), `HashEngine` (14-constraint syndrome and avalanche analysis), `GF19LinearCode`, `PermutationTest`, `PreRegistration`, and evidence classification |
| `TheQuran.Analysis.Metrics` | `MetricsEngine`: per-verse and per-sura metrics in one pass (`VerseMetrics`, `SuraMetrics`) |
| `TheQuran.Analysis.Patterns` | Pattern searches: `CompositeLetterEngine`, `LetterDiscoveryEngine`, `LetterStatsEngine`, `SuraDiscoveryEngine`, `VerseDiscoveryEngine`, `NullModelEngine`, `StatisticsEngine` |
| `TheQuran.Analysis.GoldenRatio` | `GoldenRatioEngine`: golden ratio (φ) and Fibonacci checks on sura structure |
| `TheQuran.Analysis.WordAnalysis` | `WordFrequencyEngine`: single-pass word frequencies over the whole text (`WordStats`) |
| `TheQuran.Analysis.Output` | `CsvExporter` and `JsonExporter`: writes CSV, JSON, and Markdown result files |
| `TheQuran.Analysis.Runner` | Console entry point: runs all engines and writes the result files |
| `TheQuran.Analysis.Diagnostics` | Console tool: dumps every intermediate value behind the Code 19 claims as a Markdown trace |
| `TheQuran.Analysis.Report` | Console tool: writes the four-version verdict Markdown and the verdict Word documents (`.docx`) for the two claim editions (Khalifa claims and project findings) |
| `TheQuran.Analysis.Tests` | Exploratory MSTest tests for the engines (opt-in, see below) |

## Build

PowerShell:

```powershell
$env:MSBUILDDISABLENODEREUSE = "1"
dotnet build "The Quran - Analytics.slnx" -nodeReuse:false
```

Bash:

```bash
MSBUILDDISABLENODEREUSE=1 dotnet build "The Quran - Analytics.slnx" -nodeReuse:false
```

Node reuse is disabled on purpose: on the development machine, leaving MSBuild node reuse on exhausts
memory. See `AGENTS.md` → Environment.

## Run

All tools find the repository root by walking up from their own binary directory, so they can be run
from any working directory.

### Runner

```powershell
dotnet run --project src/TheQuran.Analysis.Runner -- [--resources <dir>] [--output <dir>] [--file <path>]
```

- `--resources`: the folder holding the Quran data. Defaults to the app repository's `resources/Quran`
  (`QuranSource.Folder()`; see Data below).
- `--file`: a specific edition file. Without it, the Runner prefers `quran_simple_bismillah.txt`, then
  `quran_simple.txt`, then `quran.json`, in that folder.
- `--output`: base folder. Results go to `<base>/output/`. The base defaults to `output` next to the
  binary, so the default is `bin/<configuration>/net11.0/output/output/`.

Results are written as CSV and JSON (for example `verses.csv`, `suras.csv`, `words.csv`, `facts.csv`,
`hash_syndrome.json`, `gf19_code.json`, `golden_ratio.json`). `CsvExporter.cs` lists the full set.
Failures are printed as `FAILED: ...` and the process still exits with code 0.

### Diagnostics

```powershell
dotnet run --project src/TheQuran.Analysis.Diagnostics -- [<output-file>]
```

Reads `quran_simple.txt` from the app repository (see Data below) and writes a Markdown counting trace. The default output is
`.ai/tmp/counting-trace.md`, which is git-ignored.

### Report

```powershell
dotnet run --project src/TheQuran.Analysis.Report
```

The Report writes three files into `documents/analysis/`. No licence is needed for any of them:

- `claim-verdicts.md`: every claim with its book verdict first (version B, under the method of the book), then
  versions A, C and D as sensitivity columns, the verse counts, the summary per version (hold, fail, not
  applicable, probe), and the alternative readings. Figures are computed, not typed in.
- `Code19-Khalifa-Claims.docx` and `Code19-Project-Findings.docx`: the verdict reports for the two claim editions,
  as Word documents (Open XML SDK). They report the book verdict (version B); versions A, C and D and the
  alternative readings appear as comparison. The Khalifa report also carries the random-text test.

The random-text test runs four times (10,000 runs each, about 11 minutes by default). `--runs N` sets the number of
runs for all four; the report says so when N is not 10,000.

### Text versions and alternative readings

- `TextVersions` (A, B, C, D): A is the loaded text; B removes the verse-0 Bismillahs; C removes 9:128–129;
  D removes both. `TextVersionFactory.Derive` builds each one through `QuranText.Without`.
- `PhysicalFacts.CheckAll` applies the book method (`BookRules`, `documents/analysis/method-for-chapter.md`):
  numbered text, 9:128–129 kept, words identified as written, one word rule. ى is yā' (10) and ة is 400.
  The hamza carrier rule (`.ai/plans/hamza-carrier-rule.md`) applies to every letter total, count and value:
  the hamza is a sound mark, so ؤ counts as و (6), ئ as ي (10, counted with ي and ى), and ء is not a letter (0).
  `ClaimVerdictMatrix.Evaluate` runs `CheckAll` on each version. A claim whose subject is absent from a version is
  `VerdictStatus.NotApplicable`, not a failure: N04 and A1 on versions C and D.
- `AlternativeReadings` measures the disputed claims under alternative rules, beside the book verdict, and the
  previous primary rule of every claim whose book verdict changed, and the rule before the hamza carrier rule (ء counted
  as a letter) for every claim whose value or verdict changed under it. The choice between rules has not been made:
  - F11: all forms plus تالله, وتالله, ابالله (D = 2698, B = 2699)
  - F21: F10, the F11 alternative, الرحمن and رحيم together (holds in D only)
  - N20: the F11 alternative over 1:1 to 9:127 (1273 in B and D)
  - P02: whole tokens only, a list selected with the target (365 in all four)
  - P05: قل with prefixes, and every قالوا form (332/332 in C and D; 333/332 in A and B)
  - P09: صلاة with ة kept distinct from ت, read from the verse text (67 in all four)
- N03 selects 9:128–129 by verse number, so it holds on all four versions. N08 holds only at the published
  28063; divisibility by 19 is recorded in its notes. F20 is not asserted, because its definition is defective.

### Tests

The test project is excluded from solution-wide `dotnet test` runs (`IsTestProject=false`) because it is
exploratory research and some tests may legitimately fail. It still builds with the solution. To run it
on purpose:

```powershell
dotnet test tests/TheQuran.Analysis.Tests/TheQuran.Analysis.Tests.csproj -p:IsTestProject=true
```

## Data

The Quran text is not kept in this repository. It is read from the app repository, `The Quran/resources/Quran/`,
next to this one: the same files the website and the apps read, so the latest version is always used. Set the
environment variable `QURAN_SOURCE` to that folder when the app repository is somewhere else. A missing file stops
the tools with a message naming the path; there is no local copy to fall back on. The folder holds:

- `quran.txt`, `quran_simple.txt`: Arabic editions (`quran_simple.txt` is the one the tools read)
- `quran_en.txt`, `quran_nl.txt`, `quran_de.txt`, `quran_fr.txt`, `quran_es.txt`: translations
- `quran_transliteration.txt`, `quran_structure.json`: transliteration and structure data
- `quran-ummi-wijzigingen-2026-10-14.csv`, `.md`: a dated change file

`documents/analysis/` holds the verdict Word documents (`Code19-Khalifa-Claims.docx`, `Code19-Project-Findings.docx`)
written by the Report tool, and `claim-verdicts.md`, the four-version matrix.

`quran.txt` is the Uthmanic rasm with diacritics. Its شيء is written شَىءٍ (alef maksura and hamza), and
`ArabicNormalizer` folds alef maksura only where no hamza follows, so the word counts as 190, as in
`quran_simple.txt`. `quran_simple.txt` has no alef maksura before a hamza, so its counts are unaffected.

## Related repositories

- `The Quran` — app, API, data, Aspire, store deployment
- `The Quran - Only the Book` — book manuscript and research

## AI workspace

Development agent context lives in `.ai/` (plans, progress, patterns, and reference). See `AGENTS.md`.
