using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// The counting rules, isolated so every claim can be traced to a named rule.
/// <para>
/// The Quran as revealed carried no diacritics and no vowel marks. Every rule here therefore
/// works on the bare consonantal skeleton: <see cref="ArabicNormalizer"/> strips diacritics,
/// unifies the alef forms, and maps ta marbuta to teh. Nothing counts a mark that was not in
/// the original text.
/// </para>
/// </summary>
public static class CountingRules
{
    /// <summary>
    /// A word token as the rules see it: normalised letters only, no diacritics, no punctuation.
    /// </summary>
    public static IReadOnlyList<string> Tokens(Verse v) => v.Words;

    /// <summary>Every token in the corpus, in reading order.</summary>
    public static IEnumerable<string> AllTokens(QuranText q) => q.AllVerses.SelectMany(v => v.Words);

    /// <summary>Number of times <paramref name="form"/> occurs as a whole token.</summary>
    public static int Exact(QuranText q, string form) => AllTokens(q).Count(t => t == form);

    /// <summary>Number of tokens that contain <paramref name="substring"/> anywhere.</summary>
    public static int Contains(QuranText q, string substring) =>
        AllTokens(q).Count(t => t.Contains(substring, StringComparison.Ordinal));

    /// <summary>Number of tokens that end with <paramref name="suffix"/>.</summary>
    public static int EndsWith(QuranText q, string suffix) =>
        AllTokens(q).Count(t => t.EndsWith(suffix, StringComparison.Ordinal));

    /// <summary>Number of tokens that start with <paramref name="prefix"/>.</summary>
    public static int StartsWith(QuranText q, string prefix) =>
        AllTokens(q).Count(t => t.StartsWith(prefix, StringComparison.Ordinal));

    /// <summary>Number of tokens that contain <paramref name="substring"/> but none of <paramref name="excluded"/>.</summary>
    public static int ContainsExcluding(QuranText q, string substring, params string[] excluded) =>
        AllTokens(q).Count(t =>
            t.Contains(substring, StringComparison.Ordinal) &&
            !excluded.Any(e => t.Contains(e, StringComparison.Ordinal)));

    /// <summary>Number of times the letter <paramref name="letter"/> occurs in <paramref name="sura"/>.</summary>
    public static int LetterInSura(QuranText q, int sura, char letter) =>
        q[sura].Sum(v => v.Letters.Count(c => c == letter));

    /// <summary>Number of times <paramref name="letter"/> occurs across the given suras.</summary>
    public static int LetterInSuras(QuranText q, IEnumerable<int> suras, char letter) =>
        suras.Sum(s => LetterInSura(q, s, letter));

    /// <summary>Number of times <paramref name="letter"/> occurs in the whole corpus.</summary>
    public static int LetterInCorpus(QuranText q, char letter) =>
        LetterInSuras(q, Enumerable.Range(1, 114), letter);

    /// <summary>Total letters in the numbered verses of a sura.</summary>
    public static int LettersInSura(QuranText q, int sura) =>
        q[sura].Where(v => v.Number > 0).Sum(v => v.LetterCount);

    /// <summary>Total words in the numbered verses of a sura.</summary>
    public static int WordsInSura(QuranText q, int sura) =>
        q[sura].Where(v => v.Number > 0).Sum(v => v.WordCount);

    /// <summary>Total abjad value of the numbered verses of a sura.</summary>
    public static long AbjadInSura(QuranText q, int sura) =>
        q[sura].Where(v => v.Number > 0).Sum(v => v.AbjadValue);

    /// <summary>Abjad value of a bare word, using the standard table.</summary>
    public static long Abjad(string word) => ArabicNormalizer.AbjadValue(word);

    /// <summary>
    /// The Bismillah's tokens, as the rules see them. The opening of every sura except 9,
    /// and the embedded one in 27:30.
    /// </summary>
    public static IReadOnlyList<string> BismillahTokens(QuranText q) => q[1][0].Words;

    /// <summary>True when the value is a multiple of 19.</summary>
    public static bool IsMultipleOf19(long value) => value % 19 == 0;

    /// <summary>Remainder of <paramref name="value"/> modulo 19, always non-negative.</summary>
    public static int Remainder(long value) => (int)(((value % 19) + 19) % 19);

