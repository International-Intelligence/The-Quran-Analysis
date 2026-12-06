namespace TheQuran.Analysis.Core;

/// <summary>
/// Where the Quran text comes from: the app repository, and nowhere else.
/// <para>
/// The original files live in <c>The Quran/resources/Quran/</c>, next to this repository; the website and the apps
/// read the same ones. This repository keeps no copy, so the latest version is always used. Set the environment
/// variable <c>QURAN_SOURCE</c> to the full path of that folder when the app repository is somewhere else.
/// </para>
/// <para>
/// There is no fallback to a local copy. A missing file raises <see cref="FileNotFoundException"/> naming the path.
/// </para>
/// </summary>
public static class QuranSource
{
    /// <summary>The environment variable that overrides the default folder.</summary>
    public const string EnvironmentVariable = "QURAN_SOURCE";

    /// <summary>The solution file that marks the root of this repository.</summary>
    private const string RepositoryMarker = "The Quran - Analytics.slnx";

    /// <summary>
    /// The root of this repository, found by walking up from the running assembly, then from the working directory.
    /// </summary>
    public static string RepositoryRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, RepositoryMarker)))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new DirectoryNotFoundException(
            $"Cannot locate the repository root (no {RepositoryMarker} above {AppContext.BaseDirectory}).");
    }

    /// <summary>
    /// The app repository's <c>resources/Quran</c> folder: the value of <c>QURAN_SOURCE</c> when it is set,
    /// otherwise <c>../The Quran/resources/Quran</c> next to this repository.
    /// </summary>
    public static string Folder()
    {
        var overridden = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(overridden))
            return Path.GetFullPath(overridden);
        return Path.GetFullPath(Path.Combine(RepositoryRoot(), "..", "The Quran", "resources", "Quran"));
    }

    /// <summary>
    /// The full path of a Quran file such as <c>quran_simple.txt</c> in <see cref="Folder"/>.
    /// Throws <see cref="FileNotFoundException"/> when it is missing, naming the path and the remedy.
    /// </summary>
    public static string Require(string fileName)
    {
        var path = Path.Combine(Folder(), fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException(
                $"Quran source not found: {path}\n" +
                "Check out the app repository next to this one (The Quran/resources/Quran), " +
                $"or set {EnvironmentVariable} to its resources/Quran folder.",
                path);
        return path;
    }
}
