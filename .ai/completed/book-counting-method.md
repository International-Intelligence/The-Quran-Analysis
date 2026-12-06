# Book counting method
**Status:** DONE
Started: 2026-12-05

## Steps
- [x] Verify and correct method-check.py and the book documents
- [x] Book normalisation and word rule in CountingRules
- [x] Primary claim rules use the book method; old rules kept as alternatives
- [x] Open status for undecided letter values
- [x] Fix F04, F07, F24, F34, P03
- [x] Report output leads with the book verdict
- [x] Tests, README, Diagnostics (tests and README updated; Diagnostics compiles, its diagnostic output still shows the old rules)
- [x] Build clean and all analysis tests pass

## Notes

- Verified 2026-12-05: build 0 warnings, 96/96 tests, claim-verdicts.md regenerates identically.
- Book verdicts: 47 hold, 46 fail, 2 open (N22, N23), 2 probe.
- Left: PDFs not re-rendered (no licence key); Diagnostics prints old-rule traces; QuranLoader splits initials (SC01-03).