    // ── Named claim rules ──────────────────────────────────────────────────
    //
    // Each rule states exactly which tokens it counts and why the others are excluded.
    // They live here, not in the fact methods, so a rule can be tested on its own and
    // cannot drift between the facts that share it.

    /// <summary>
    /// The divine name الله in all its prefixed forms.
    /// <para>
    /// Every form ends in لله. The exclusions are the words that merely contain that
    /// sequence without being the divine name:
    /// </para>
    /// <list type="bullet">
    /// <item><c>خلل</c> / <c>ضلل</c> / <c>ظلل</c> — the roots for "gap", "astray" and "shade".</item>
    /// <item><c>يضلله</c> — "He leads him astray"; the root ضلل is split by the object pronoun.</item>
    /// <item><c>تالله</c> / <c>وتالله</c> — the oath particle "by God", a different word.</item>
    /// <item><c>ابالله</c> — Q 9:65, interrogative أ + preposition بِ + الله.</item>
    /// </list>
    /// </summary>
    public static int AllahForms(QuranText q) =>
        AllTokens(q).Count(t =>
            t.EndsWith("لله", StringComparison.Ordinal) &&
            !t.Contains("خلل", StringComparison.Ordinal) &&
            !t.Contains("ضلل", StringComparison.Ordinal) &&
            !t.Contains("ظلل", StringComparison.Ordinal) &&
            t is not "تالله" and not "وتالله" and not "ابالله");

    /// <summary>
    /// الرحمن as a nominal form. The three exact forms are counted rather than a
    /// substring match, which would also catch the verbs وارحمنا, يرحمنا and رحمنا.
    /// </summary>
    public static int RahmanForms(QuranText q) =>
        Exact(q, "الرحمن") + Exact(q, "للرحمن") + Exact(q, "بالرحمن");

    /// <summary>
    /// رحيم in all its forms. Every token containing رحيم is the adjective
    /// (الرحيم, رحيم, رحيما); unlike رحمن there are no verb collisions.
    /// </summary>
    public static int RaheemForms(QuranText q) => Contains(q, "رحيم");

    /// <summary>
    /// The noun صلاة (prayer) and its inflected forms.
    /// <para>
    /// The Uthmanic text spells it with waw (صلوة), which normalises to صلوت; the
    /// construct and possessive forms use alef + ta (صلات). مفصلات ("detailed", Q 7:133)
    /// shares the صلات sequence but belongs to a different root and is excluded.
    /// </para>
    /// </summary>
    public static int SalatTokens(QuranText q) =>
        AllTokens(q).Count(IsSalatToken);

    /// <summary>True for the prayer noun and its inflections, false for مفصلات.</summary>
    public static bool IsSalatToken(string token) =>
        (token.Contains("صلوت", StringComparison.Ordinal) ||
         token.Contains("صلات", StringComparison.Ordinal) ||
         token.Contains("صلوات", StringComparison.Ordinal)) &&
        !token.Contains("مفصل", StringComparison.Ordinal);

    /// <summary>
    /// The word يوم ("day") in all its forms.
    /// <para>
    /// The verb forms of أمن ("believe") normalise to يومن, which contains يوم. They are
    /// excluded wherever they occur, not only at the start of the token: prefixed forms
    /// such as ليومنوا and ويومن start with a conjunction or preposition and would
    /// otherwise slip through. يومنا ("our day") is a genuine day form and is kept.
    /// </para>
    /// </summary>
    public static int YawmTokens(QuranText q) =>
        AllTokens(q).Count(IsYawmToken);

    /// <summary>True for "day", false for the "believe" verbs that share the letters.</summary>
    public static bool IsYawmToken(string token) =>
        token.Contains("يوم", StringComparison.Ordinal) &&
        !IsBelieveVerb(token);

