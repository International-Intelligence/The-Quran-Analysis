namespace TheQuran.Analysis.Report;

/// <summary>
/// A paragraph style of the Word report: its style identifier, its Latin size and its weight and colour.
/// The size is in half-points, the unit Word stores (20 is 10 pt).
/// </summary>
/// <param name="StyleId">The style identifier in styles.xml.</param>
/// <param name="HalfPoints">Latin font size in half-points.</param>
/// <param name="Bold">True when the style is bold.</param>
/// <param name="Color">Hex colour without '#'.</param>
public sealed record WordTextFormat(string StyleId, int HalfPoints, bool Bold, string Color)
{
    /// <summary>Complex-script (Arabic) size: the Latin size plus three points.</summary>
    public int ArabicHalfPoints => HalfPoints + 6;
}
