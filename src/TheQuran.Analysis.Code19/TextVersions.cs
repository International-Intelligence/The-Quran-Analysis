namespace TheQuran.Analysis.Code19;

/// <summary>
/// The four versions of the text every claim is evaluated against. The versions differ only in
/// two independent removals: the verse-0 Bismillahs, and 9:128–129.
/// <para>
/// The values are not persisted. They are stated explicitly so the column order of the matrix
/// stays stable if a version is ever added.
/// </para>
/// </summary>
public enum TextVersions
{
    /// <summary>As loaded: verse-0 Bismillahs counted, 9:128–129 included (6348 verses).</summary>
    A = 0,

    /// <summary>Verse-0 Bismillahs removed, 9:128–129 included (6236 verses).</summary>
    B = 1,

    /// <summary>Verse-0 Bismillahs counted, 9:128–129 removed (6346 verses).</summary>
    C = 2,

    /// <summary>Verse-0 Bismillahs removed and 9:128–129 removed (6234 verses).</summary>
    D = 3,
}
