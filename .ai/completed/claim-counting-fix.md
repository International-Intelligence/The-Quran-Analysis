# Claim counting fix
Status: DONE
**Status:** DONE
Started: 2026-12-05

## Steps
- [x] Text versions and matrix evaluator
- [x] Fix N03, N04, A1, N08, F20
- [x] Alternative readings for the six disputed claims
- [x] Investigate quran.txt normalisation
- [x] Report output (markdown and PDF sections)
- [x] Tests, README, build verification

## Notes
Baseline before changes: build clean, 48/48 tests pass.
quran.txt شيء: the Uthmanic rasm writes شَىءٍ (ى + ء). ArabicNormalizer folds ى to ا, so the token is شاء (the verb).
quran_simple.txt has 0 occurrences of ى followed by ء, so a fold of ى+ء to ي changes no quran_simple count.
