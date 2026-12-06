namespace TheQuran.Analysis.Report;

/// <summary>Where an alternative reading comes from.</summary>
public enum ReportAlternativeKind
{
    /// <summary>A disputed reading of the claim's own wording (for example a word list).</summary>
    Disputed = 0,

    /// <summary>The primary rule the engine used before the book method was adopted.</summary>
    PreviousPrimary = 1,

    /// <summary>The hamza rule the engine used before the carrier rule was adopted.</summary>
    PreviousHamza = 2,
}
