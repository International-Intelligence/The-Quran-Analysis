using System.Globalization;
using System.Text;

namespace TheQuran.Analysis.Core;

/// <summary>Strips diacritics, normalises alef variants, and computes letter/word/abjad metrics.</summary>
public static class ArabicNormalizer
{
    private static readonly Dictionary<char, char> AlefMap = new()
    {
        { 'أ', 'ا' }, { 'إ', 'ا' }, { 'آ', 'ا' }, { 'ٱ', 'ا' },
        { 'ؤ', 'و' },
        { 'ئ', 'ي' }, { 'ى', 'ا' }, // alef maksura → alef (represents /a:/ in Quranic Uthmanic script, NOT /i:/)
        { 'ة', 'ت' }, // ta marbuta → teh (same abjad value 400)
        { 'ۥ', 'و' }, // Arabic Small Waw (U+06E5, Lm) — Uthmanic script → waw
        { 'ۦ', 'ي' }, // Arabic Small Yeh (U+06E6, Lm) — Uthmanic script → ya
    };

    /// <summary>
    /// Full abjad table — single source of truth for valid Arabic letters.
    /// ء (hamza, U+0621) carries value 1, same as alef.
    /// ة (ta marbuta) is handled via AlefMap → ت (same value 400).
    /// </summary>
    public static readonly Dictionary<char, int> Abjad = new()
    {
        {'ء',1},
        {'ا',1},  {'ب',2},  {'ج',3},  {'د',4},  {'ه',5},
        {'و',6},  {'ز',7},  {'ح',8},  {'ط',9},  {'ي',10},
        {'ك',20}, {'ل',30}, {'م',40}, {'ن',50}, {'س',60},
        {'ع',70}, {'ف',80}, {'ص',90}, {'ق',100},{'ر',200},
        {'ش',300},{'ت',400},{'ث',500},{'خ',600},{'ذ',700},
        {'ض',800},{'ظ',900},{'غ',1000},
    };

    // Every Arabic diacritic is Unicode category NonSpacingMark.
    // The tatweel (ـ, U+0640) is the one exception: category ModifierLetter.
    private static bool IsDiacritic(char c) =>
        char.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark ||
        c == 'ـ';

    /// <summary>Returns true if <paramref name="c"/> is a valid Arabic letter.
    /// The Abjad table is the single source of truth.</summary>
    public static bool IsArabicLetter(char c) => Abjad.ContainsKey(c);

    /// <summary>
    /// The Uthmanic rasm writes the hamza of شيء (thing) as ى followed by ء (شَىءٍ). Alef maksura
    /// otherwise folds to alef, which would turn the word into شاء (the verb "to will"). Before a
    /// hamza the letter is ي, so this pre-pass restores it. quran_simple.txt contains no ى before ء,
    /// so the simple text is unaffected.
    /// </summary>
    private static string FoldMaksuraBeforeHamza(string text) =>
        text.Contains("ىء", StringComparison.Ordinal)
            ? text.Replace("ىء", "يء", StringComparison.Ordinal)
            : text;

    /// <summary>Returns the normalised Arabic letters in <paramref name="text"/>.</summary>
    public static List<char> ArabicLetters(string text)
    {
        text = FoldMaksuraBeforeHamza(text);
        var result = new List<char>();
        foreach (char ch in text)
        {
            if (IsDiacritic(ch)) continue;
            char c = AlefMap.GetValueOrDefault(ch, ch);
            if (IsArabicLetter(c)) result.Add(c);
        }
        return result;
    }

    /// <summary>Count of Arabic letters in <paramref name="text"/>.</summary>
    public static int LetterCount(string text) => ArabicLetters(text).Count;

    /// <summary>Abjad (gematrical) value of <paramref name="text"/>.</summary>
    public static long AbjadValue(string text)
        => ArabicLetters(text).Sum(c => Abjad.GetValueOrDefault(c, 0));

    /// <summary>
    /// Strip diacritics and unify alef variants; keep all other characters.
    /// <para>
    /// Pass <paramref name="foldTaMarbuta"/> false to keep ة distinct from ت. Spelling-sensitive
    /// rules (such as the صلاة count) need that distinction, because the default folds it.
    /// </para>
    /// </summary>
    public static string NormalizeText(string text, bool foldTaMarbuta = true)
    {
        text = FoldMaksuraBeforeHamza(text);
        var sb = new StringBuilder(text.Length);
        foreach (char ch in text)
        {
            if (IsDiacritic(ch)) continue;
            if (!foldTaMarbuta && ch == 'ة')
            {
                sb.Append(ch);
                continue;
            }
            sb.Append(AlefMap.GetValueOrDefault(ch, ch));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Split normalised text into Arabic-only word tokens. With <paramref name="foldTaMarbuta"/>
    /// false, ة is kept as a letter of the token (see <see cref="NormalizeText"/>).
    /// </summary>
    public static List<string> WordTokens(string text, bool foldTaMarbuta = true)
    {
        var norm = NormalizeText(text, foldTaMarbuta);
        var tokens = new List<string>();
        foreach (var raw in norm.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var word = new StringBuilder();
            foreach (char c in raw)
                if (IsArabicLetter(c) || (!foldTaMarbuta && c == 'ة')) word.Append(c);
            if (word.Length > 0) tokens.Add(word.ToString());
        }
        return tokens;
    }

    /// <summary>Word count of <paramref name="text"/>.</summary>
    public static int WordCount(string text) => WordTokens(text).Count;
}
