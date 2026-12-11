namespace TheQuran.Analysis.Report;

/// <summary>The script of a run of text. Arabic runs are drawn right-to-left with the Arabic font.</summary>
public enum InlineKind
{
    /// <summary>Latin, digits and punctuation.</summary>
    Latin = 0,

    /// <summary>Arabic script, including diacritics.</summary>
    Arabic = 1,
}
