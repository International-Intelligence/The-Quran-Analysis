using TheQuran.Analysis.Core;
using TheQuran.Analysis.Metrics;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Builds the explicit parity-check matrix H over GF(19) for the letter-count
/// constraints of the Quran Code-19 corpus.
///
/// State vector c:  dimension N = 114 × 29 = 3 306
///   c[col(s,li)] = count of letter letters[li] in sura s  (actual, not reduced)
///   column index : col(s, li) = (s - 1) * 29 + li
///
/// Parity-check matrix H:  k rows × N columns  (k = 7 letter-count constraints)
///   H[i, col(s, li)] ∈ {0, 1}  (all coefficients are 1 in these constraints)
///
/// Syndrome:  s_i = (Σ_j  H[i,j] · c[j]) mod 19
///            for a "valid codeword" every s_i = 0
///
/// Additional constraints (verse / word / abjad / constant) are listed
/// separately in AuxConstraints since they operate on different state types.
/// </summary>
public static class GF19LinearCode
{
    public  const int Modulus = 19;
    private const int M       = Modulus;
    private const int S  = 114;
    private static readonly char[] Letters = [.. ArabicNormalizer.Abjad.Keys];
    private static readonly int L          = Letters.Length; // 29
    private static readonly int N          = S * L;          // 3 306

    // -------------------------------------------------------------------------

    /// <summary>Build the parity-check matrix and compute the syndrome for the given text.</summary>
    public static LinearCodeResult Compute(QuranText q, List<SuraMetrics> suras)
    {
        // Column index helper
        int Col(int sura, int li) => (sura - 1) * L + li;

        // Build state vector c (actual counts, not reduced mod 19)
        int[] c = new int[N];
        foreach (var sm in suras)
            for (int li = 0; li < L; li++)
                c[Col(sm.Sura, li)] = sm.LetterTotals.GetValueOrDefault(Letters[li]);

        // Column labels: "s42_ق"
        string[] colLabels = new string[N];
        for (int s = 1; s <= S; s++)
            for (int li = 0; li < L; li++)
                colLabels[Col(s, li)] = $"s{s}_{Letters[li]}";

        int Li(char ch) => Array.IndexOf(Letters, ch);

        // -----------------------------------------------------------------------
        // Define the 7 letter-count constraint rows of H
        // -----------------------------------------------------------------------

        var constraints = new List<GF19Constraint>
        {
            // H row 0 — Q (ق) in Sura 42
            new("Q_s42",
                [(Col(42, Li('ق')), 1)],
                c[Col(42, Li('ق'))]),

            // H row 1 — Q (ق) in Sura 50
            new("Q_s50",
                [(Col(50, Li('ق')), 1)],
                c[Col(50, Li('ق'))]),

            // H row 2 — total letters in Sura 9
            new("s9_lc",
                [.. Enumerable.Range(0, L).Select(li => (Col(9, li), 1))],
                suras.First(sm => sm.Sura == 9).TotalLetters),

            // H row 3 — total letters in Sura 107
            new("s107_lc",
                [.. Enumerable.Range(0, L).Select(li => (Col(107, li), 1))],
                suras.First(sm => sm.Sura == 107).TotalLetters),

            // H row 4 — ع across all 114 suras
            new("ayin_quran",
                [.. Enumerable.Range(1, S).Select(s => (Col(s, Li('ع')), 1))],
                suras.Sum(sm => sm.LetterTotals.GetValueOrDefault('ع'))),

            // H row 5 — ط across all 114 suras
            new("ta_quran",
                [.. Enumerable.Range(1, S).Select(s => (Col(s, Li('ط')), 1))],
                suras.Sum(sm => sm.LetterTotals.GetValueOrDefault('ط'))),

            // H row 6 — ا in 29 initialed suras
            new("alef_init",
                [.. PhysicalFacts.InitialedSuras.Select(s => (Col(s, Li('ا')), 1))],
                PhysicalFacts.InitialedSuras
                    .Sum(s => suras.First(sm => sm.Sura == s).LetterTotals.GetValueOrDefault('ا'))),
        };

        // -----------------------------------------------------------------------
        // Auxiliary constraints (verse-level, word-level, structural, abjad)
        // These cannot be represented in the sura×letter H matrix.
        // -----------------------------------------------------------------------

        var aux = new List<AuxConstraint>
        {
            new("bismillah_lc",   "verse",    "total letters in Sura 1:1",
                q[1][0].LetterCount),

            new("s96_vc",         "verse_cnt","verse count of Sura 96",
                q[96].Count),

            new("s110_wordcount", "word_cnt", "word count of Sura 110",
                q[110].Sum(v => v.WordCount)),

            new("s96_from_end",   "constant", "Sura 96 position from end (114−96+1)",
                114 - 96 + 1),

            new("av_wahid",       "constant", "abjad(واحد)",
                (int)ArabicNormalizer.AbjadValue("واحد")),

            new("av_ashr",        "constant", "abjad(عشر)",
                (int)ArabicNormalizer.AbjadValue("عشر")),

            new("av_sab3a",       "constant", "abjad(سبعة)",
                (int)ArabicNormalizer.AbjadValue("سبعة")),
        };

        // -----------------------------------------------------------------------
        // Compute syndrome vector and rank
        // -----------------------------------------------------------------------

        int[] syndrome   = [.. constraints.Select(con => con.Syndrome)];
        int   rank       = ComputeRank(constraints, N);
        var   coverage   = ComputeCoverage(constraints, N, colLabels, Letters, S, L);

        return new LinearCodeResult(
            N, L, S,
            constraints, aux,
            c, colLabels,
            syndrome, rank,
            coverage,
            syndrome.All(s => s == 0));
    }

