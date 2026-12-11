using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Code19;

/// <summary>
/// Every checked claim of the matrix: the Code-19 facts (<see cref="PhysicalFacts"/>), the structure claims
/// (<see cref="StructureFacts"/>, G01–G10) and the word-count claims (<see cref="WordCountFacts"/>, W01–W17).
/// The claim matrix, the reports and the tests all read claims through this list.
/// </summary>
public static class ClaimChecks
{
    /// <summary>Runs every claim on <paramref name="q"/>, in the order the matrix reports them.</summary>
    public static List<FactResult> CheckAll(QuranText q)
    {
        ArgumentNullException.ThrowIfNull(q);
        return [.. PhysicalFacts.CheckAll(q), .. StructureFacts.CheckAll(q), .. WordCountFacts.CheckAll(q)];
    }
}
