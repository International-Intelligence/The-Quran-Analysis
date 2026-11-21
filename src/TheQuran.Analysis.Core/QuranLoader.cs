using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace TheQuran.Analysis.Core;

/// <summary>Loads a Quran text file (pipe-separated .txt or JSON) into a <see cref="QuranText"/>.</summary>
public static class QuranLoader
{
    private const string Bismillah = "بسم الله الرحمن الرحيم";

    // Multi-letter Quranic initials (الحروف المقطعة) that appear as a single connected
    // token but must be treated as individual letter tokens in word analysis.
    // Single-letter initials (ص، ق، ن) are already one word — no splitting needed.
    private static readonly Dictionary<string, string> InitialSplits = new()
    {
        { "الم",   "ا ل م"       },
        { "المص",  "ا ل م ص"     },
        { "الر",   "ا ل ر"       },
        { "المر",  "ا ل م ر"     },
        { "كهيعص", "ك ه ي ع ص"  },
        { "طه",    "ط ه"         },
        { "طسم",   "ط س م"       },
        { "طس",    "ط س"         },
        { "يس",    "ي س"         },
        { "حم",    "ح م"         },
        { "عسق",   "ع س ق"       },
    };

    // (sura, verse) positions that COULD hold an initial — covers both the standard
    // (no-bismillah, verse-1) and the with-bismillah edition (verse shifted +1).
    // The content check in SplitInitials acts as a second guard against false positives.
    private static readonly HashSet<(int, int)> InitialPositions =
    [
        // Standard (no-bismillah): initial at verse 1
        (2,1),(3,1),(7,1),(10,1),(11,1),(12,1),(13,1),(14,1),(15,1),
        (19,1),(20,1),(26,1),(27,1),(28,1),(29,1),(30,1),(31,1),(32,1),
        (36,1),(40,1),(41,1),(42,1),(42,2),(43,1),(44,1),(45,1),(46,1),
        // With-bismillah edition: initial shifted to verse 2 (or 3 for 42:عسق)
        (2,2),(3,2),(7,2),(10,2),(11,2),(12,2),(13,2),(14,2),(15,2),
        (19,2),(20,2),(26,2),(27,2),(28,2),(29,2),(30,2),(31,2),(32,2),
        (36,2),(40,2),(41,2),(42,2),(42,3),(43,2),(44,2),(45,2),(46,2),
    ];

    /// <summary>
    /// If <paramref name="sura"/>:<paramref name="verse"/> is a known initial position
    /// and the verse text starts with a known multi-letter initial, replaces that token
    /// with space-separated individual letters so word counting is correct.
    /// </summary>
    private static string SplitInitials(int sura, int verse, string text)
    {
        if (!InitialPositions.Contains((sura, verse))) return text;

        int spaceIdx = text.IndexOf(' ');
        string firstToken = spaceIdx < 0 ? text : text[..spaceIdx];

        if (!InitialSplits.TryGetValue(firstToken, out var split)) return text;

        return spaceIdx < 0 ? split : split + text[spaceIdx..];
    }

    /// <summary>Auto-detect format from extension and load.</summary>
    public static QuranText Load(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext switch
        {
            ".txt"  => LoadSimpleClean(filePath),
            ".json" => LoadJson(filePath),
            _       => throw new NotSupportedException($"Unknown Quran format: {ext}")
        };
    }

    /// <summary>
    /// Try common resource paths in order; throw if none found.
    /// Search order: ./quran_simple.txt, ./resources/quran_simple.txt, ./resources/quran.json
    /// </summary>
    public static QuranText LoadDefault()
    {
        string[] candidates =
        [
            "quran_simple.txt",
            Path.Combine("resources", "quran_simple.txt"),
            "quran_simple.txt",
            Path.Combine("resources", "quran_simple.txt"),
            Path.Combine("resources", "quran.json"),
            "quran.json",
        ];
        foreach (var path in candidates)
            if (File.Exists(path)) return Load(path);

        throw new FileNotFoundException(
            $"No Quran data file found. Tried: {string.Join(", ", candidates)}");
    }

