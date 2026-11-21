using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Exhaustive prefix-sum search over all consecutive sura ranges for four metrics
/// (verse count, letter count, word count, abjad value). Finds every range whose
/// aggregate metric is divisible by 19.
/// </summary>
public static class SuraDiscoveryEngine
{
    private const int M = 19;
    private const int S = 114;

    public static List<SuraRangePattern> FindAll(List<SuraMetrics> suras)
    {
        var byIdx = suras.ToDictionary(s => s.Sura);

        long[] vcPfx = new long[S + 1];
        long[] lcPfx = new long[S + 1];
        long[] wcPfx = new long[S + 1];
        long[] avPfx = new long[S + 1];

        for (int s = 1; s <= S; s++)
        {
            var sm    = byIdx[s];
            vcPfx[s]  = vcPfx[s - 1] + sm.VerseCount;
            lcPfx[s]  = lcPfx[s - 1] + sm.TotalLetters;
            wcPfx[s]  = wcPfx[s - 1] + sm.TotalWords;
            avPfx[s]  = avPfx[s - 1] + sm.TotalAbjad;
        }

        (string Name, long[] Pfx)[] metrics =
        [
            ("verses",  vcPfx),
            ("letters", lcPfx),
            ("words",   wcPfx),
            ("abjad",   avPfx),
        ];

        var results = new List<SuraRangePattern>();

        foreach (var (name, pfx) in metrics)
        {
            for (int from = 1; from <= S; from++)
            {
                for (int to = from; to <= S; to++)
                {
                    long val = pfx[to] - pfx[from - 1];
                    if (val > 0 && val % M == 0)
                        results.Add(new SuraRangePattern(name, from, to, to - from + 1, val, val / M));
                }
            }
        }

        return results;
    }
}
