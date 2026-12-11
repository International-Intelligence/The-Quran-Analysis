# PDF reports follow the book method
**Status:** DONE (superseded: reports are Word documents, see word-reports.md)
Started: 2026-12-06

## Steps
- [x] Use version B for headline, tables, cards, null model and console
- [x] Rewrite prose with computed counts and claim lists
- [x] Fix missing glyphs and inline Arabic
- [x] Add tests for report content without a licence
- [x] Build and run all tests

## Notes
- Build: Report and solution 0 warnings, 0 errors. Tests: 113/113 pass (97 existing + 16 in ReportContentTests).
- Markdown (claim-verdicts.md) regenerates byte-identical without the licence key.
- Null model (per-sura totals divisible by 19, 32 suras in the sets, 10,000 runs, seed 19), four runs:
  B book letters (primary): 3, mean 1.7289, p = 0.2430. B default letters: 5, 1.6940, p = 0.0264.
  A default letters: 4, 1.7204, p = 0.0906. A book letters: 7, 1.7109, p = 0.0012.
  claims-overview.md cites p = 0.09 (A, default letters) as not significant; the primary B book result is not significant.
- PDFs not rendered (no licence used). User renders; check with pdftotext for glyphs and layout.
- Font: Amiri (OFL) for all text; every character in the engine text, the Quran source and the report prose is in its cmap (except ≡ and →, mapped to words in Typeset).
- Rendering fixes (user render, round 2), verified by reasoning and layout tests only, not by rendering:
  - Right-edge clip: cause was Syncfusion's default 40 pt page margins plus PageWidth taken from the page size, so content ran to x=555. Now the page is set to A4 (595×842) with zero margins, and PageWidth, PageBottom and footer use the page graphics ClientSize. Header and footer right text uses PageWidth − MarginX.
  - Table widths: TableColumns.Widths scales weights to ContentWidth exactly.
  - Invisible inline Arabic: cause was each run drawn into a rectangle exactly its measured width with default word wrap, so a run that measured wider than the box wrapped character by character and drew nothing visible. Now RunBox.ForArabic gives a box whose right edge is the run's right edge, width 3×measured + 40, right-aligned, WordWrap None.
  - Full stops: Amiri has no lighter period glyph; left as is.
  - `--runs N` added (default 10,000, all four null runs); the null-model section says the figures come from N runs when N ≠ 10,000.
  - Tests: ReportLayoutTests (13 tests): no line wider than maxWidth, Arabic segments non-empty with positive width, RunBox right edge, TableColumns sums and rejects bad weights, intro run-count sentence. Suite: 126/126 pass.
  - Run with `--runs 500` and no licence key: Markdown byte-identical; committed PDFs untouched.
