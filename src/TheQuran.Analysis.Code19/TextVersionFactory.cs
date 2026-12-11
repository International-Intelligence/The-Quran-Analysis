using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Derives each <see cref="TextVersions"/> from the loaded text. Removal goes through
/// <see cref="QuranText.Without"/>, the same exclusion path the Runner uses for its mode.
/// </summary>
public static class TextVersionFactory
{
    /// <summary>True when the version has the verse-0 Bismillahs removed (versions B and D).</summary>
    public static bool WithoutBismillahs(TextVersions version) =>
        version is TextVersions.B or TextVersions.D;

    /// <summary>True when the version has 9:128–129 removed (versions C and D).</summary>
    public static bool WithoutNine128To129(TextVersions version) =>
        version is TextVersions.C or TextVersions.D;

    /// <summary>
    /// Returns the text for <paramref name="version"/>. Version A is the loaded text itself;
    /// the other versions are new <see cref="QuranText"/> instances with the verses removed.
    /// </summary>
    public static QuranText Derive(QuranText loaded, TextVersions version)
    {
        ArgumentNullException.ThrowIfNull(loaded);

        var exclusions = new List<(int Sura, int VerseNumber)>();
        if (WithoutBismillahs(version))
            exclusions.AddRange(loaded.AllVerses
                .Where(v => v.Number == 0)
                .Select(v => (v.Sura, 0)));
        if (WithoutNine128To129(version))
        {
            exclusions.Add((9, 128));
            exclusions.Add((9, 129));
        }

        return exclusions.Count == 0 ? loaded : loaded.Without(exclusions.ToArray());
    }

    /// <summary>True when both 9:128 and 9:129 are present in the text.</summary>
    public static bool HasNine128To129(QuranText q) =>
        q[9].Any(v => v.Number == 128) && q[9].Any(v => v.Number == 129);
}