    // -------------------------------------------------------------------------

    private static QuranText LoadSimpleClean(string path)
    {
        var suras = new Dictionary<int, List<Verse>>();
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            // Skip comment lines (Tanzil copyright headers)
            if (line[0] == '#') continue;
            var parts = line.Split('|', 3);
            if (parts.Length != 3) continue;
            if (!int.TryParse(parts[0], out int s) || !int.TryParse(parts[1], out int v)) continue;
            if (!suras.TryGetValue(s, out var list))
                suras[s] = list = [];
            list.Add(new Verse(s, v, SplitInitials(s, v, parts[2])));
        }
        return Validate(new QuranText(suras));
    }

    private static QuranText LoadJson(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
        if (doc.RootElement.ValueKind == JsonValueKind.Object)
            return LoadHafsJson(doc);

        // Array format — detect by first element shape
        if (doc.RootElement.GetArrayLength() > 0)
        {
            var first = doc.RootElement[0];
            if (first.TryGetProperty("surahId", out _))
                return LoadFlatAyahJson(doc);
            if (first.TryGetProperty("id", out _))
                return LoadNoTashkeelJson(doc);
        }
        return LoadNoTashkeelJson(doc);
    }

    private static QuranText LoadHafsJson(JsonDocument doc)
    {
        // Format: {"1":[{"chapter":1,"verse":1,"text":"..."}], ...}
        var suras = new Dictionary<int, List<Verse>>();
        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            int s = int.Parse(prop.Name);
            var list = new List<Verse>();
            foreach (var el in prop.Value.EnumerateArray())
            {
                int v    = el.GetProperty("verse").GetInt32();
                string t = el.GetProperty("text").GetString() ?? "";
                list.Add(new Verse(s, v, SplitInitials(s, v, t)));
            }
            suras[s] = list;
        }
        return Validate(new QuranText(suras));
    }

    private static QuranText LoadNoTashkeelJson(JsonDocument doc)
    {
        // Format: [{"id":1,"name":"...","verses":[{"id":1,"text":"..."}]}, ...]
        var suras = new Dictionary<int, List<Verse>>();
        foreach (var suraEl in doc.RootElement.EnumerateArray())
        {
            int s    = suraEl.GetProperty("id").GetInt32();
            var list = new List<Verse>();
            foreach (var vEl in suraEl.GetProperty("verses").EnumerateArray())
            {
                int v    = vEl.GetProperty("id").GetInt32();
                string t = vEl.GetProperty("text").GetString() ?? "";
                list.Add(new Verse(s, v, SplitInitials(s, v, t)));
            }
            suras[s] = list;
        }
        return Validate(new QuranText(suras));
    }

    private static QuranText LoadFlatAyahJson(JsonDocument doc)
    {
        // Format: [{"surahId":1,"ayahNumber":1,"textArabic":"...","textEnglish":"...",...}]
        var suras = new Dictionary<int, List<Verse>>();
        foreach (var el in doc.RootElement.EnumerateArray())
        {
            int s = el.GetProperty("surahId").GetInt32();
            int v = el.GetProperty("ayahNumber").GetInt32();
            string t = el.GetProperty("textArabic").GetString() ?? "";
            if (!suras.TryGetValue(s, out var list))
                suras[s] = list = [];
            list.Add(new Verse(s, v, SplitInitials(s, v, t)));
        }
        return Validate(new QuranText(suras));
    }

    private static QuranText Validate(QuranText q)
    {
        Debug.Assert(q.SuraCount == 114, $"Expected 114 suras, got {q.SuraCount}");
        // Standard: 6236 numbered-only; with extracted Bismillahs: 6348 (6236 + 112)
        Debug.Assert(q.TotalVerseCount is 6236 or 6348,
            $"Expected 6236 or 6348 verses, got {q.TotalVerseCount}");
        return q;
    }
}
