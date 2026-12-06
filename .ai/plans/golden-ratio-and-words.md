# Golden ratio and word analysis under the book method

Requested by the user on 2026-12-06 ("Ja, pak de gulden snede en woordanalyse op").

## Why

The claim matrix, the reports and `claims-overview.md` cover Code 19 only. Two other parts of the engine are outside
the book method:

- `TheQuran.Analysis.GoldenRatio` checks five structural findings and a Fibonacci count. They have no source and are
  not in the claim matrix.
- `TheQuran.Analysis.WordAnalysis.WordFrequencyEngine` counts words over `AllVerses` (includes the 112 verse-0
  Bismillahs), with the default reader and the old abjad. It checks no claim.

## Golden ratio (structure only; letter rules do not matter, the verse numbering does)

Add as claims, each measured on the four text versions A to D, with the evidence class "project finding" unless a
source is known. Reuse `GoldenRatioEngine`, `PhysicalFacts` patterns and `ClaimVerdictMatrix`; no duplicate types.

1. G01: repeated sum ÷ unique sum of (sura number + verse count) is within 0.1% of φ (state the threshold and report the
   deviation). Under B 1.6184 (0.024%); under C and D 1.6191 (0.065%).
2. G02: sum of the (sura number + verse count) values that are even equals the total verse count; G03: the odd ones
   sum to 6555. Note in the text that they are one fact (the total is 6555 + verses).
3. G04: 57 suras have more than 39 verses, 57 fewer, none exactly 39.
4. G05: the 6×19 block parity pattern as the engine defines it; state the definition in the claim text.
5. Fibonacci verse counts: probe (a count, not a claim); give the expected count under the engine's shuffle.
6. Site claims from quranic-miracles.com/miracles/mathematical (assessed in the book repository, file
   `src/one/research/mathematical-miracles-assessed.md`, read only): "16:18 is the golden ratio" is not a claim about
   the text (a reference is not a number; 16/18 = 0.889, 18/16 = 1.125); "the sum of all verse numbers is 333,667"; "the
   odd verse numbers sum to 6,236 and the even verse numbers sum to 6,236" (computed 166,649 and 167,018).
7. The engine's permutation test (p = 0 over 100,000 shuffles) does not correct for the choice of the metric; say so in
   the report text, and give the deviation under each version.

## Word analysis

1. `WordFrequencyEngine` follows the book method: numbered verses only (version B), words as written, abjad values by
   `BookRules` (ة 400, ى 10, hamza carriers). Tests: counts sum to the word total of version B; abjad of a few known
   words; `words.csv` columns stay.
2. Check the site's word-pair claims under the word rule (read the claim list and stated figures from the book
   repository, read only: `numerical-miracles-assessed.md`, `mathematical-miracles-assessed.md`, `claims-register.md`
   C-550, C-574): يوم 365 and شهر 12 already exist; add angels/devils 88 each, faith/disbelief 17 each, hot/cold 4 each,
   land 13 / sea 32 (index page says 12 / 32), life/death 145 each, this world/hereafter 115 each, benefit/corruption 50
   each, and any further word-count claim on those pages. One word rule for every claim; define each word's forms from
   the rule, not from the result. Show the figure from the book repository next to ours when they differ, and say why
   (rule difference). Source URL for each claim.
3. Reconcile with C-550: ours reaches 365 for يوم only under the word rule, which was written after the counts were
   seen; the report states this in the claim's text.

## Output

New claim families in `ClaimSets`, rows in the matrix and `claim-verdicts.md`, the Word reports (new sections), updated
`claims-overview.md` (counts, tables, sources) and `method-for-chapter.md` (one short section on structure and word
claims). Tests. No change to Quran text; no write to the app or book repository.

## Limits

Other Runner outputs (verses.csv, suras.csv and the Metrics/Patterns engines) still use the default reader; listed as
open, not changed here.
