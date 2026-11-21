using System.Numerics;
using System.Text;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Metrics;

/// <summary>Computes all per-verse and per-sura metrics in a single O(N) pass.</summary>
public static class MetricsEngine
{
    private const int Modulus = 19;

    /// <summary>Single pass over all 6 236 verses; returns both lists.</summary>
    public static (List<VerseMetrics> Verses, List<SuraMetrics> Suras) ComputeAll(QuranText quran)
    {
        var verseMetrics = new List<VerseMetrics>(6236);
        var suraMetrics  = new List<SuraMetrics>(114);

        long cumLc = 0, cumAv = 0, cumWc = 0;
        int  verseIdx = 0;

        foreach (int snum in Enumerable.Range(1, 114))
        {
            var verses          = quran[snum];
            var suraLetterTotals = new Dictionary<char, int>();

            foreach (var v in verses)
            {
                verseIdx++;
                cumLc += v.LetterCount;
                cumAv += v.AbjadValue;
                cumWc += v.WordCount;

                var freq = v.Letters
                    .GroupBy(c => c)
                    .ToDictionary(g => g.Key, g => g.Count());

                foreach (var (ch, cnt) in freq)
                    suraLetterTotals[ch] = suraLetterTotals.GetValueOrDefault(ch) + cnt;

                verseMetrics.Add(new VerseMetrics
                {
                    Sura            = v.Sura,
                    Verse           = v.Number,
                    Text            = v.Text,
                    LetterCount     = v.LetterCount,
                    WordCount       = v.WordCount,
                    AbjadValue      = v.AbjadValue,
                    LcMod19         = v.LetterCount % Modulus,
                    AvMod19         = (int)(v.AbjadValue % Modulus),
                    LetterFreq      = freq,
                    CumulativeLc    = cumLc,
                    CumulativeAv    = cumAv,
                    CumulativeWc    = cumWc,
                    CumLcMod19      = (int)(cumLc % Modulus),
                    CumAvMod19      = (int)(cumAv % Modulus),
                    QuranVerseIndex = verseIdx,
                });
            }

            int  totalLc = verses.Sum(v => v.LetterCount);
            long totalAv = verses.Sum(v => v.AbjadValue);
            int  totalWc = verses.Sum(v => v.WordCount);
            var (c1, c2, c3) = ComputeClaims(snum, verses);

            suraMetrics.Add(new SuraMetrics
            {
                Sura         = snum,
                VerseCount   = verses.Count,
                TotalLetters = totalLc,
                TotalWords   = totalWc,
                TotalAbjad   = totalAv,
                VcMod19      = verses.Count % Modulus,
                LcMod19      = totalLc % Modulus,
                AvMod19      = (int)(totalAv % Modulus),
                LetterTotals = suraLetterTotals,
                C1Number     = c1,
                C1Remainder  = (int)(c1 % Modulus),
                C2Number     = c2,
                C2Remainder  = (int)(c2 % Modulus),
                C3Number     = c3,
                C3Remainder  = (int)(c3 % Modulus),
            });
        }

        return (verseMetrics, suraMetrics);
    }

    /// <summary>
    /// C1: every verse → str(sura)+str(verse) all concatenated.<br/>
    /// C2: str(sura) once + each letter_count concatenated.<br/>
    /// C3: str(sura) once + each verse: str(verse)+str(lc)+str(av) concatenated.<br/>
    /// Note: Sura 1 C2 = 119171211191843 (÷19) in the Khalifa edition (dagger‑alef
    /// spelling). The simple‑clean text produces 119181212191944 (not ÷19) because it
    /// substitutes explicit alef for dagger alef in verses 2,4,6,7.
    /// </summary>
    private static (BigInteger C1, BigInteger C2, BigInteger C3)
        ComputeClaims(int sura, List<Verse> verses)
    {
        string s   = sura.ToString();
        var    n1  = new StringBuilder();
        var    n2  = new StringBuilder(s);
        var    n3  = new StringBuilder(s);

        foreach (var v in verses)
        {
            n1.Append(s).Append(v.Number);
            n2.Append(v.LetterCount);
            n3.Append(v.Number).Append(v.LetterCount).Append(v.AbjadValue);
        }

        return (
            BigInteger.Parse(n1.ToString()),
            BigInteger.Parse(n2.ToString()),
            BigInteger.Parse(n3.ToString())
        );
    }
}
