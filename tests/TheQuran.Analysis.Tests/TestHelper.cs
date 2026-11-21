using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>Locates the canonical Quran source file from the repository resources folder.</summary>
internal static class TestHelper
{
    private static readonly string QuranFile = FindQuranFile();

    private static QuranText? _quran;

    public static QuranText LoadQuran()
        => _quran ??= QuranLoader.Load(QuranFile);

    public static IEnumerable<object[]> AllSources => [[QuranFile]];

    private static string FindQuranFile()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            foreach (var sub in new[] { "Quran", "" })
            {
                var candidate = Path.Combine(dir.FullName, "resources", sub, "quran_simple.txt");
                if (File.Exists(candidate)) return candidate;
            }
            dir = dir.Parent;
        }
        throw new FileNotFoundException("Cannot locate resources/quran_simple.txt from " + AppContext.BaseDirectory);
    }
}
