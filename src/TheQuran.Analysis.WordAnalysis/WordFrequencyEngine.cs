using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.WordAnalysis;

/// <summary>
/// Single-pass word frequency analysis under the book method (<see cref="BookRules"/>): numbered verses only
/// (the unnumbered verse-0 Bismillahs are not counted), words as written (<see cref="BookRules.Words"/>), and
/// abjad values by ḥisāb al-jummal (<see cref="BookRules.Jummal"/>: ة = 400, ى = 10, ؤ = 6, ئ = 10, ء = 0).
/// </summary>
public static class WordFrequencyEngine
{
    /// <summary>Returns stats for every unique word as written, ordered by frequency descending.</summary>
    public static List<WordStats> Analyze(QuranText q)
    {
        ArgumentNullException.ThrowIfNull(q);

        var freq  = new Dictionary<string, int>(StringComparer.Ordinal);
        var first = new Dictionary<string, (int Sura, int Verse)>(StringComparer.Ordinal);
        var last  = new Dictionary<string, (int Sura, int Verse)>(StringComparer.Ordinal);

        foreach (var v in q.NumberedVerses)
        {
            foreach (var word in BookRules.Words(v.Text))
            {
                freq[word] = freq.GetValueOrDefault(word) + 1;
                if (!first.ContainsKey(word)) first[word] = (v.Sura, v.Number);
                last[word] = (v.Sura, v.Number);
            }
        }

        return [.. freq.Select(kv =>
        {
            long av = BookRules.Jummal(kv.Key);
            return new WordStats(
                Word:               kv.Key,
                Count:              kv.Value,
                CountMod19:         kv.Value % 19,
                AbjadValue:         av,
                AbjadMod19:         (int)(av % 19),
                FirstSura:          first[kv.Key].Sura,
                FirstVerse:         first[kv.Key].Verse,
                LastSura:           last[kv.Key].Sura,
                LastVerse:          last[kv.Key].Verse,
                CountDivisibleBy19: kv.Value % 19 == 0,
                AbjadDivisibleBy19: av % 19 == 0
            );
        })
        .OrderByDescending(w => w.Count)];
    }
}
