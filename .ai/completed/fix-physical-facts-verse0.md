# Fix PhysicalFacts.cs for verse-0 Bismillah format

Status: DONE
Started: 2026-08-11

## Steps
- [x] Add helper methods (SurasWithBismillah, NumberedVerses, FirstNumberedVerse)
- [x] Fix verse count checks: F05, N23 (F14 handled via index fix)
- [x] Fix first-verse access `q[s][0]`: F09, F20-f9, P07
- [x] Fix verse iteration: F03, F04, F17, FX10 (+ F20 mirrors)
- [x] Fix index-based verse access broken by verse-0: F14 (q[27][29]), F18 (q[74][29])
- [x] Fix verse-count facts: N12, N13, P01, P08
- [x] Fix NC facts: q.TotalVerseCount → q.NumberedVerseCount, q[s].Count → q.NumberedCount(s)
- [x] Fix بسم location facts FX15, N21 to exclude verse 0
- [x] Build and run runner, verify pass count improves
- [x] Report final pass count and changed facts

## Notes
- Baseline: 35/90 (full), 31/90 (ex9-128-129)
- Data files quran_simple.txt and quran_simple_bismillah.txt are identical, both have verse-0 Bismillahs
- 112 suras (all except 1, 9) have verse 0
