# Technology Stack — The Quran Analytics

## Runtime & Language

- **.NET SDK:** 11.0.100 (`global.json`: `rollForward: disable`, `allowPrerelease: true`)
- **Target framework:** `net11.0` for every project
- **Language:** C# 14.0 (`LangVersion` in `Directory.Build.props`)
- **Nullable Reference Types:** Enabled
- **Implicit Usings:** Enabled
- **Treat Warnings as Errors:** Not set. `Directory.Build.props` sets a `NoWarn` list instead.
- **Test runner:** Microsoft Testing Platform (`global.json` → `test.runner`)

## Projects and Output Types

| Kind | Projects |
|---|---|
| Class libraries | `TheQuran.Analysis.Core`, `.Metrics`, `.WordAnalysis`, `.Code19`, `.GoldenRatio`, `.Patterns`, `.Output` |
| Console apps (`OutputType=Exe`) | `TheQuran.Analysis.Runner`, `.Diagnostics`, `.Report` |
| Tests | `TheQuran.Analysis.Tests` (MSTest; excluded from default `dotnet test` via `IsTestProject=false`) |

## Packages

Versions are pinned centrally in `Directory.Packages.props` (Central Package Management).

| Category | Package | Version | Used by |
|----------|---------|---------|---------|
| Numerics / mathematics | I-Synergy.Framework.Mathematics | 2026.11119.12316 | `Patterns` |
| CSV | CsvHelper | 34.1.0 | `Code19`, `Output`, `WordAnalysis`, `Report` |
| PDF | Syncfusion.Pdf.Net.Core | 35.2.12 | `Report` |
| Testing | MSTest | 4.5.3 | `Tests` |
| Assertions | FluentAssertions | 8.11.0 | `Tests` |
| Coverage | coverlet.collector | 10.1.1 | `Tests` |

Syncfusion requires a license key at runtime, supplied through the `SYNCFUSION_LICENSE_KEY`
environment variable. Do not commit it.

## Data

- **Inputs:** plain text in `resources/Quran/` (pipe-separated `.txt` editions, and `quran_structure.json`).
  `QuranLoader` also accepts JSON. The Runner's default lookup prefers `quran_simple_bismillah.txt`, then
  `quran_simple.txt`, then `quran.json`.
- **Fonts:** `assets/fonts/ttf/` (Report PDFs)
- **Outputs:** CSV, JSON, and Markdown from `Runner` (under `<output>/output/`); verdict PDFs in
  `documents/analysis/`; counting trace from `Diagnostics` in `.ai/tmp/` (git-ignored)

No database, ORM, or message bus.

## Development Tools

- **SDK:** .NET 11.0.100 (see `global.json`)
- **Solution:** `The Quran - Analytics.slnx`
- **IDE:** Visual Studio / Rider / VS Code (`.vscode/settings.json` sets `dotnet.defaultSolution`)
- **Version control:** Git
- **Environment:** set `MSBUILDDISABLENODEREUSE=1` and pass `-nodeReuse:false` on every build (see `preferences.md` → Environment → Builds)

## Package Management

- **Version control:** Central Package Management (`Directory.Packages.props`)
- **Package source:** nuget.org only (`nuget.config`, with a package source mapping to nuget.org)
- **Version strategy:** pinned versions in `Directory.Packages.props`

## Forbidden Technologies

The template's CQRS, EF Core, API, and Blazor/MAUI rules do not apply in this solution. The following
still apply to any new test code written here:

| ❌ DO NOT USE | ✅ USE INSTEAD | Reason |
|---|---|---|
| xUnit / NUnit | MSTest | Project standard |
| SpecFlow | Reqnroll (if BDD is ever added) | OSS fork, no license needed |

## Related Repositories

- `The Quran` — app, API, data layer, Aspire, store deployment
- `The Quran - Only the Book` — book manuscript and research
