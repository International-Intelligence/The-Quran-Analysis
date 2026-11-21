namespace TheQuran.Analysis.Core;

/// <summary>A single Quran verse with lazy-computed metrics.</summary>
public sealed class Verse
{
    private int? _lc;
    private long? _av;
    private List<char>? _letters;
    private List<string>? _words;

    public Verse(int sura, int number, string text)
    {
        Sura   = sura;
        Number = number;
        Text   = text;
    }

    public int    Sura   { get; }
    public int    Number { get; }
    public string Text   { get; }

    public int          LetterCount => _lc      ??= ArabicNormalizer.LetterCount(Text);
    public long         AbjadValue  => _av      ??= ArabicNormalizer.AbjadValue(Text);
    public List<char>   Letters     => _letters ??= ArabicNormalizer.ArabicLetters(Text);
    public List<string> Words       => _words   ??= ArabicNormalizer.WordTokens(Text);
    public int          WordCount   => Words.Count;
}

/// <summary>Complete Quran loaded into memory.</summary>
public sealed class QuranText
{
    private readonly Dictionary<int, List<Verse>> _suras;

    public QuranText(Dictionary<int, List<Verse>> suras) => _suras = suras;

    public List<Verse>       this[int sura]    => _suras[sura];
    public int               SuraCount         => _suras.Count;
    public IEnumerable<int>  SuraNumbers       => Enumerable.Range(1, 114);
    public IEnumerable<Verse> AllVerses         => SuraNumbers.SelectMany(s => _suras[s]);
    public int               TotalVerseCount   => _suras.Values.Sum(v => v.Count);

    /// <summary>Numbered verses only (excludes unnumbered Bismillahs, i.e. verse 0).</summary>
    public IEnumerable<Verse> NumberedVerses    => AllVerses.Where(v => v.Number > 0);

    /// <summary>Count of numbered verses only (excludes verse-0 Bismillahs).</summary>
    public int               NumberedVerseCount => AllVerses.Count(v => v.Number > 0);

    /// <summary>Count of numbered verses in a specific sura.</summary>
    public int               NumberedCount(int sura) => _suras[sura].Count(v => v.Number > 0);

    public int               TotalLetters      => AllVerses.Sum(v => v.LetterCount);
    public long              TotalAbjad        => AllVerses.Sum(v => v.AbjadValue);

    /// <summary>
    /// Returns a new QuranText with the specified (sura, verse-number) pairs removed.
    /// Verse numbers are 1-based as they appear in the text.
    /// </summary>
    public QuranText Without(params (int Sura, int VerseNumber)[] exclusions)
    {
        var excSet = new HashSet<(int, int)>(exclusions);
        var filtered = new Dictionary<int, List<Verse>>();
        foreach (var (s, verses) in _suras)
            filtered[s] = [.. verses.Where(v => !excSet.Contains((v.Sura, v.Number)))];
        return new QuranText(filtered);
    }
}
