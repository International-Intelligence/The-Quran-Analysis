using System.Globalization;
using System.Text.RegularExpressions;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Word-count claims W01–W17 from the reproducible-miracle and quranic-miracles.com pages, counted under the word
/// rule of the book (<see cref="BookRules"/>, documents/analysis/method-for-chapter.md).
/// <para>
/// The word rule, applied before counting: a word is counted in its singular, with an attached particle (و ف ب ك ل),
/// the article (ال, بال, كال, لل) and the accusative alif. A claim stated in the plural counts that plural. Forms with a
/// pronoun suffix, duals and other words that share the letters are not counted. The unvocalised text cannot tell
/// homographs apart, so a form that could be a verb or another noun is counted only where the text marks it as the
/// noun (article, accusative, or a preposition before it); the verse references of the exceptions are given in the claim.
/// </para>
/// <para>
/// Versions: the counts run over every verse of the version (<see cref="BookRules.WordsWithVerse"/>). None of the words
/// occurs in a verse-0 Bismillah, so versions A and B agree, and C and D agree.
/// </para>
/// </summary>
public static class WordCountFacts
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>Land-sense verses of البر (the land, the mainland, not piety and not the divine name), as read verse by verse.</summary>
    private static readonly HashSet<(int Sura, int Verse)> LandSense =
    [
        (5, 96), (6, 59), (6, 63), (6, 97), (10, 22), (17, 67), (17, 68), (17, 70), (27, 63), (29, 65), (30, 41), (31, 32),
    ];

    /// <summary>2:178: الحر and بالحر mean the free person (الحر بالحر), not heat.</summary>
    private static readonly (int Sura, int Verse) FreeMan = (2, 178);

    /// <summary>24:40: بحر here is the sea (في بحر لجي), the same consonants as ب + حر; it is not heat.</summary>
    private static readonly (int Sura, int Verse) DeepSea = (24, 40);

    /// <summary>All word-count claims, in identifier order.</summary>
    public static List<FactResult> CheckAll(QuranText q) =>
    [
        W01_Angels(q),
        W02_Devils(q),
        W03_Faith(q),
        W04_Disbelief(q),
        W05_Heat(q),
        W06_Cold(q),
        W07_Land(q),
        W08_Sea(q),
        W09_Life(q),
        W10_Death(q),
        W11_ThisWorld(q),
        W12_Hereafter(q),
        W13_Benefit(q),
        W14_Corruption(q),
        W15_Adam(q),
        W16_Jesus(q),
        W17_DayFigure354(q),
    ];

    /// <summary>A form with the particles و ف ب ك ل, the article ال / لل, and optionally the accusative alif.</summary>
    private static Regex Form(string stem, bool accusative = false) =>
        new("^[وف]?(?:ب|ك|ل|بال|كال|لل|ال)?" + stem + (accusative ? "ا?" : string.Empty) + "$", RegexOptions.Compiled);

    private static readonly Regex DisbeliefNoun =
        new("^(?:[وف]?(?:(?:ب|ك|ل)?ال|لل)كفر|[وف]?كفرا)$", RegexOptions.Compiled);

    private static readonly Regex HeatNoun = Form("حر", accusative: true);
    private static readonly Regex ColdNoun = Form("برد", accusative: true);
    private static readonly Regex LandNoun = Form("بر");
    private static readonly Regex SeaNoun = Form("بحر");
    private static readonly Regex LifeNoun = Form("حياة", accusative: true);
    private static readonly Regex DeathNoun = Form("موت", accusative: true);
    private static readonly Regex WorldNoun = Form("دنيا", accusative: true);
    private static readonly Regex HereafterNoun = Form("اخرة");
    private static readonly Regex BenefitNoun = Form("نفع", accusative: true);
    private static readonly Regex CorruptionNoun = Form("فساد", accusative: true);
    private static readonly Regex AdamName = Form("ادم");
    private static readonly Regex JesusName = Form("عيسى");
    private static readonly Regex DayWord = Form("يوم", accusative: true);
    private static readonly Regex AngelsPlural = Form("ملائكة");
    private static readonly Regex DevilsPlural = Form("شياطين");
    private static readonly Regex FaithNoun = Form("ايمان", accusative: true);

    private static int Count(QuranText q, Regex form, Func<(int Sura, int Verse), bool>? keep = null) =>
        BookRules.WordsWithVerse(q).Count(x =>
            form.IsMatch(x.Word) && (keep is null || keep((x.Verse.Sura, x.Verse.Number))));

    private static FactResult Make(string id, string description, int target, int measured, string notes) =>
        new(id, description, target.ToString(Inv), measured.ToString(Inv), measured == target,
            null, notes, false, FactTiers.Independent, FactLayers.Semantic);

    /// <summary>W01: angels, plural ملائكة.</summary>
    public static FactResult W01_Angels(QuranText q) => Make("W01",
        "Angels (plural ملائكة) = 88, quranic-miracles.com (mathematical page). Forms: ملائكة, الملائكة, والملائكة, " +
        "للملائكة, بالملائكة. Suffixed وملائكته is not counted. Counted in the plural because the claim is stated in the plural. " +
        "The singular ملك is not counted: without vowels it cannot be told from mulk (dominion) or malik (king).",
        88, Count(q, AngelsPlural),
        "Book repository, numerical/mathematical notes: malak 144 (the singular stem ملك in all its forms, including " +
        "mulk and malik). The stem count and the plural count are different counts; the rule difference is the plural and the homographs.");

    /// <summary>W02: devils, plural شياطين.</summary>
    public static FactResult W02_Devils(QuranText q) => Make("W02",
        "Devils (plural شياطين) = 88, quranic-miracles.com (mathematical page). Forms: شياطين, الشياطين, والشياطين, " +
        "للشياطين. Suffixed شياطينهم is not counted. The plural is counted because the claim is stated in the plural.",
        88, Count(q, DevilsPlural),
        "Book repository: shaytan 70 (the singular الشيطان and شيطان, unambiguous). The singular is not the counted word " +
        "under the plural rule; with the singular rule the figure would be 70, which also fails.");

    /// <summary>W03: faith, إيمان.</summary>
    public static FactResult W03_Faith(QuranText q) => Make("W03",
        "Faith (إيمان, singular) = 17, quranic-miracles.com (mathematical page). Forms: ايمان, الايمان, بالايمان, للايمان, " +
        "والايمان, بايمان, ايمانا (accusative). Suffixed forms (ايمانهم, ايمانكم, ايمانه) are not counted.",
        17, Count(q, FaithNoun),
        "Book repository: iman 89 (the stem count, which includes suffixed forms). The rule count excludes suffixed forms.");

    /// <summary>W04: disbelief, كفر (noun).</summary>
    public static FactResult W04_Disbelief(QuranText q) => Make("W04",
        "Disbelief (كفر, the noun) = 17, quranic-miracles.com (mathematical page). Forms: الكفر, بالكفر, للكفر, والكفر, " +
        "كفرا and وكفرا (accusative). The bare كفر and وكفر are the verb (he disbelieved) or the noun, and the text does not " +
        "mark which, so they are not counted. The count is therefore a lower bound.",
        17, Count(q, DisbeliefNoun),
        "Book repository: kufr 74 (the stem count, which includes the verb forms and suffixed forms).");

    /// <summary>W05: heat, حر (noun). Two of the tokens that have the same form are the free person in 2:178.</summary>
    public static FactResult W05_Heat(QuranText q) => Make("W05",
        "Hot (heat, حر) = 4, quranic-miracles.com (mathematical page, hot/cold). Forms: الحر, بالحر, حرا (accusative), " +
        "in the sense of heat. Not counted: the free person in 2:178 (الحر بالحر, the same form) and the sea بحر in 24:40.",
        4, Count(q, HeatNoun, k => k != FreeMan && k != DeepSea),
        "Measured heat tokens: 9:81 (الحر, حرا) and 16:81 (الحر). Excluded: 2:178 (الحر, بالحر, the free person) and 24:40 " +
        "(بحر, the sea, which the heat form also matches as ب + حر). Counting every match gives 6; the claim fails on any reading.");

    /// <summary>W06: cold, برد.</summary>
    public static FactResult W06_Cold(QuranText q) => Make("W06",
        "Cold (برد) = 4, quranic-miracles.com (mathematical page, hot/cold). Forms: بردا (accusative, 21:69 and 78:24) and " +
        "برد (24:43, hail, after من). Suffixed بردهن (2:228, the return) is not counted.",
        4, Count(q, ColdNoun),
        "The book repository computes no figure for cold. The claim fails on any reading of the forms (2 or 3).");

    /// <summary>W07: land, البر in the land sense. The detail page says 13; the index page says 12.</summary>
    public static FactResult W07_Land(QuranText q) => Make("W07",
        "Land (البر, the land sense only) = 13, quranic-miracles.com (mathematical page, detail page; the index page says 12). " +
        "Forms: البر, بالبر, والبر, للبر. The land sense is counted at 12 verses (5:96, 6:59, 6:63, 6:97, 10:22, 17:67, 17:68, " +
        "17:70, 27:63, 29:65, 30:41, 31:32). The other tokens are piety (2:44, 2:177, 2:189, 3:92, 5:2, 58:9) or the divine " +
        "name al-Barr (52:28).",
        13, Count(q, LandNoun, k => LandSense.Contains(k)),
        "Form count of البر and بالبر without the sense filter: 21. The book repository reads the same 12 land verses " +
        "(numerical-miracles-assessed.md, C-549) and 21 tokens (C-574). The index page's 12 equals the land-sense count.");

    /// <summary>W08: sea, البحر.</summary>
    public static FactResult W08_Sea(QuranText q) => Make("W08",
        "Sea (البحر, بحر) = 32, quranic-miracles.com (mathematical page, and the index page). Forms: البحر, والبحر, بحر " +
        "(singular, indefinite). The dual البحرين is not counted.",
        32, Count(q, SeaNoun),
        "Book repository: al-bahr 32 (C-549: البحر 23, والبحر 9). The indefinite بحر (24:40, في بحر لجي, a singular) is the " +
        "one token the book's figure leaves out; the word rule counts the singular, so the rule count is 33.");

    /// <summary>W09: life, حياة.</summary>
    public static FactResult W09_Life(QuranText q) => Make("W09",
        "Life (حياة, ḥayāt) = 145, quranic-miracles.com (mathematical page). Forms: حياة, الحياة, والحياة, بالحياة. Suffixed " +
        "forms (حياتنا, لحياتي) and the verb حيا are not counted.",
        145, Count(q, LifeNoun),
        "Book repository: ḥayāt 79 (§3.2, the stem before the correction) and 71 as a noun (C-569). The rule count agrees with 71.");

    /// <summary>W10: death, موت.</summary>
    public static FactResult W10_Death(QuranText q) => Make("W10",
        "Death (موت, mawt) = 145, quranic-miracles.com (mathematical page). Forms: الموت, موتا (accusative), with particles. " +
        "Plural الموتى and suffixed forms (موته, موتها) are not counted.",
        145, Count(q, DeathNoun),
        "Book repository: al-mawt 35 (C-569, the noun); the stem count 282 (§3.2). The 36th token is the accusative موتا (25:3).");

    /// <summary>W11: this world, الدنيا.</summary>
    public static FactResult W11_ThisWorld(QuranText q) => Make("W11",
        "This world (الدنيا, dunyā) = 115, quranic-miracles.com (mathematical page). Forms: الدنيا, دنيا (accusative), with particles.",
        115, Count(q, WorldNoun),
        "Book repository: dunyā 115 (C-569). Agrees.");

    /// <summary>W12: hereafter, الآخرة. The 3 tokens with لـ are counted under the rule.</summary>
    public static FactResult W12_Hereafter(QuranText q) => Make("W12",
        "Hereafter (الآخرة, ākhira) = 115, quranic-miracles.com (mathematical page). Forms: الاخرة, بالاخرة, والاخرة, وبالاخرة, " +
        "للاخرة, وللاخرة (لام with the article). The feminine الاخرى (ى) is another word and is not counted.",
        115, Count(q, HereafterNoun),
        "Book repository: ākhira 112 (C-569, 111 in the definite form) and 302 (§3.2, the root). The 3 لـ forms (للاخرة 1, " +
        "وللاخرة 2) account for the difference: without them the count is 112. The rule counts ل as a particle, so they count.");

    /// <summary>W13: benefit, نفع.</summary>
    public static FactResult W13_Benefit(QuranText q) => Make("W13",
        "Benefit (نفع, nafʿ) = 50, quranic-miracles.com (mathematical page). Forms: نفعا (accusative) and nominal forms with the " +
        "article. The verbs ينفع, تنفع and the plural منافع (8) are not counted.",
        50, Count(q, BenefitNoun),
        "Book repository: nafʿ 53 (§3.2 and C-569, on a letter pattern). The rule count is 9.");

    /// <summary>W14: corruption, فساد.</summary>
    public static FactResult W14_Corruption(QuranText q) => Make("W14",
        "Corruption (فساد, fasād) = 50, quranic-miracles.com (mathematical page). Forms: الفساد, فسادا (accusative), فساد, " +
        "وفساد, with particles. The verbs (تفسدوا, يفسدون) and plural المفسدين are not counted.",
        50, Count(q, CorruptionNoun),
        "Book repository: fasād 36 (§3.2) and 51 (C-569, on a letter pattern). The two book figures differ from each other.");

    /// <summary>W15: Adam, آدم (written ادم after the book normalisation, which reads آ as ا).</summary>
    public static FactResult W15_Adam(QuranText q) => Make("W15",
        "Adam (آدم, written ادم after normalisation) = 25, numerical-miracles-assessed.md §2.3 (verified page). Forms: ادم, " +
        "لادم (particle ل). The verb-like نادمين is a different word and not counted.",
        25, Count(q, AdamName),
        "Book repository: 0 by a plain-alif search (the orthography trap, §2.3). Without the 5 لـ forms the count is 20.");

    /// <summary>W16: Jesus, عيسى.</summary>
    public static FactResult W16_Jesus(QuranText q) => Make("W16",
        "Jesus (عيسى) = 25, numerical-miracles-assessed.md §2.3 (verified page). Forms: عيسى, وعيسى, بعيسى, with particles.",
        25, Count(q, JesusName),
        "Book repository: 12 (§2.3, standalone word in quran.txt). In quran_simple the bare word is 16 and the count with " +
        "particles is 25. The difference is the text file, not the rule.");

    /// <summary>W17: the 354 day count. Under the rule the day word is 365 (P02).</summary>
    public static FactResult W17_DayFigure354(QuranText q) => Make("W17",
        "Days, 354 = yawm 274 + yawma'idhin 70 + yawmuhum 5 + yawmukum 5 (verified page, numerical-miracles-assessed.md §2.2). " +
        "Under the word rule the day family (يوم singular with particles, accusative يوما) is counted; يومئذ is another word and " +
        "the pronoun-suffixed forms are not counted. Measured: the rule count of the day family, which is P02.",
        354, Count(q, DayWord),
        "The site's own forms sum to 274 by the book repository's computation (C-550: yawm 217, al-yawm 41, yawman 16), not to " +
        "354. The rule count of 365 includes 91 tokens with و, ف, ب or ل that the site did not count (ويوم 44, واليوم 23, " +
        "ليوم 8, فاليوم 8, بيوم 5, باليوم 2, وباليوم 1). يومئذ (65 + 4 + 1) and suffixed forms (10) are excluded.");
}
