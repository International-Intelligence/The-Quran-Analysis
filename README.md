# The Quran - Analytics

Standalone analysis code for the text of the Quran: Code 19 (GF(19)) checks, sura and verse metrics,
pattern searches, golden-ratio analysis, word frequencies, and PDF verdict reports.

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
| `TheQuran.Analysis.Code19` | Code 19 checks: `CountingRules`, `PhysicalFacts`, `HashEngine` (14-constraint syndrome and avalanche analysis), `GF19LinearCode`, `PermutationTest`, `PreRegistration`, and evidence classification |
| `TheQuran.Analysis.Metrics` | `MetricsEngine`: per-verse and per-sura metrics in one pass (`VerseMetrics`, `SuraMetrics`) |
| `TheQuran.Analysis.Patterns` | Pattern searches: `CompositeLetterEngine`, `LetterDiscoveryEngine`, `LetterStatsEngine`, `SuraDiscoveryEngine`, `VerseDiscoveryEngine`, `NullModelEngine`, `StatisticsEngine` |
| `TheQuran.Analysis.GoldenRatio` | `GoldenRatioEngine`: golden ratio (φ) and Fibonacci checks on sura structure |
| `TheQuran.Analysis.WordAnalysis` | `WordFrequencyEngine`: single-pass word frequencies over the whole text (`WordStats`) |
| `TheQuran.Analysis.Output` | `CsvExporter` and `JsonExporter`: writes CSV, JSON, and Markdown result files |
| `TheQuran.Analysis.Runner` | Console entry point: runs all engines and writes the result files |
| `TheQuran.Analysis.Diagnostics` | Console tool: dumps every intermediate value behind the Code 19 claims as a Markdown trace |
| `TheQuran.Analysis.Report` | Console tool: renders the verdict PDFs for the two claim editions (Khalifa claims and project findings) |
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

- `--resources`: folder containing the Quran data. Defaults to the first `resources` folder found by
  walking up from the binary, containing `Quran/quran_simple.txt`, `quran_simple.txt`, or `quran.json`.
- `--file`: a specific edition file. Without it, the Runner prefers `quran_simple_bismillah.txt`, then
  `quran_simple.txt`, then `quran.json`, in `Quran/` and then in `resources/`. In this checkout only
  `resources/Quran/quran_simple.txt` exists, so that file is used.
- `--output`: base folder. Results go to `<base>/output/`. The base defaults to `output` next to the
  binary, so the default is `bin/<configuration>/net11.0/output/output/`.

Results are written as CSV and JSON (for example `verses.csv`, `suras.csv`, `words.csv`, `facts.csv`,
`hash_syndrome.json`, `gf19_code.json`, `golden_ratio.json`). `CsvExporter.cs` lists the full set.
Failures are printed as `FAILED: ...` and the process still exits with code 0.

### Diagnostics

```powershell
dotnet run --project src/TheQuran.Analysis.Diagnostics -- [<output-file>]
```

Reads `resources/Quran/quran_simple.txt` and writes a Markdown counting trace. The default output is
`.ai/tmp/counting-trace.md`, which is git-ignored.

### Report

```powershell
$env:SYNCFUSION_LICENSE_KEY = "<your Syncfusion license key>"
dotnet run --project src/TheQuran.Analysis.Report -- [<output-folder>]
```

- Requires the `SYNCFUSION_LICENSE_KEY` environment variable. The tool throws if it is not set.
- Runs the null-model permutation test (10,000 runs) and renders two PDFs into the output folder.
  The default folder is `documents/analysis/`:
  - `Code19-Khalifa-Claims.pdf`
  - `Code19-Project-Findings.pdf`
- Uses the fonts in `assets/fonts/ttf`.

### Tests

The test project is excluded from solution-wide `dotnet test` runs (`IsTestProject=false`) because it is
exploratory research and some tests may legitimately fail. It still builds with the solution. To run it
on purpose:

```powershell
dotnet test tests/TheQuran.Analysis.Tests/TheQuran.Analysis.Tests.csproj -p:IsTestProject=true
```

## Data

`resources/Quran/` holds the source texts:

- `quran.txt`, `quran_simple.txt`: Arabic editions (`quran_simple.txt` is the one the tools read)
- `quran_en.txt`, `quran_nl.txt`, `quran_de.txt`, `quran_fr.txt`, `quran_es.txt`: translations
- `quran_transliteration.txt`, `quran_structure.json`: transliteration and structure data
- `quran-ummi-wijzigingen-2026-10-14.csv`, `.md`: a dated change file

`assets/fonts/ttf/` holds the fonts used by the Report PDFs.

`documents/analysis/` holds the generated verdict PDFs.

## Related repositories

- `The Quran` — app, API, data, Aspire, store deployment
- `The Quran - Only the Book` — book manuscript and research

## AI workspace

Development agent context lives in `.ai/` (plans, progress, patterns, and reference). See `AGENTS.md`.
