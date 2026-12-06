using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// The four null-model runs the report shows: the primary book letter reader on version B, and the
/// comparisons with the default letter reader on version B and with both readers on version A.
/// </summary>
/// <param name="BookVersionB">Primary: book letters on version B.</param>
/// <param name="DefaultVersionB">Comparison: default letters on version B.</param>
/// <param name="DefaultVersionA">Comparison: default letters on version A as loaded.</param>
/// <param name="BookVersionA">Comparison: book letters on version A as loaded.</param>
public sealed record NullModelSet(
    PermutationTest.Report BookVersionB,
    PermutationTest.Report DefaultVersionB,
    PermutationTest.Report DefaultVersionA,
    PermutationTest.Report BookVersionA);
