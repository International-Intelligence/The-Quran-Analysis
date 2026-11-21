# Golden Ratio & Fibonacci Analysis
Status: DONE
Started: 2026-08-11

## Steps
- [x] Create IQuran.Analysis.GoldenRatio project with .csproj
- [x] Create GoldenRatioModels.cs (result record types)
- [x] Create GoldenRatioEngine.cs (all analysis methods)
- [x] Add project to solution file
- [x] Create unit tests
- [x] Wire into AnalysisRunner pipeline
- [x] Build and verify

## Notes
- Follows existing engine pattern: static class → record results → runner orchestration
- Uses only structural data (verse counts, letter counts) — no gematria
- Key claims: sura position+verseCount repeated/unique ratio ≈ φ, even-sum identity, 57/57 median split, 6×19 block symphony, Fibonacci patterns

## Verification (2026-08-11)
- `dotnet build` full solution: 0 errors (only pre-existing MAUI CA1416 warnings)
- All 7 GoldenRatioEngineTests pass
- RepeatedSum=7906, UniqueSum=4885, Ratio=1.618424 (dev 0.0241% from φ)
- EvenSum=6236, OddSum=6555 → both identities match exactly
- Median split exact 57/57, 0 at boundary=39
- Fibonacci verse-count suras: [31, 43, 54, 60, 92, 94, 95, 97, 98, 99, 102, 103, 105, 108, 110, 111, 113]
- Permutation test: 0/10000 shuffles closer to φ (p = 0.000000)

## Refactor (2026-08-11): Use actual Quran data instead of hardcoded VerseCounts
- Removed the hardcoded `VerseCounts` array from GoldenRatioEngine.cs
- `AnalyzeAll` now extracts verse counts from the passed `QuranText`: `int[] verseCounts = Enumerable.Range(1, 114).Select(s => quran[s].Count).ToArray();` and `int totalVerses = verseCounts.Sum();`
- Removed the validation warnings that compared data against the (now-removed) hardcoded array
- All computation methods now take `int[] verseCounts`; `ComputeEvenOddIdentity` also takes `int totalVerses` and uses it as `expectedEven` (no longer hardcoded 6236); `expectedOdd` remains 6555
- `ComputeSuraSumRatio` and `RunPermutationTest` use `verseCounts.Length` instead of hardcoded 114
- Updated GoldenRatioEngineTests.cs to build `_verseCounts`/`_totalVerses` from the loaded Quran in `[TestInitialize]` and pass them to each method; `EvenOddIdentity_MatchesExpected` now asserts against `_totalVerses`
- Added `using System.Linq;` to the test file
- Verified: `dotnet build analysis/IQuran.Analysis.GoldenRatio` → 0 warnings / 0 errors; `dotnet test tests/IQuran.Analysis.Tests --filter GoldenRatio` → all 7 tests pass