    // -----------------------------------------------------------------------
    // Extended constraint discovery — three new types
    // -----------------------------------------------------------------------

    /// <summary>
    /// Discovers all valid (syndrome = 0) constraints of three types beyond the
    /// core 7, building a richer H matrix:
    ///   Type A — missing sura-letter-total rows (suras where Σ letters ÷ 19)
    ///   Type B — abjad-weighted rows (suras where Σ abjad(l)·count ÷ 19, coefficients ∈ GF(19))
    ///   Type C — individual (sura, letter) rows from single-sura divisibility hits
    /// Returns the union of core + extended constraints with updated coverage.
    /// </summary>
    public static ExtendedCodeResult ComputeExtended(
        QuranText q, List<SuraMetrics> suras,
        LinearCodeResult core)
    {
        int Col(int s, int li) => (s - 1) * L + li;

        var extended = new List<GF19Constraint>();

        // ---- Type A: additional sura-total (letter-count) rows ----
        var coreNames = new HashSet<string>(core.Constraints.Select(c => c.Name));
        foreach (var sm in suras)
        {
            string name = $"s{sm.Sura}_lc";
            if (coreNames.Contains(name)) continue;
            if (sm.TotalLetters > 0 && sm.TotalLetters % M == 0)
                extended.Add(new GF19Constraint(name,
                    [.. Enumerable.Range(0, L).Select(li => (Col(sm.Sura, li), 1))],
                    sm.TotalLetters));
        }

        // ---- Type B: abjad-weighted rows (coefficients = abjad(l) mod 19) ----
        foreach (var sm in suras)
        {
            if (sm.TotalAbjad <= 0 || sm.TotalAbjad % M != 0) continue;
            var entries = new List<(int Col, int Coeff)>();
            for (int li = 0; li < L; li++)
            {
                int coeff = ArabicNormalizer.Abjad.GetValueOrDefault(Letters[li]) % M;
                if (coeff != 0)
                    entries.Add((Col(sm.Sura, li), coeff));
            }
            if (entries.Count > 0)
                extended.Add(new GF19Constraint($"s{sm.Sura}_av", entries, sm.TotalAbjad));
        }

        // ---- Type C: individual (sura, letter) constraints ----
        foreach (var sm in suras)
        {
            for (int li = 0; li < L; li++)
            {
                int cnt = sm.LetterTotals.GetValueOrDefault(Letters[li]);
                if (cnt <= 0 || cnt % M != 0) continue;
                string name = $"s{sm.Sura}_{Letters[li]}";
                if (coreNames.Contains(name)) continue;
                extended.Add(new GF19Constraint(name,
                    [(Col(sm.Sura, li), 1)],
                    cnt));
            }
        }

        var all = new List<GF19Constraint>(core.Constraints.Count + extended.Count);
        all.AddRange(core.Constraints);
        all.AddRange(extended);
        int   newRank    = ComputeRank(all, N);
        var   newCoverage = ComputeCoverage(all, N, core.ColumnLabels, Letters, S, L);
        int[] newSyndrome = [.. all.Select(con => con.Syndrome)];

        return new ExtendedCodeResult(
            CoreConstraints:     core.Constraints.Count,
            TypeA_SuraTotal:     extended.Count(c => c.Name.EndsWith("_lc")),
            TypeB_AbjadWeighted: extended.Count(c => c.Name.EndsWith("_av")),
            TypeC_Specific:      extended.Count(c => !c.Name.EndsWith("_lc") && !c.Name.EndsWith("_av")),
            TotalConstraints:    all.Count,
            Rank:                newRank,
            Coverage:            newCoverage,
            AllPass:             newSyndrome.All(s => s == 0),
            ExtendedConstraints: extended);
    }

