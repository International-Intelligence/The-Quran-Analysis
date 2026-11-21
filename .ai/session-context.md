# The Quran - Analytics Session Context

**Last Updated:** 2026-11-21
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
