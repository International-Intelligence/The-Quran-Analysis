using System.Text.RegularExpressions;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// The counting primitives of the book method (documents/analysis/method-for-chapter.md, "The method of the book").
/// <para>
/// Normalisation is explicit to the book and is not <see cref="ArabicNormalizer"/>: diacritics and tatweel are
/// removed, أ إ آ ٱ are read as ا, and every other letter is itself. So ة is not ه or ت, and ى is not ا.
/// ى is counted together with ي when the letter ي is counted. The initial of sura 68 is one ن.
/// </para>
/// <para>
/// The hamza carrier rule (.ai/plans/hamza-carrier-rule.md): the hamza is a sound mark and the carrier counts, the
/// hamza itself never. ؤ counts as wāw (6), ئ as yāʾ (10, counted with ي and ى), and ء is not a letter (0). The
/// rule applies to every letter total, letter count and letter value. Word identification still reads words as
/// written, so a token keeps ؤ, ئ and ء where the text writes them.
/// </para>
/// <para>
/// The word rule: a word is counted in its singular, with an optional attached particle (و ف ب ك ل), the article
/// and the accusative alif. Pronoun suffixes, duals, plurals and other words sharing the letters are not counted.
/// The name of God counts every form containing it. Forms of a named written token (وما, ومن, وان, وهو, انزل) are
/// counted as that exact token.
/// </para>
/// <para>
/// The stems below are the regular expressions of <c>documents/analysis/method-check.py</c>, so that the engine and
/// the script count the same tokens.
/// </para>
/// </summary>
public static class BookRules
{
    /// <summary>Letters of the Arabic block that count as letters (ء through ي, including ة and ى).</summary>
    private static readonly Regex LetterOnly = new("[^ء-ي]", RegexOptions.Compiled);

    /// <summary>Diacritics and tatweel: the same set method-check.py removes.</summary>
    private static readonly Regex Diacritics = new("[ً-ٰٟۖ-ۭـ]", RegexOptions.Compiled);

    private static readonly string Affixes = "^[وف]?(?:ب|ك|ل|ال|بال|كال|لل)?(?:";

    private static readonly Regex IsmForm = new(Affixes + "اسم)ا?$", RegexOptions.Compiled);
    private static readonly Regex GodForm = new(Affixes + "الله)ا?$", RegexOptions.Compiled);
    private static readonly Regex RahmanForm = new(Affixes + "رحمن)ا?$", RegexOptions.Compiled);
    private static readonly Regex RaheemForm = new(Affixes + "رحيم)ا?$", RegexOptions.Compiled);
    private static readonly Regex SalatForm = new(Affixes + "صلاة)ا?$", RegexOptions.Compiled);
    private static readonly Regex YawmForm = new(Affixes + "يوم)ا?$", RegexOptions.Compiled);
    private static readonly Regex AyyamForm = new(Affixes + "ايام)ا?$", RegexOptions.Compiled);
    private static readonly Regex ShahrForm = new(Affixes + "شهر)ا?$", RegexOptions.Compiled);
    private static readonly Regex ShayForm = new(Affixes + "شي[ءئ])ا?$", RegexOptions.Compiled);
    private static readonly Regex QulForm = new(Affixes + "قل)ا?$", RegexOptions.Compiled);
    private static readonly Regex QaluForm = new(Affixes + "قالوا)ا?$", RegexOptions.Compiled);

    /// <summary>Forms of the name of God that the pattern does not reach: the bare لله and the oath and interrogative forms.</summary>
    private static readonly HashSet<string> GodExtras =
        ["لله", "ولله", "فلله", "تالله", "وتالله", "ابالله", "اللهم"];

    /// <summary>Forms of اسم that the pattern does not reach: بسم, the Bismillah form with the alif elided.</summary>
    private static readonly HashSet<string> IsmExtras = ["بسم"];

    /// <summary>The verb رحمنا ("He has mercy on us") matches the pattern through its accusative alif; it is not الرحمن.</summary>
    private static readonly HashSet<string> RahmanExcluded = ["رحمنا"];

    /// <summary>
    /// Book normalisation of a text: diacritics removed, أ إ آ ٱ read as ا, all other letters kept as written.
    /// The ىء → يء step mirrors method-check.py; it changes nothing in quran_simple.txt, which has no ى before ء.
    /// </summary>
    public static string Normalise(string text)
    {
        var s = Diacritics.Replace(text, string.Empty);
        return s.Replace("ىء", "يء", StringComparison.Ordinal)
                .Replace('أ', 'ا').Replace('إ', 'ا').Replace('آ', 'ا').Replace('ٱ', 'ا');
    }

    /// <summary>The book's word tokens of a verse: normalised, split on spaces, letters only. Hamza signs stay as written.</summary>
    public static IReadOnlyList<string> Words(string verseText)
    {
        var tokens = new List<string>();
        foreach (var raw in Normalise(verseText).Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var word = LetterOnly.Replace(raw, string.Empty);
            if (word.Length > 0) tokens.Add(word);
        }
        return tokens;
    }