    // -----------------------------------------------------------------------
    // Column-weight / coverage analysis
    // -----------------------------------------------------------------------

    private static CoverageAnalysis ComputeCoverage(
        List<GF19Constraint> rows, int N,
        string[] colLabels, char[] letters, int S, int L)
    {
        // Column weight = number of constraints that have H[i,j] ≠ 0
        int[] weight = new int[N];
        foreach (var row in rows)
            foreach (var (j, _) in row.NonZeroEntries)
                if (j >= 0 && j < N)
                    weight[j]++;

        // Weight distribution
        int maxW = weight.Max();
        int[] dist = new int[maxW + 1];
        foreach (int w in weight) dist[w]++;

        // Per-letter: average weight across all 114 suras, and number of suras covered ≥ 1
        var perLetter = letters.Select((ch, li) =>
        {
            int[] ws = [.. Enumerable.Range(1, S).Select(s => weight[(s - 1) * L + li])];
            int covered = ws.Count(w => w > 0);
            double avg  = ws.Average();
            return new LetterCoverage(ch, covered, Math.Round(avg, 4), ws.Max());
        }).ToList();

        // Per-sura: total weight across all 29 letters
        var perSura = Enumerable.Range(1, S).Select(s =>
        {
            int[] ws = [.. Enumerable.Range(0, L).Select(li => weight[(s - 1) * L + li])];
            return new SuraCoverage(s, ws.Sum(), ws.Count(w => w > 0), ws.Max());
        }).ToList();

        int uncoveredCols = dist[0];
        double meanWeight = weight.Where(w => w > 0).DefaultIfEmpty().Average();

        return new CoverageAnalysis(dist, uncoveredCols, Math.Round(meanWeight, 4),
            maxW, perLetter, perSura);
    }

    // -----------------------------------------------------------------------
    // Gaussian elimination over GF(19) to compute the rank of H
    // -----------------------------------------------------------------------

