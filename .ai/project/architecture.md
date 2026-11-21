# Project Architecture — The Quran Analytics

## Scope

This solution holds only the analysis discipline of the former monorepo. It is a set of .NET class
libraries (the analysis engines), three console entry points, an exploratory MSTest project, and the
committed inputs and outputs (`resources/Quran/`, `documents/analysis/`, `assets/fonts/ttf/`).

It has no database, no HTTP API, no authentication, and no UI. The app, API, data layer, Aspire
orchestration, store deployment, and book live in the sibling repositories `The Quran` and
`The Quran - Only the Book`.

## Architecture Style

**Pipeline of pure-ish engines.** Each engine takes the loaded `QuranText` (and, where needed, results
from other engines) and returns result records. Console runners compose the engines and hand the results
to exporters or the PDF report. No engine reads files or writes output itself; file access lives in
`QuranLoader` (input) and in `Output` / `Report` (output).

**Why:** the claims are research claims. Every number must be traceable from the raw text through the
engine that computed it, so each step stays small, deterministic, and re-runnable.

## Pattern Applicability

| Pattern | Used? | Notes |
|---------|-------|-------|
| Clean Architecture / layered API | No | No API, no persistence layer |
| CQRS (I-Synergy.Framework.CQRS) | No | No commands or queries; the template's CQRS rules do not apply here |
| DDD bounded contexts | No | One domain (Quran text analysis), split into engine projects by analysis type |
| Vertical slices | No | Split by analysis kind, not by feature slice |
| Repository / EF Core | No | Inputs are text files; outputs are CSV, JSON, Markdown, and PDF |
| Dependency injection | No | Engines are instantiated directly by the entry points |

The template rules for CQRS handlers, EF Core `DataContext`, Minimal API endpoints, Kiota clients, and
the `The Quran.Common` project do not apply to this solution. `AGENTS.md` rule 9 is worded to apply only
where a `Common` project exists.

## Project Dependencies

Derived from the `.csproj` project references:

```mermaid
graph TD
    Core[TheQuran.Analysis.Core]
    Metrics[TheQuran.Analysis.Metrics]
    WordAnalysis[TheQuran.Analysis.WordAnalysis]
    Code19[TheQuran.Analysis.Code19]
    GoldenRatio[TheQuran.Analysis.GoldenRatio]
    Patterns[TheQuran.Analysis.Patterns]
    Output[TheQuran.Analysis.Output]
    Runner[TheQuran.Analysis.Runner]
    Diagnostics[TheQuran.Analysis.Diagnostics]
    Report[TheQuran.Analysis.Report]
    Tests[TheQuran.Analysis.Tests]

    Metrics --> Core
    WordAnalysis --> Core
    Code19 --> Core
    Code19 --> Metrics
    GoldenRatio --> Core
    GoldenRatio --> Metrics
    Patterns --> Core
    Patterns --> Metrics
    Patterns --> WordAnalysis
    Output --> Core
    Output --> Metrics
    Output --> Code19
    Output --> GoldenRatio
    Output --> WordAnalysis
    Output --> Patterns
    Runner --> Core
    Runner --> Metrics
    Runner --> Code19
    Runner --> GoldenRatio
    Runner --> WordAnalysis
    Runner --> Patterns
    Runner --> Output
    Diagnostics --> Core
    Diagnostics --> Code19
    Report --> Core
    Report --> Code19
    Tests --> Core
    Tests --> Metrics
    Tests --> Code19
    Tests --> GoldenRatio
    Tests --> WordAnalysis
    Tests --> Patterns
    Tests --> Output
```

## Project Structure

```
src/
├── TheQuran.Analysis.Core/            ← QuranLoader, ArabicNormalizer, QuranText/verse models (no project refs)
├── TheQuran.Analysis.Metrics/         ← MetricsEngine, VerseMetrics, SuraMetrics
├── TheQuran.Analysis.WordAnalysis/    ← WordFrequencyEngine, WordStats
├── TheQuran.Analysis.Code19/          ← CountingRules, PhysicalFacts, HashEngine, GF19LinearCode,
│                                        PermutationTest, PreRegistration, EvidenceClassifier, FactResult
├── TheQuran.Analysis.GoldenRatio/     ← GoldenRatioEngine, GoldenRatioModels
├── TheQuran.Analysis.Patterns/        ← Composite letter, letter/sura/verse discovery, statistics, null model
├── TheQuran.Analysis.Output/          ← CsvExporter, JsonExporter (CSV, JSON, Markdown files)
├── TheQuran.Analysis.Runner/          ← Console entry point: runs all engines, writes Output files
├── TheQuran.Analysis.Diagnostics/     ← Console entry point: Markdown trace of Code 19 intermediate values
└── TheQuran.Analysis.Report/          ← Console entry point: verdict PDFs (ClaimSets, ClaimReferences, VerdictReport)

tests/
└── TheQuran.Analysis.Tests/           ← Exploratory MSTest tests (opt-in; IsTestProject=false by default)

resources/Quran/                       ← Quran editions, translations, structure data (inputs)
assets/fonts/ttf/                      ← Fonts for the Report PDFs
documents/analysis/                    ← Generated verdict PDFs (outputs)
```

## Data Flow

```
resources/Quran/quran_simple.txt (or another edition, via --file)
  → QuranLoader.Load            (Core: parses pipe-separated .txt or JSON into QuranText)
  → ArabicNormalizer            (Core: diacritic/alef normalisation, letter/word/abjad counts)
  → Engines                     (Metrics, Code19, GoldenRatio, Patterns, WordAnalysis)
  → Result records              (per verse, sura, fact, pattern, word)
  → CsvExporter / JsonExporter  (Runner → <output>/output/*.csv, *.json)
  → VerdictReport               (Report: PermutationTest + PhysicalFacts → documents/analysis/*.pdf)
  → Diagnostics trace           (Diagnostics → .ai/tmp/counting-trace.md)
```

## Entry Points

| Entry point | Reads | Writes |
|---|---|---|
| `Runner` | Edition file (`--file`, or resolved from `--resources`) | `<output>/output/` CSV and JSON |
| `Diagnostics` | `resources/Quran/quran_simple.txt` | `.ai/tmp/counting-trace.md` (default) |
| `Report` | `resources/Quran/quran_simple.txt`, `assets/fonts/ttf` | `documents/analysis/*.pdf` (default); needs `SYNCFUSION_LICENSE_KEY` |
| Tests | `resources/Quran/quran_simple.txt` (located by walking up from the binary) | Test results only |

All entry points locate the repository root by walking up from `AppContext.BaseDirectory`, so they do not
depend on the working directory.

## Verification

- **Compile-time:** every project builds as part of `The Quran - Analytics.slnx`, so API drift between
  engines and their consumers is caught by the compiler.
- **Tests:** `TheQuran.Analysis.Tests` is exploratory research. It is excluded from solution-wide
  `dotnet test` by `IsTestProject=false` and runs only with `-p:IsTestProject=true`. Some tests may
  legitimately fail; they are not a release gate.

## Known Limitations

1. Exploratory code: engine outputs are research results, not verified facts in their own right.
2. `Runner` catches exceptions, prints `FAILED: ...`, and still exits with code 0.
3. The Report needs a Syncfusion license key in the environment; it is not stored in the repository.
4. The `src/*/readme.md` files are placeholders and are not project documentation.
