# The Quran - Analytics Session Context

**Last Updated:** 2026-12-05
**Written By:** Claude Code
**Project Version:** 2026.0.0 (sdk: 11.0.100)

---

## Project Overview

**Purpose:** Standalone Quran mathematical/linguistic analysis (Code 19, golden ratio, letter/word patterns, null-model statistics).
Class-library engines (`src/TheQuran.Analysis.*`), console runners (Runner, Diagnostics, Report) and an opt-in MSTest suite
(`tests/TheQuran.Analysis.Tests`, run with `-p:IsTestProject=true`).
**Split:** This repo was split from the original "The Quran" repo on 2026-11-21. The app/API/data/book/store material lives in the sibling repos
`The Quran` and `The Quran - Only the Book`. The removed files, including the full previous session history, were moved (not deleted) to
`..\Analytics-removed\` (e.g. `.ai\session-context.full-history.md`); delete that folder after review.

## State (2026-11-21)

- Build clean (0 warnings, 0 errors); 48/48 analysis tests pass; Runner smoke run OK (loads `resources/Quran/quran_simple.txt`).
- Report needs env var `SYNCFUSION_LICENSE_KEY`; it writes `documents/analysis/*.pdf` and uses `assets/fonts/ttf/Amiri-*.ttf`.
- Repo-cleanup record: `.ai/completed/analytics-repo-cleanup.md`.
- Nothing committed yet (git: branch `development`, one initial commit).

## State (2026-12-05)

- Claim verdicts now cover four text versions plus six alternative counting rules; Report writes `documents/analysis/claim-verdicts.md`
  without a licence key. 90/90 analysis tests pass. Record: `.ai/completed/claim-counting-fix.md`. Not committed. PDFs not re-rendered.
- `documents/analysis/claims-overview.md` is the book document: 97 claims with source URLs.
- Purpose stated by the author (2026-12-05): not to prove Khalifa or others right, but to show for a book chapter that the counting method
  is arbitrary. The Arabic text is never altered to make a count work. Chapter material: `documents/analysis/method-for-chapter.md`
  with `method-check.py` (128 fixed methods against 33 claims). The author adopted the fixed method and its word rule on 2026-12-05;
  open: letter value of ة, and the exact-form claims. The analysis engine does not implement the book method yet.
- Open: F34 sums the wrong suras per letter (Khalifa App. 1 table 6); F07, F24, F33 differ from the source's method; N18 looks like a
  miscopy of Y.S. in sura 36; several source claims are not yet checked in code (list at the end of the overview). User has not yet
  chosen between primary and alternative word rules.

---

## State (2026-12-05, book method built)

- The analysis engine now applies the book method as its primary rules (`BookRules.cs`): 47 hold, 46 fail, 2 open (N22, N23), 2 probe.
  96/96 tests pass. Record: `.ai/completed/book-counting-method.md`. Not committed.
- Decided by the author: hisab al-jummal (abjad), ة counts as ت (400) and is not ه, ى = 10. Undecided: ء, ؤ, ئ (affects N18, N22, N23).
- Book documents: `documents/analysis/claims-overview.md`, `method-for-chapter.md`, `abjad-values.md`; check script `method-check.py`.
- Open: PDFs not re-rendered; Diagnostics prints old-rule traces; QuranLoader splits the initials into words (SC01-03 only).
- This supersedes the open items of the earlier 2026-12-05 state where they conflict.

---

## State (2026-12-05, hamza rule and Quran source)

- Hamza carrier rule in the engine (carrier counts, hamza never): book verdicts 43 hold, 52 fail, 2 probe. 97/97 tests pass. Not committed.
- Claims that state a figure now require that figure (not just divisibility by 19).
- No Quran copy in this repo: `QuranSource` reads `../The Quran/resources/Quran` (override `QURAN_SOURCE`); `resources/Quran` removed (staged).
  The app repo is checked out on `prototype/lucene-search`, which is the correct version; `main` is stale (translations differ, Arabic equal)
  and 9 local commits were unpushed. The user declined recording branch/commit in reports ("niet nu").
- `resources/Hamzah_...pdf` (Van Putten 2018) was added by the user; it is marked all rights reserved.
- Open: Diagnostics prints old-rule traces; QuranLoader splits initials (SC01-03 only); the 256-method script still counts the hamza.
- 2026-12-06: reports are Word documents (Open XML SDK, no licence; the PDF code, Syncfusion package and the old PDFs are gone).
  `TheQuran.Analysis.Report` writes `documents/analysis/Code19-Khalifa-Claims.docx`, `Code19-Project-Findings.docx` and
  `claim-verdicts.md`; run without `--runs` for the full 10,000-run null test (about 11 min); current files come from `--runs 50`.
  Golden ratio/structure (G01-G10) and word-count claims (W01-W17) are in the matrix (no 1-in-19 expectation, SELECTED).
  `WordFrequencyEngine` follows the book method. Book verdicts: 52 hold, 68 fail, 4 probe (124 rows). 174/174 tests pass. Not committed.
  Random-text test under book rules: 3 of 32 per-sura totals, p = 0.24 (50-run figure differs).
- Open: Word files not yet opened in Word by the user (inline Arabic, tables); full-run docx not generated; Runner CSV outputs from the
  Metrics/Patterns engines still use the default reader; Diagnostics prints old-rule traces; QuranLoader splits initials (SC01-03 only).
- Supersedes earlier 2026-12-05 states where they conflict.

---

## User Preferences

### Development Workflow

- **Autonomy level:** Full autonomy — agents have full repo access, execute without asking
- **Progress tracking:** Real-time updates to progress files required for multi-step tasks
- **Testing approach:** MSTest + FluentAssertions (analysis tests are opt-in via `-p:IsTestProject=true`)
- **Documentation level:** XML docs on all public APIs, architecture diagrams for complex flows

### Communication Style

- **Formality:** Direct and matter-of-fact, no sycophancy
- **Clarifications:** Proceed with reasonable assumptions; ask only when ambiguous
- **Status updates:** Automatic real-time progress tracking via progress files
- **Error reporting:** Report all issues immediately with context

### Code Style Preferences

- **Immutability:** Records for result/model types where practical
- **Expression-bodied members:** Use extensively where single-line
- **Null handling:** Nullable reference types enabled globally
- **Comments:** For complex logic only; code should be self-documenting

---


---

## Domain-Specific Knowledge

### Analysis Engine

**Status:** Complete and functional
**Location:** `src/TheQuran.Analysis.*/`
**Use As Template:** No — standalone subsystem, not a client/server domain

**Key Learnings:**
- TheQuran.Analysis.Core: `QuranLoader`, `ArabicNormalizer`, shared data models
- TheQuran.Analysis.Code19: `HashEngine`, `PhysicalFacts`, `GF19LinearCode` — mathematical Code 19 analysis
- TheQuran.Analysis.Metrics: `MetricsEngine` (sura metrics, verse metrics)
- TheQuran.Analysis.Patterns: `PatternEngine`, `CompositeLetterEngine`, `StatisticsEngine`, `NullModelEngine`
- TheQuran.Analysis.WordAnalysis: `WordFrequencyEngine`
- TheQuran.Analysis.Output: `CsvExporter`, `JsonExporter`
- Output: 4 modes (with/without bismillah, with/without 9:128-129), writes CSV/JSON
- No dependency on API or UI — fully standalone

---


(Also present: `TheQuran.Analysis.GoldenRatio`, `Diagnostics`, `Report`, `Runner`; see README.md for the full table.)
