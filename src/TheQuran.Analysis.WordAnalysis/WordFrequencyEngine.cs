using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.WordAnalysis;

/// <summary>Single-pass word frequency analysis over the entire Quran.</summary>
public static class WordFrequencyEngine
{
    /// <summary>Returns stats for every unique normalised word, ordered by frequency descending.</summary>
    public static List<WordStats> Analyze(QuranText q)
    {
        var freq  = new Dictionary<string, int>();
        var first = new Dictionary<string, (int Sura, int Verse)>();
        var last  = new Dictionary<string, (int Sura, int Verse)>();

        foreach (var v in q.AllVerses)
        {
            foreach (var word in v.Words)
            {
                freq[word] = freq.GetValueOrDefault(word) + 1;
                if (!first.ContainsKey(word)) first[word] = (v.Sura, v.Number);
                last[word] = (v.Sura, v.Number);
            }
        }

        return [.. freq.Select(kv =>
        {
            long av = ArabicNormalizer.AbjadValue(kv.Key);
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
