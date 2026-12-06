namespace TheQuran.Analysis.Code19;

/// <summary>
/// The verdict of one claim on one text version. <see cref="NotApplicable"/> is not a failure:
/// the claim's subject (for example 9:128–129) is absent from that version, so nothing is measured.
/// </summary>
public enum VerdictStatus
{
    /// <summary>The measured value satisfies the claim.</summary>
    Holds = 0,
    /// <summary>The measured value does not satisfy the claim.</summary>
    Fails = 1,
    /// <summary>The claim's subject is absent from this version; the claim is not evaluated.</summary>
    NotApplicable = 2,
    /// <summary>A measurement recorded for reference that asserts nothing.</summary>
    Probe = 3,
}
