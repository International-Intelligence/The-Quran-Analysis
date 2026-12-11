using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>Locates the Quran source files in the app repository (<see cref="QuranSource"/>); no local copy is kept.</summary>
internal static class TestHelper
{
    private static readonly string QuranFile = FindEditionFile("quran_simple.txt");

    private static QuranText? _quran;

    public static QuranText LoadQuran()
        => _quran ??= QuranLoader.Load(QuranFile);

    /// <summary>Loads another bundled edition, for example the Uthmanic <c>quran.txt</c>.</summary>
    public static QuranText LoadEdition(string fileName)
        => QuranLoader.Load(FindEditionFile(fileName));

    /// <summary>Reads a bundled edition as raw text, for guards that check the file itself.</summary>
    public static string ReadEdition(string fileName)
        => File.ReadAllText(FindEditionFile(fileName));

    public static IEnumerable<object[]> AllSources => [[QuranFile]];

    private static string FindEditionFile(string fileName) => QuranSource.Require(fileName);
}