    /// <summary>
    /// The letters of a verse under the carrier rule: ؤ is wāw (و), ئ is yāʾ (ي), and ء is not a letter and is
    /// dropped. ى and ة are letters of their own.
    /// </summary>
    public static IEnumerable<char> BookLetters(string verseText)
    {
        foreach (var c in Normalise(verseText))
        {
            switch (c)
            {
                case 'ء': break;
                case 'ؤ': yield return 'و'; break;
                case 'ئ': yield return 'ي'; break;
                default:
                    if (c is >= 'ء' and <= 'ي') yield return c;
                    break;
            }
        }
    }

    /// <summary>Letters of a verse under the carrier rule. ء is not a letter; ؤ and ئ count as و and ي.</summary>
    public static int LetterCount(string verseText) => BookLetters(verseText).Count();

    /// <summary>
    /// Occurrences of <paramref name="letter"/> in a verse under the carrier rule. The letter ي also counts ى, as the
    /// method states, and ئ (counted as yāʾ). ؤ is counted as و. The hamza itself is never counted.
    /// </summary>
    public static int CountLetter(string verseText, char letter)
    {
        var letters = BookLetters(verseText);
        return letter == 'ي'
            ? letters.Count(c => c is 'ي' or 'ى')
            : letters.Count(c => c == letter);
    }

    /// <summary>Occurrences of <paramref name="letter"/> in the given suras, all verses of the version.</summary>
    public static int LetterFreqInSuras(QuranText q, IEnumerable<int> suras, char letter) =>
        suras.Sum(s => q[s].Sum(v => CountLetter(v.Text, letter)));

    /// <summary>Occurrences of <paramref name="letter"/> in one sura, all verses of the version.</summary>
    public static int LetterFreqInSura(QuranText q, int sura, char letter) =>
        LetterFreqInSuras(q, [sura], letter);

    /// <summary>Every word token of the version, with the verse it occurs in.</summary>
    public static IEnumerable<(Verse Verse, string Word)> WordsWithVerse(QuranText q) =>
        q.AllVerses.SelectMany(v => Words(v.Text).Select(w => (v, w)));

    /// <summary>Exact count of a written token after book normalisation (for وما, ومن, وان, وهو, انزل and similar).</summary>
    public static int ExactForm(QuranText q, string form)
    {
        var target = Normalise(form);
        return WordsWithVerse(q).Count(x => x.Word == target);
    }

    /// <summary>True for a token of اسم (name) under the word rule.</summary>
    public static bool IsIsm(string token) => IsmForm.IsMatch(token) || IsmExtras.Contains(token);

    /// <summary>True for a token of الله (God) under the word rule, including the oath forms and اللهم.</summary>
    public static bool IsGod(string token) => GodForm.IsMatch(token) || GodExtras.Contains(token);

    /// <summary>True for a token of الرحمن (the Merciful) under the word rule.</summary>
    public static bool IsRahman(string token) => !RahmanExcluded.Contains(token) && RahmanForm.IsMatch(token);

    /// <summary>True for a token of الرحيم (the Compassionate) under the word rule.</summary>
    public static bool IsRaheem(string token) => RaheemForm.IsMatch(token);

    /// <summary>True for a token of صلاة (prayer) under the word rule.</summary>
    public static bool IsSalat(string token) => SalatForm.IsMatch(token);

    /// <summary>True for a token of يوم (day) under the word rule.</summary>
    public static bool IsYawm(string token) => YawmForm.IsMatch(token);

    /// <summary>True for a token of أيام (days, plural) under the word rule.</summary>
    public static bool IsAyyam(string token) => AyyamForm.IsMatch(token);

    /// <summary>True for a token of شهر (month) under the word rule.</summary>
    public static bool IsShahr(string token) => ShahrForm.IsMatch(token);

    /// <summary>True for a token of شيء (thing) under the word rule.</summary>
    public static bool IsShay(string token) => ShayForm.IsMatch(token);

    /// <summary>True for a token of قل (say) under the word rule.</summary>
    public static bool IsQul(string token) => QulForm.IsMatch(token);

    /// <summary>True for a token of قالوا (they said) under the word rule.</summary>
    public static bool IsQalu(string token) => QaluForm.IsMatch(token);

    /// <summary>
    /// ḥisāb al-jummal (abjad numerals) of a word under the carrier rule: the standard 28-letter table, with
    /// ؤ = 6 (wāw), ئ = 10 (yāʾ), ء = 0 (not a letter), ى = 10 (yāʾ) and ة = 400. The word is normalised first.
    /// </summary>
    public static long Jummal(string word)
    {
        long total = 0;
        foreach (var c in Normalise(word))
            total += Value(c);
        return total;
    }

    /// <summary>ḥisāb al-jummal of the numbered verses of a sura (verse-0 Bismillahs excluded, as the N22 and N23 claims state).</summary>
    public static long JummalInSura(QuranText q, int sura) =>
        q[sura].Where(v => v.Number > 0).Sum(v => Jummal(v.Text));

    private static long Value(char c) => c switch
    {
        'ء' => 0,
        'ؤ' => ArabicNormalizer.Abjad['و'],
        'ئ' => ArabicNormalizer.Abjad['ي'],
        'ى' => ArabicNormalizer.Abjad['ي'],
        'ة' => 400,
        _ => ArabicNormalizer.Abjad.GetValueOrDefault(c, 0),
    };
}
