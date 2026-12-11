# PDF reports follow the book method

Approved by the user on 2026-12-06 ("Ja, pas ze aan").

## Problem (found in the PDFs rendered on 2026-12-06, in `.ai/tmp/`)

1. Headline totals and tables use version A (42 hold, 53 fail). The book method is version B (43 hold, 52 fail).
2. Narrative, method and caveat text in `VerdictReport.cs` is hardcoded and predates the book method.
3. Text extraction shows characters missing throughout: "9:128129", "NC01NC15", "af text", "isb al-jummal",
   "Uthmn", Arabic words inside Latin sentences. The Latin font appears to lack these glyphs.

## Changes

1. Summary, headline, family/tier tables, claim cards, null-model run and console totals use version B. A, C and D
   appear only as comparison in the four-version section.
2. Rewrite the prose to match `documents/analysis/method-for-chapter.md`. Counts and claim ID lists are computed from
   the results, never typed into the text. Remove statements that the engine does not compute or the documents do not
   support. English, direct, no filler, no apologetic or self-announcing prose.
3. Every character used in the report renders: Unicode TrueType font for Latin text with diacritics and dashes,
   right-to-left handling for Arabic inside Latin sentences.
4. Prose is built in code that is testable without a Syncfusion licence; tests cover headline totals and claim lists.

## Limits

No licence key is read or set by the agent. The user renders the PDFs; the result is then checked with `pdftotext`.
Committed PDFs in `documents/analysis/` stay untouched. No commit.