    private static int ComputeRank(List<GF19Constraint> rows, int cols)
    {
        // Work with a dense representation of the k×N matrix over GF(19)
        int k    = rows.Count;
        int[][] h = new int[k][];
        for (int i = 0; i < k; i++)
        {
            h[i] = new int[cols];
            foreach (var (j, v) in rows[i].NonZeroEntries)
                h[i][j] = ((v % M) + M) % M;
        }

        int rank   = 0;
        int pivCol = 0;

        for (int row = 0; row < k && pivCol < cols; row++)
        {
            // Find pivot
            int pivRow = -1;
            for (int r = row; r < k; r++)
            {
                if (h[r][pivCol] != 0) { pivRow = r; break; }
            }
            if (pivRow == -1) { pivCol++; row--; continue; }

            // Swap
            (h[row], h[pivRow]) = (h[pivRow], h[row]);

            // Scale row so pivot = 1
            int inv = ModInverse(h[row][pivCol], M);
            for (int j = 0; j < cols; j++)
                h[row][j] = (int)((long)h[row][j] * inv % M);

            // Eliminate column in other rows
            for (int r = 0; r < k; r++)
            {
                if (r == row || h[r][pivCol] == 0) continue;
                int factor = h[r][pivCol];
                for (int j = 0; j < cols; j++)
                    h[r][j] = (int)(((long)h[r][j] - (long)factor * h[row][j] % M + M) % M);
            }

            rank++;
            pivCol++;
        }

        return rank;
    }

    private static int ModInverse(int a, int mod)
    {
        // Extended Euclidean — mod is prime so a^(mod-2) also works
        int g = mod, x = 0, y = 1;
        int ta = a;
        while (ta != 0)
        {
            int q = g / ta;
            (g, ta)   = (ta, g  - q * ta);
            (x, y)    = (y,  x  - q * y);
        }
        return ((x % mod) + mod) % mod;
    }
}

// ---------------------------------------------------------------------------
// Result types
// ---------------------------------------------------------------------------

/// <summary>One row of the parity-check matrix H over GF(19).</summary>
public record GF19Constraint(
    string Name,
    List<(int Col, int Coeff)> NonZeroEntries,
    long RawValue)
{
    public int  Syndrome => (int)(((RawValue % GF19LinearCode.Modulus) + GF19LinearCode.Modulus) % GF19LinearCode.Modulus);
    public bool Passes   => Syndrome == 0;
}

/// <summary>A constraint that cannot be encoded in the sura×letter H matrix.</summary>
public record AuxConstraint(
    string Name, string Type, string Description, long RawValue)
{
    public int  Syndrome => (int)(((RawValue % GF19LinearCode.Modulus) + GF19LinearCode.Modulus) % GF19LinearCode.Modulus);
    public bool Passes   => Syndrome == 0;
}

/// <summary>Per-letter coverage summary (how many suras and with what depth).</summary>
public record LetterCoverage(char Letter, int SurasCovered, double AvgWeight, int MaxWeight);

/// <summary>Per-sura coverage summary.</summary>
public record SuraCoverage(int Sura, int TotalWeight, int LettersCovered, int MaxWeight);

/// <summary>Column-weight analysis of the parity-check matrix H.</summary>
public record CoverageAnalysis(
    int[]               WeightDistribution,  // dist[w] = number of columns with weight w
    int                 UncoveredColumns,     // columns with weight 0
    double              MeanWeightNonZero,
    int                 MaxWeight,
    List<LetterCoverage> PerLetter,
    List<SuraCoverage>   PerSura);

/// <summary>Result of extended constraint discovery and the improved code.</summary>
public record ExtendedCodeResult(
    int CoreConstraints,
    int TypeA_SuraTotal,
    int TypeB_AbjadWeighted,
    int TypeC_Specific,
    int TotalConstraints,
    int Rank,
    CoverageAnalysis Coverage,
    bool AllPass,
    List<GF19Constraint> ExtendedConstraints);

/// <summary>Full result of GF(19) linear code analysis.</summary>
public record LinearCodeResult(
    int N,                               // state-vector dimension (3 306)
    int L,                               // letters per sura (29)
    int S,                               // sura count (114)
    List<GF19Constraint>  Constraints,   // rows of H
    List<AuxConstraint>   AuxConstraints,
    int[]  StateVector,                  // c — actual letter counts
    string[] ColumnLabels,               // "s42_ق" etc.
    int[]  SyndromeVector,               // H·c mod 19
    int    Rank,                         // rank of H over GF(19)
    CoverageAnalysis Coverage,
    bool   AllPass);