    /// <summary>
    /// True when the token is a form of the verb أمن ("believe").
    /// <para>
    /// The stem is يومن. A leading conjunction or preposition (ل, و, ف, ب) is stripped first,
    /// so ليومنوا, ويومن and فيومنوا are all recognised — but ويوم ("and a day") is not,
    /// because its stem is يوم, not يومن.
    /// </para>
    /// </summary>
    public static bool IsBelieveVerb(string token)
    {
        if (token == "يومنا") return false; // "our day" — a genuine day form

        var stem = token;
        while (stem.Length > 0 && "لوفب".Contains(stem[0]))
            stem = stem[1..];

        return stem.StartsWith("يوم", StringComparison.Ordinal) &&
               stem.Length > 3 &&
               stem[3] == 'ن';
    }

    // ── Alternative readings ───────────────────────────────────────────────
    //
    // These are not the primary rules. The primary verdicts stay as they are; each alternative
    // is reported beside its claim so the reader can see which counting convention reproduces
    // the published number. The choice between rules is not made here.

    /// <summary>
    /// Alternative F11 rule: every form <see cref="AllahForms"/> counts, plus the three oath and
    /// interrogative forms it excludes: تالله, وتالله and ابالله.
    /// </summary>
    public static int AllahFormsWithOaths(QuranText q) =>
        AllahForms(q) + Exact(q, "تالله") + Exact(q, "وتالله") + Exact(q, "ابالله");

    /// <summary>
    /// Alternative N20 rule: <see cref="AllahFormsWithOaths"/> restricted to 1:1 through 9:127.
    /// Verse-0 Bismillahs in suras 2–8 fall inside the range and are counted when present.
    /// </summary>
    public static int AllahFormsWithOathsTo9v127(QuranText q) =>
        AllTokensWithVerse(q)
            .Where(x => x.Verse.Sura < 9 || (x.Verse.Sura == 9 && x.Verse.Number <= 127))
            .Count(x => IsAllahFormWithOaths(x.Token));

    /// <summary>
    /// True for a token counted by <see cref="AllahFormsWithOaths"/>: every token ending in لله
    /// except the root-collision words (خلل, ضلل, ظلل, يضلله). The oath and interrogative forms
    /// end in لله and contain none of those roots, so they are included.
    /// </summary>
    public static bool IsAllahFormWithOaths(string token) =>
        token.EndsWith("لله", StringComparison.Ordinal) &&
        !token.Contains("خلل", StringComparison.Ordinal) &&
        !token.Contains("ضلل", StringComparison.Ordinal) &&
        !token.Contains("ظلل", StringComparison.Ordinal);

    /// <summary>
    /// Whole-token forms of يوم ("day") for the alternative P02 rule. The list was selected with
    /// the target (365) known, after the primary rule gave 453. Plurals, duals, يومئذ and forms
    /// carrying a pronoun are left out.
    /// </summary>
    public static readonly string[] YawmWholeForms =
    [
        "يوم", "اليوم", "يوما", "ويوم", "واليوم", "فاليوم", "باليوم", "ليوم", "وباليوم", "بيوم",
    ];

    /// <summary>Alternative P02 rule: the whole tokens in <see cref="YawmWholeForms"/>.</summary>
    public static int YawmWholeTokens(QuranText q) =>
        AllTokens(q).Count(t => YawmWholeForms.Contains(t, StringComparer.Ordinal));

    /// <summary>
    /// Alternative P05 rule for قل: the bare word with its conjunction and particle prefixes,
    /// قل + وقل + فقل. The primary <see cref="WordFreq"/> counts only the bare word.
    /// </summary>
    public static int QulWithPrefixes(QuranText q) =>
        Exact(q, "قل") + Exact(q, "وقل") + Exact(q, "فقل");

    /// <summary>
    /// Alternative P09 rule: tokens containing صلاة with ة kept distinct from ت. The normaliser
    /// folds ة into ت, so this reads the verse text with the folding switched off.
    /// </summary>
    public static int SalatWithTaMarbuta(QuranText q) =>
        q.AllVerses.Sum(v => ArabicNormalizer.WordTokens(v.Text, foldTaMarbuta: false)
            .Count(t => t.Contains("صلاة", StringComparison.Ordinal)));

    /// <summary>Every token with the verse it occurs in.</summary>
    private static IEnumerable<(string Token, Verse Verse)> AllTokensWithVerse(QuranText q) =>
        q.AllVerses.SelectMany(v => v.Words.Select(w => (w, v)));
}
