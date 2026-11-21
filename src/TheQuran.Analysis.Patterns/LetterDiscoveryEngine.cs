using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Exhaustive search over all (letter, sura-range) combinations using prefix sums.
/// Finds every case where a letter count — alone or combined with another letter —
/// is divisible by 19.
/// </summary>
public static class LetterDiscoveryEngine
{
    private const int M = 19;

    /// <summary>
    /// Build prefix sums and scan all consecutive sura ranges for every letter.
    /// Also checks all letter-pair combinations within individual suras.
    /// </summary>
    public static LetterDiscovery FindAll(QuranText q)
    {
        char[]   letters = [..ArabicNormalizer.Abjad.Keys];
        int      L       = letters.Length;            // 29
        const int S      = 114;

        // prefix[letterIdx, sura] = sum of that letter across suras 1..sura (1-indexed)
        var prefix = new int[L, S + 1];

        for (int li = 0; li < L; li++)
        {
            char ch = letters[li];
            for (int s = 1; s <= S; s++)
            {
                int cnt = q[s].Sum(v => v.Letters.Count(c => c == ch));
                prefix[li, s] = prefix[li, s - 1] + cnt;
            }
        }

        var singleSura  = new List<LetterSuraPattern>();
        var ranges      = new List<LetterRangePattern>();
        var letterPairs = new List<LetterPairSuraPattern>();

        // -------------------------------------------------------------------
        // 1. Single letter × all consecutive ranges
        // -------------------------------------------------------------------
        for (int li = 0; li < L; li++)
        {
            char ch = letters[li];
            for (int from = 1; from <= S; from++)
            {
                for (int to = from; to <= S; to++)
                {
                    int count = prefix[li, to] - prefix[li, from - 1];
                    if (count > 0 && count % M == 0)
                    {
                        int multiple = count / M;
                        if (to == from)
                            singleSura.Add(new LetterSuraPattern(ch, from, count, multiple));
                        else
                            ranges.Add(new LetterRangePattern(ch, from, to, to - from + 1, count, multiple));
                    }
                }
            }
        }

        // -------------------------------------------------------------------
        // 2. Letter pairs × individual suras
        // -------------------------------------------------------------------
        for (int li = 0; li < L - 1; li++)
        {
            for (int lj = li + 1; lj < L; lj++)
            {
                for (int s = 1; s <= S; s++)
                {
                    int ca = prefix[li, s] - prefix[li, s - 1];
                    int cb = prefix[lj, s] - prefix[lj, s - 1];
                    int combined = ca + cb;
                    if (combined > 0 && combined % M == 0)
                        letterPairs.Add(new LetterPairSuraPattern(
                            letters[li], letters[lj],
                            s, ca, cb, combined, combined / M));
                }
            }
        }

        // -------------------------------------------------------------------
        // 3. Known structural groups (initialed sura sets, HaMim, etc.)
        // -------------------------------------------------------------------
        var groupPatterns = FindGroupPatterns(q, letters, prefix);

        return new LetterDiscovery(singleSura, ranges, letterPairs, groupPatterns);
    }

    private static List<LetterGroupPattern> FindGroupPatterns(
        QuranText q, char[] letters, int[,] prefix)
    {
        // Pre-defined sura groups of research interest
        var groups = new (string Name, int[] Suras)[]
        {
            ("Initialed-29",   [2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,36,38,40,41,42,43,44,45,46,50,68]),
            ("HaMim-7",        [40,41,42,43,44,45,46]),
            ("ALM-6",          [2,3,29,30,31,32]),
            ("ALR-5",          [10,11,12,14,15]),
            ("Last-10",        [105,106,107,108,109,110,111,112,113,114]),
            ("First-19",       [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19]),
            ("Meccan-short",   [93,94,95,96,97,98,99,100,101,102,103,104,105,106,107,108,109,110,111,112,113,114]),
        };

        int L = letters.Length;
        var results = new List<LetterGroupPattern>();

        foreach (var (name, suras) in groups)
        {
            for (int li = 0; li < L; li++)
            {
                char ch    = letters[li];
                int  total = suras.Sum(s => prefix[li, s] - prefix[li, s - 1]);
                if (total > 0 && total % M == 0)
                    results.Add(new LetterGroupPattern(ch, name, suras.Length, total, total / M));
            }
        }
        return results;
    }
}
