using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>14-constraint syndrome and avalanche analysis.</summary>
public static class HashEngine
{
    private const int Modulus = 19;

    private static readonly int[] InitialedSuras = PhysicalFacts.InitialedSuras;

    /// <summary>Compute the 14 manuscript-independent syndrome values.</summary>
    public static Dictionary<string, (int Value, int Remainder, bool Passes)>
        ComputeSyndrome(QuranText q)
    {
        var m = new Dictionary<string, int>
        {
            ["bismillah_lc"]   = BookRules.LetterCount(q[1][0].Text),
            ["s110_wordcount"] = q[110].Sum(v => v.WordCount),
            ["s96_from_end"]   = 114 - 96 + 1,
            ["s96_vc"]         = q[96].Count,
            ["Q_s42"]          = PhysicalFacts.LetterFreqInSura(q, 42, 'ق'),
            ["Q_s50"]          = PhysicalFacts.LetterFreqInSura(q, 50, 'ق'),
            ["s9_lc"]          = q[9].Sum(v => BookRules.LetterCount(v.Text)),
            ["s107_lc"]        = q[107].Sum(v => BookRules.LetterCount(v.Text)),
            ["ayin_quran"]     = PhysicalFacts.LetterFreqAll(q, 'ع'),
            ["ta_quran"]       = PhysicalFacts.LetterFreqAll(q, 'ط'),
            ["alef_init"]      = PhysicalFacts.LetterFreqInSuras(q, InitialedSuras, 'ا'),
            ["av_wahid"]       = (int)BookRules.Jummal("واحد"),
            ["av_ashr"]        = (int)BookRules.Jummal("عشر"),
            ["av_sab3a"]       = (int)BookRules.Jummal("سبعة"),
        };

        return m.ToDictionary(
            kv => kv.Key,
            kv => (kv.Value, kv.Value % Modulus, kv.Value % Modulus == 0));
    }

    /// <summary>
    /// Replace one letter at position <paramref name="letterIndex"/> in a verse
    /// and measure how many syndrome components change their residue.
    /// </summary>
    public static AvalancheResult TestAvalanche(
        QuranText q, int sura, int verseIndex, int letterIndex, char replacement)
    {
        var original = ComputeSyndrome(q);
        var modified = BuildModifiedQuran(q, sura, verseIndex, letterIndex, replacement);
        var updated  = ComputeSyndrome(modified);

        var changed = original
            .Where(kv => kv.Value.Remainder != updated[kv.Key].Remainder)
            .Select(kv => new SyndromeChange(kv.Key, kv.Value.Remainder, updated[kv.Key].Remainder))
            .ToList();

        return new AvalancheResult(
            q[sura][verseIndex].Letters[letterIndex],
            replacement,
            changed.Count,
            changed);
    }

    private static QuranText BuildModifiedQuran(
        QuranText q, int sura, int verseIndex, int letterIndex, char replacement)
    {
        var suras = new Dictionary<int, List<Verse>>();
        foreach (int s in Enumerable.Range(1, 114))
        {
            var verses = new List<Verse>();
            for (int i = 0; i < q[s].Count; i++)
            {
                var original = q[s][i];
                if (s == sura && i == verseIndex)
                {
                    var letters = original.Letters.ToList();
                    if (letterIndex < letters.Count)
                        letters[letterIndex] = replacement;
                    string newText = RebuildText(original.Text, letters);
                    verses.Add(new Verse(s, original.Number, newText));
                }
                else
                {
                    verses.Add(original);
                }
            }
            suras[s] = verses;
        }
        return new QuranText(suras);
    }

    private static string RebuildText(string originalText, List<char> newLetters)
    {
        // Replace Arabic letters in original text with letters from the new list in order
        var sb      = new System.Text.StringBuilder(originalText.Length);
        int idx     = 0;
        foreach (char ch in originalText)
        {
            if (ArabicNormalizer.IsArabicLetter(ch) && idx < newLetters.Count)
                sb.Append(newLetters[idx++]);
            else
                sb.Append(ch);
        }
        return sb.ToString();
    }

    // -------------------------------------------------------------------------
    // Coverage matrix
    // -------------------------------------------------------------------------

