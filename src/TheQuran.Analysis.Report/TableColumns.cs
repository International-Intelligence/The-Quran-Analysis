namespace TheQuran.Analysis.Report;

/// <summary>Turns relative column weights into widths that fill the content width exactly.</summary>
public static class TableColumns
{
    /// <summary>The width of each column; the widths sum to <paramref name="contentWidth"/>.</summary>
    public static float[] Widths(float[] weights, float contentWidth)
    {
        ArgumentNullException.ThrowIfNull(weights);
        if (weights.Length == 0) throw new ArgumentException("At least one column is required.", nameof(weights));
        if (weights.Any(w => w <= 0)) throw new ArgumentException("Column weights must be positive.", nameof(weights));

        float total = weights.Sum();
        return weights.Select(w => contentWidth * w / total).ToArray();
    }
}
