# Claim counting fix

Approved by the user on 2026-12-05 ("Yes, fix the counting"): report every claim in four text versions and show the
six disputed counting rules as alternatives until the user chooses. Background: `documents/analysis/claims-overview.md`.

## Versions

| Key | Verse-0 Bismillahs | 9:128-129 | Verses |
|---|---|---|---|
| A | counted | included | 6348 |
| B | removed | included | 6236 |
| C | counted | removed | 6346 |
| D | removed | removed | 6234 |

## Changes

1. New `TextVersions` enum (plural, rule 7) and a helper that derives each version with `QuranText.Without`. Reuse any
   mode handling already in `TheQuran.Analysis.Runner/Program.cs`; do not duplicate it.
2. A matrix evaluator: runs `PhysicalFacts.CheckAll` per version, one row per claim. Primary verdicts for version A stay
   the default of `CheckAll`.
3. N03/N04 select 9:128-129 by verse number, not by position. A1 is evaluated only where 9:128-129 are present and is
   "not applicable" in C/D. N04 is "not applicable" in C/D.
4. N08 holds only when the published 28063 is measured; divisibility goes in the notes.
5. F20 asserts nothing (defective definition: expects 570 from parts that include 2698); notes say so.
6. Alternative readings for F11, F21, N20, P02, P05, P09: named rules in `CountingRules`, reported beside the primary
   verdict. Primary rules do not change.
7. `quran.txt` gives 0 for شيء: find the cause; fix only if every `quran_simple.txt` count stays identical, else report.
8. Report tool writes `documents/analysis/claim-verdicts.md` (works without the Syncfusion key) and adds the
   four-version table and alternatives to the PDFs. Fix hardcoded copy that the new verdicts make wrong.
9. Tests, README, and the Diagnostics trace where they describe changed behaviour.

## Done

Build clean, all analysis tests pass, the generated matrix matches the independently measured values in the overview.
