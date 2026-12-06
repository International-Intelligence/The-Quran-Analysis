using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Report;

/// <summary>The verses the Khalifa claims turn on. The Arabic is read from the loaded text, never typed.</summary>
public static class ReportVerses
{
    /// <summary>Builds the quotes from <paramref name="quran"/>.</summary>
    public static IReadOnlyList<VerseQuote> Khalifa(QuranText quran)
    {
        ArgumentNullException.ThrowIfNull(quran);

        string Arabic(int sura, int number) =>
            quran[sura].Single(v => v.Number == number).Text;

        return
        [
            new VerseQuote("Q 1:1 — the Bismillah", Arabic(1, 1),
                "In the name of God, the Compassionate, the Merciful.", false),
            new VerseQuote("Q 74:30 — the word 'nineteen'", Arabic(74, 30),
                "Over it are nineteen.", false),
            new VerseQuote("Q 2:1 — the muqattaʿāt, opening Sura 2", Arabic(2, 1),
                "A, L, M.", false),
            new VerseQuote("Q 42:2 — the muqattaʿāt, opening Sura 42", Arabic(42, 2),
                "Ain, Sin, Qaf.", false),
            new VerseQuote("Q 9:128", Arabic(9, 128),
                "A messenger has come to you from among yourselves; grievous to him is your burden; "
                + "he is full of concern for you, compassionate and merciful to the believers.", true),
            new VerseQuote("Q 9:129", Arabic(9, 129),
                "But if they turn away, say: God is sufficient for me; there is no god but He; "
                + "in Him I put my trust, and He is the Lord of the Mighty Throne.", true),
        ];
    }
}
