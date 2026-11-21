using TheQuran.Analysis.Core;
using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Tests every 2-, 3-, and 4-letter subset of the 29 Arabic letters
/// across each named sura group, reporting combinations whose combined
/// count is divisible by 19.
/// <para>
/// WARNING: This engine runs C(29,2)+C(29,3)+C(29,4) = 27,811 combinations × 8 groups
/// = 222,488 total checks. At the 1/19 threshold with NO multiple-comparison correction,
/// approximately 11,710 false positives are expected by chance alone. Results MUST be
/// interpreted with this in mind — most "discoveries" are noise.
/// </para>
/// </summary>
public static class CompositeLetterEngine
{
    private const int M = 19;

    private static readonly (string Name, int[] Suras)[] Groups =
    [
        ("Initialed-29", [2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,
                          36,38,40,41,42,43,44,45,46,50,68]),
        ("HaMim-7",      [40,41,42,43,44,45,46]),
        ("ALM-6",        [2,3,29,30,31,32]),
        ("ALR-5",        [10,11,12,14,15]),
        ("Last-10",      [105,106,107,108,109,110,111,112,113,114]),
        ("First-19",     [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19]),
        ("Meccan-short", [93,94,95,96,97,98,99,100,101,102,103,104,105,106,
                          107,108,109,110,111,112,113,114]),
        ("Full-Quran",   [.. Enumerable.Range(1, 114)]),
    ];

    /// <summary>Find all multi-letter combinations (size 2–4) divisible by 19 in each named group.</summary>
    public static List<CompositeLetterResult> FindAll(List<SuraMetrics> suras, int maxComboSize = 4)
    {
        // Total checks = C(29,2)*8 + C(29,3)*8 + C(29,4)*8 = 222,488
        // At 1/19 threshold, expected false positives ≈ 11,710
        // Results are NOT corrected for multiple comparisons
        char[] letters = [.. ArabicNormalizer.Abjad.Keys];

        // Build lookup: sura → letter → count
        var lookup = suras.ToDictionary(s => s.Sura, s => s.LetterTotals);

        // Pre-aggregate per group to avoid redundant summing inside the combo loop
        // groupTotals[groupIdx][letterIdx] = total count of that letter across all group suras
        int[][] groupTotals = [.. Groups.Select(g =>
            letters.Select((_, li) =>
                g.Suras.Sum(s => lookup.GetValueOrDefault(s)?.GetValueOrDefault(letters[li]) ?? 0)
            ).ToArray()
        )];

        var results = new List<CompositeLetterResult>();

        for (int gi = 0; gi < Groups.Length; gi++)
        {
            var (name, suraSet) = Groups[gi];
            int[] gt = groupTotals[gi];

            for (int size = 2; size <= maxComboSize; size++)
            {
                foreach (int[] combo in Combinations(letters.Length, size))
                {
                    long total = combo.Sum(li => gt[li]);
                    if (total > 0 && total % M == 0)
                    {
                        string combination = string.Join("+", combo.Select(li => letters[li].ToString()));
                        results.Add(new CompositeLetterResult(
                            combination, name, suraSet.Length, total, total / M, true));
                    }
                }
            }
        }

        return results;
    }

    private static IEnumerable<int[]> Combinations(int n, int k)
    {
        int[] indices = [.. Enumerable.Range(0, k)];
        while (true)
        {
            yield return (int[])indices.Clone();

            int i = k - 1;
            while (i >= 0 && indices[i] == i + n - k) i--;
            if (i < 0) yield break;

            indices[i]++;
            for (int j = i + 1; j < k; j++)
                indices[j] = indices[j - 1] + 1;
        }
    }
}
