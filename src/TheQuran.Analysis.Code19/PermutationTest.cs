using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Permutation test for the muqattaʿāt claims.
/// <para>
/// The question a scientist asks is not "is this number divisible by 19?" but "would a text
/// built the same way produce as many per-sura totals divisible by 19?" The null model therefore has to change
/// something that <i>can</i> vary the counts.
/// </para>
/// <para>
/// Shuffling a sura's letters cannot do that: a multiset has the same counts however it is
/// ordered. The test that does work is a <b>letter-substitution</b> null: replace every letter
/// with another drawn from the corpus's own frequency distribution, keeping the sura lengths.
/// That preserves the language's overall letter statistics while destroying any deliberate
/// placement, and it genuinely varies the per-sura counts.
/// </para>
/// </summary>
public static class PermutationTest
{
    /// <summary>The initial sets, as published: sura numbers and the letters each opens with.</summary>
    public static readonly (string Name, int[] Suras, char[] Letters)[] Sets =
    [
        ("ALM",   [2, 3, 29, 30, 31, 32],       ['ا', 'ل', 'م']),
        ("ALR",   [10, 11, 12, 14, 15],         ['ا', 'ل', 'ر']),
        ("ALMR",  [13],                          ['ا', 'ل', 'م', 'ر']),
        ("ALMSS", [7],                           ['ا', 'ل', 'م', 'ص']),
        ("KHYAS", [19],                          ['ك', 'ه', 'ي', 'ع', 'ص']),
        ("THSM",  [19, 20, 26, 27, 28],          ['ط', 'ه', 'س', 'م']),
        ("HM",    [40, 41, 42, 43, 44, 45, 46],  ['ح', 'م']),
        ("Q42",   [42],                          ['ق']),
        ("Q50",   [50],                          ['ق']),
        ("S",     [7, 19, 38],                   ['ص']),
        ("ASQ",   [42],                          ['ع', 'س', 'ق']),
    ];

    /// <summary>Result of a permutation run for one set.</summary>
    public record SetResult(
        string Name,
        int Observed,
        int Total,
        double ShuffledMean,
        double PValue)
    {
        /// <summary>True when the real text beats 95% of the null runs.</summary>
        public bool Significant => PValue < 0.05;
    }

    /// <summary>
    /// Aggregate result across every set. <see cref="ObservedTotal"/> and <see cref="NullMean"/> count one
    /// per-sura total divisible by 19 for each sura listed in a set (a sura listed in two sets counts twice).
    /// Combined totals over several suras are not tested.
    /// </summary>
    public record Report(
        int Runs,
        IReadOnlyList<SetResult> Sets,
        int ObservedTotal,
        double NullMean,
        double PValue)
    {
        public bool Significant => PValue < 0.05;
    }

    /// <summary>
    /// Run a letter-substitution null test. Each run replaces every letter of every counted
    /// sura with one drawn from the corpus-wide frequency distribution, keeping the sura's
    /// length, then recounts every set. Letters are read with <paramref name="reader"/>; the
    /// corpus distribution is drawn over the same reader's letters.
    /// </summary>
    public static Report Run(QuranText q, int runs = 10_000, int seed = 19, LetterReaders reader = LetterReaders.Default)
    {
        Func<Verse, IEnumerable<char>> lettersOf = reader == LetterReaders.Book
            ? BookVerseLetters
            : v => v.Letters;

        // The letters counted, including verse 0, because that is what the facts measure
        // (Khalifa counted the Bismillah too: his A.S.Q. total of 209 requires it).
        var suraLetters = new Dictionary<int, char[]>();
        foreach (var s in Sets.SelectMany(x => x.Suras).Distinct())
            suraLetters[s] = q[s].SelectMany(lettersOf).ToArray();

        int observed = Sets.Sum(set => CountDivisible(set, suraLetters));

        // Corpus-wide letter distribution, used to draw replacement letters.
        var corpus = q.AllVerses.SelectMany(lettersOf).ToArray();
        var alphabet = corpus.Distinct().ToArray();
        var weights = alphabet.Select(c => corpus.Count(x => x == c)).ToArray();

        var rng = new Random(seed);
        var nullTotals = new int[runs];

        for (int i = 0; i < runs; i++)
        {
            var replaced = new Dictionary<int, char[]>();
            foreach (var (sura, letters) in suraLetters)
            {
                var arr = new char[letters.Length];
                for (int k = 0; k < arr.Length; k++)
                    arr[k] = Sample(alphabet, weights, corpus.Length, rng);
                replaced[sura] = arr;
            }
            nullTotals[i] = Sets.Sum(set => CountDivisible(set, replaced));
        }

        double mean = nullTotals.Average();
        int atLeastObserved = nullTotals.Count(t => t >= observed);
        double p = (atLeastObserved + 1.0) / (runs + 1.0);

        var setResults = Sets.Select(set =>
        {
            int obs = CountDivisible(set, suraLetters);
            double expected = set.Suras.Length / 19.0;
            double pSet = BinomialAtLeast(obs, set.Suras.Length, 1.0 / 19.0);
            return new SetResult(set.Name, obs, set.Suras.Length, expected, pSet);
        }).ToList();

        return new Report(runs, setResults, observed, mean, p);
    }

    /// <summary>
    /// The letters of a verse under the book method: the carrier of a hamza counts and the hamza never does, and
    /// ى is counted as ي, as the book method counts the letter ي.
    /// </summary>
    private static IEnumerable<char> BookVerseLetters(Verse verse) =>
        BookRules.BookLetters(verse.Text).Select(c => c == 'ى' ? 'ي' : c);

    private static char Sample(char[] alphabet, int[] weights, int total, Random rng)
    {
        int r = rng.Next(total);
        int acc = 0;
        for (int i = 0; i < alphabet.Length; i++)
        {
            acc += weights[i];
            if (r < acc) return alphabet[i];
        }
        return alphabet[^1];
    }

    private static int CountDivisible(
        (string Name, int[] Suras, char[] Letters) set,
        Dictionary<int, char[]> letters)
    {
        int n = 0;
        foreach (var sura in set.Suras)
        {
            int total = 0;
            foreach (var c in letters[sura])
                if (Array.IndexOf(set.Letters, c) >= 0) total++;
            if (total % 19 == 0) n++;
        }
        return n;
    }

    /// <summary>
    /// P(X ≥ k) for X ~ Binomial(n, p), summed directly. n is the number of suras in one set (at most 7 here), so the
    /// exact sum is cheap and avoids a normal approximation at the tails.
    /// </summary>
    private static double BinomialAtLeast(int k, int n, double p)
    {
        double total = 0;
        for (int i = k; i <= n; i++)
            total += Binomial(i, n, p);
        return Math.Min(1.0, total);
    }

    private static double Binomial(int k, int n, double p)
    {
        double logCoeff = LogFactorial(n) - LogFactorial(k) - LogFactorial(n - k);
        return Math.Exp(logCoeff + k * Math.Log(p) + (n - k) * Math.Log(1 - p));
    }

    private static readonly Dictionary<int, double> FactorialCache = [];

    private static double LogFactorial(int n)
    {
        if (FactorialCache.TryGetValue(n, out var cached)) return cached;
        double v = 0;
        for (int i = 2; i <= n; i++) v += Math.Log(i);
        FactorialCache[n] = v;
        return v;
    }
}