    /// <summary>
    /// For every letter position in the corpus, count how many of the 9 text-dependent
    /// core syndrome constraints include it in their measurement window.
    /// The 5 remaining constraints (h3 = structural constant, h12–h14 = abjad constants,
    /// h4 = verse-count constant) impose no measurement window over individual letters.
    /// </summary>
    public static CoreCoverageMatrix ComputeCoreCoverageMatrix(QuranText q)
    {
        var initSuras = new HashSet<int>(InitialedSuras);
        const int W = 9;

        string[] names = [
            "h1_bismillah_lc",
            "h2_s110_wc",
            "h5_Q_s42",
            "h6_Q_s50",
            "h7_s9_lc",
            "h8_s107_lc",
            "h9_ayin_quran",
            "h10_ta_quran",
            "h11_alef_init",
        ];
        string[] descs = [
            "letter-count: Sura 1:1 (Bismillah)",
            "word-count: Sura 110",
            "letter-freq: ق in Sura 42",
            "letter-freq: ق in Sura 50",
            "letter-count: Sura 9",
            "letter-count: Sura 107",
            "letter-freq: ع in all 114 suras",
            "letter-freq: ط in all 114 suras",
            "letter-freq: ا in 29 initialed suras",
        ];

        int[] windowCounts = new int[W];
        int[] hist         = new int[W + 1]; // hist[d] = letter positions with depth d

        int[] sTot    = new int[115];
        int[] sCov    = new int[115];
        int[] sMaxD   = new int[115];
        long[] sDSum  = new long[115];

        char[] allLetters = [.. ArabicNormalizer.Abjad.Keys];
        int nL = allLetters.Length;
        var letterIdx = new Dictionary<char, int>();
        for (int i = 0; i < nL; i++) letterIdx[allLetters[i]] = i;

        int[] ltTot   = new int[nL];
        int[] ltCov   = new int[nL];
        int[] ltMaxD  = new int[nL];
        var   ltNames = Enumerable.Range(0, nL).Select(_ => new HashSet<string>()).ToArray();

        int total = 0;

        foreach (int sura in q.SuraNumbers)
        {
            for (int vi = 0; vi < q[sura].Count; vi++)
            {
                foreach (char ch in q[sura][vi].Letters)
                {
                    total++;

                    bool w0 = sura == 1 && vi == 0;
                    bool w1 = sura == 110;
                    bool w2 = sura == 42 && ch == 'ق';
                    bool w3 = sura == 50 && ch == 'ق';
                    bool w4 = sura == 9;
                    bool w5 = sura == 107;
                    bool w6 = ch == 'ع';
                    bool w7 = ch == 'ط';
                    bool w8 = ch == 'ا' && initSuras.Contains(sura);

                    bool[] cov = [w0, w1, w2, w3, w4, w5, w6, w7, w8];
                    int depth = 0;
                    for (int i = 0; i < W; i++)
                    {
                        if (!cov[i]) continue;
                        depth++;
                        windowCounts[i]++;
                        if (letterIdx.TryGetValue(ch, out int li))
                            ltNames[li].Add(names[i]);
                    }

                    hist[depth]++;
                    sTot[sura]++;
                    if (depth > 0) sCov[sura]++;
                    if (depth > sMaxD[sura]) sMaxD[sura] = depth;
                    sDSum[sura] += depth;

                    if (letterIdx.TryGetValue(ch, out int lIdx))
                    {
                        ltTot[lIdx]++;
                        if (depth > 0) ltCov[lIdx]++;
                        if (depth > ltMaxD[lIdx]) ltMaxD[lIdx] = depth;
                    }
                }
            }
        }

        long dSumAll = 0;
        for (int d = 0; d < hist.Length; d++) dSumAll += (long)d * hist[d];
        int maxDepth = 0;
        for (int d = hist.Length - 1; d >= 0; d--) { if (hist[d] > 0) { maxDepth = d; break; } }
        int  uncovered  = hist[0];
        int  covered    = total - uncovered;
        double meanAll  = total   > 0 ? Math.Round((double)dSumAll / total,   4) : 0;
        double meanCov  = covered > 0 ? Math.Round((double)dSumAll / covered, 4) : 0;

        var windows = names.Select((n, i) =>
            new CoreCoverageWindow(n, descs[i], windowCounts[i])).ToList();

        var perSura = q.SuraNumbers.Select(s => new CoreSuraCoverage(
            s, sTot[s], sCov[s], sMaxD[s],
            sTot[s] > 0 ? Math.Round((double)sDSum[s] / sTot[s], 4) : 0)).ToList();

        var perLetterType = allLetters
            .Select((ch, li) => new CoreLetterCoverage(
                ch, ltTot[li], ltCov[li], ltMaxD[li],
                [.. ltNames[li].Order()]))
            .Where(lc => lc.TotalOccurrences > 0)
            .ToList();

        return new CoreCoverageMatrix(
            windows, total, uncovered, maxDepth,
            meanAll, meanCov, hist, perSura, perLetterType);
    }
}

/// <summary>Result of an avalanche test.</summary>
public record AvalancheResult(
    char OriginalLetter,
    char ReplacementLetter,
    int  ConstraintsAffected,
    List<SyndromeChange> Changes
);

/// <summary>A syndrome component whose residue changed.</summary>
public record SyndromeChange(string Constraint, int OldRemainder, int NewRemainder);

/// <summary>One text-dependent measurement window of the 14 core syndrome constraints.</summary>
public record CoreCoverageWindow(string Name, string Description, int LettersCovered);

/// <summary>Coverage depth for a single sura — how many of its letter positions are touched and at what depth.</summary>
public record CoreSuraCoverage(int Sura, int TotalLetters, int CoveredLetters, int MaxDepth, double MeanDepth);

/// <summary>Coverage summary for one Arabic letter type across the corpus.</summary>
public record CoreLetterCoverage(
    char Letter, int TotalOccurrences, int CoveredOccurrences, int MaxDepth,
    List<string> ConstraintNames);

/// <summary>Full coverage matrix: for each of the corpus's letter positions, how many core
/// syndrome constraints include it in their measurement window.</summary>
public record CoreCoverageMatrix(
    List<CoreCoverageWindow> Windows,
    int   TotalLetters,
    int   UncoveredLetters,
    int   MaxDepth,
    double MeanDepthAll,
    double MeanDepthCovered,
    int[] DepthHistogram,
    List<CoreSuraCoverage>   PerSura,
    List<CoreLetterCoverage> PerLetterType);
