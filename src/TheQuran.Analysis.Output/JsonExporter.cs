using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace TheQuran.Analysis.Output;

/// <summary>Serialises arbitrary objects to UTF-8 JSON preserving Arabic characters.</summary>
public static class JsonExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Serialise <paramref name="data"/> to <paramref name="path"/>.</summary>
    public static void WriteJson<T>(T data, string path)
        => File.WriteAllText(path, JsonSerializer.Serialize(data, Options), Encoding.UTF8);
}
