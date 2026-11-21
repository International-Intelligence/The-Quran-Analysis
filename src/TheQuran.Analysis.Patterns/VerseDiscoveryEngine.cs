using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Patterns;

/// <summary>
/// Scans every verse in the Quran and returns those where at least one
/// of lc, wc, or abjad value is divisible by 19.
/// </summary>
public static class VerseDiscoveryEngine
{
    private const int M = 19;

    public static List<VerseHit> FindAll(QuranText q)
    {
        var hits = new List<VerseHit>();

        for (int s = 1; s <= 114; s++)
        {
            var verses = q[s];
            for (int vi = 0; vi < verses.Count; vi++)
            {
                var v     = verses[vi];
                int lc    = v.LetterCount;
                int wc    = v.WordCount;
                long av   = v.AbjadValue;

                bool lcDiv = lc > 0 && lc % M == 0;
                bool wcDiv = wc > 0 && wc % M == 0;
                bool avDiv = av > 0 && av % M == 0;

                if (lcDiv || wcDiv || avDiv)
                    hits.Add(new VerseHit(s, vi + 1, lc, wc, av, lcDiv, wcDiv, avDiv));
            }
        }

        return hits;
    }
}
