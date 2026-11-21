# Analytics repo cleanup

Status: DONE
Date: 2026-11-21

## Goal
This repo keeps only the analytics discipline (`TheQuran.Analysis.*` + tests). The app, API, data,
book, store-deployment and design material were split into `The Quran` / `The Quran - Only the Book`.
Remove what no longer belongs and make what remains build and run on its own.

## Findings
- `src/` and `tests/TheQuran.Analysis.Tests` already contain only analytics code (10 projects).
- `The Quran - Analytics.slnx` still lists ~20 projects that do not exist here, and points the 9 analysis
  projects at `analysis/` while they now live in `src/`.
- `tests/TheQuran.Analysis.Tests.csproj` references `..\..\analysis\...` (broken). The project-to-project
  references inside `src/` are fine.
- `Report/Program.cs` reads the Syncfusion license key from `src/TheQuran.App.Web/Program.cs` (gone) — broken.
- Tools locate the repo root by searching upward for `resources/Quran/quran_simple.txt`.
  Report also needs `assets/fonts/ttf/Amiri-Regular.ttf` and writes to `documents/analysis/`.
- `Directory.Packages.props`: only CsvHelper, I-Synergy.Framework.Mathematics, Syncfusion.Pdf.Net.Core, MSTest,
  coverlet.collector, FluentAssertions are used. The other ~40 versions are app/API/UI leftovers.
- `README.md` (uncommitted edit) describes the whole app, 27 projects, and an `analysis/` folder.
- `azure-pipelines.yml` is the app/API/store release pipeline (SetVersion, Infra, API, Web, 4 store stages).
- `.ai/tmp/` is 1.0 GB of gitignored scratch.

## Existing types reused
All `TheQuran.Analysis.*` types are kept unchanged. No new types are created.

## KEEP
- `src/TheQuran.Analysis.*` (10 projects), `tests/TheQuran.Analysis.Tests`
- `resources/Quran/` (the analysis input data; trimmed — see Decisions)
- `documents/analysis/` (generated verdict PDFs)
- `assets/fonts/ttf/Amiri-Regular.ttf` (+ `Amiri-Bold.ttf` if present) — Report fonts only
- `global.json`, `nuget.config`, `.editorconfig`, `.gitattributes`, `.gitignore`, `LICENSE`, `license.txt`, `icon.png`
- `AGENTS.md`, `.ai/` (tooling, skills, agents, scripts, tests, reference, patterns), `.claude/`, `.github/`, `.vscode/`, `.config/`
  (but see edits below)
- `pytest.ini`, `pip.ini` (`.ai/tests` still uses them)

## REMOVE
| Path | Why |
|---|---|
| `aspire.config.json` | points at the AppHost that no longer exists |
| `azure-pipelines.yml` | app/API/store pipeline; replace with a small build+test pipeline only if you want one |
| `scripts/` (all, incl. `quran/`) | store deployment, signing, screenshots, translation normalizer |
| `docs/` (`design`, `slices`) | app design system and app vertical slices |
| `documents/Apple`, `documents/Google`, `documents/design`, `documents/Quran`, `documents/CONVERSION-SUMMARY.md`, `documents/documents.md` | store listings, UI mocks, book conversion |
| `assets/` except the Amiri font | app icons, SVG, Affinity files, ~200 MB fonts |
| `resources/TheQuran.zreproj`, translation files not used by analysis | app resources |
| `notes/`, `todo.md` (empty), `TestResults/`, `.pytest_cache/` | stray / generated |
| `.ai/analysis/` | translation reviews and glossaries (book/translation work) |
| `.ai/completed|plans|progress` entries about the app, book, translations, store releases | history of other disciplines (see Decisions) |
| `.github/workflows/validate-template.yml` | template-repo workflow, not this project |
| `.vscode/launch.json` MAUI + Aspire configs | targets deleted projects |
| `.config/dotnet-tools.json` | kiota + dotnet-ef are not used here |
| `src/*/bin`, `src/*/obj`, `tests/*/bin`, `obj` | build output (already gitignored) |

## EDIT
1. `The Quran - Analytics.slnx` — keep only the 10 analysis projects + test project + solution items; drop dead folders/files.
2. `tests/.../TheQuran.Analysis.Tests.csproj` — fix references to `..\..\src\TheQuran.Analysis.*`.
3. `Directory.Packages.props` — prune to the 6 used packages.
4. `Directory.Build.props` — drop `<None Include="..\..\icon.png"/>` / `readme.md` / `license.txt` items (relative paths wrong from `src/*`), Android SDK block, app `Product`/repo URL stays only if you confirm.
5. `Report/Program.cs` — read the Syncfusion key from env var `SYNCFUSION_LICENSE_KEY` instead of the deleted web app.
6. `README.md` — rewrite for the analytics repo (project table, how to run Runner/Report/Diagnostics, how to run the opt-in tests).
7. `AGENTS.md` / `.ai/project/*` / `.ai/session-context.md` — update project description (still describes the MAUI/API app). Handoff written at the end.
8. `.gitignore` — drop app/book-only entries (book videos, UI screenshots, lucene).

## Steps
- [ ] Decisions confirmed
- [ ] Fix solution, test csproj, props files (developer)
- [ ] Replace license-key lookup in Report (developer)
- [ ] Delete removed paths
- [ ] Build (`MSBUILDDISABLENODEREUSE=1`, `-nodeReuse:false`) and run the analysis tests with `-p:IsTestProject=true`
- [ ] Smoke-run Runner + Report from the new layout
- [ ] Rewrite README + project docs, update session-context, move this plan to `.ai/completed/`

## Safety
- All deletions are of tracked-or-untracked files that already exist in `The Quran` / `The Quran - Only the Book`
  (verified for resources, documents, docs, assets, scripts, .ai/analysis). The only commit in this repo is the
  initial README/.gitignore, so deletions are NOT recoverable from git here — the sibling repos are the backup.
- Nothing is committed or pushed.

## Decisions needed
1. `.ai` history (`completed/plans/progress`): delete the non-analytics entries, or keep everything?
2. `resources/Quran`: keep only `quran_simple.txt` (+ `quran.txt`, `quran_structure.json`), or all translations?
3. `.ai/tmp/` (1 GB scratch): empty it?
4. Replace the pipeline with a minimal build+test one, or no pipeline for now?
