using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Report;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Table widths and the null-model sentence of the Word report. The table widths are the A4 content width in
/// points (595 pt page less two 51 pt margins), the same proportions the Word tables use in twips.
/// </summary>
[TestClass]
public class ReportLayoutTests
{
    private const float ContentWidth = 595f - 2 * 51f;

    [TestMethod]
    public void TableColumns_Widths_SumToTheContentWidth()
    {
        var widths = TableColumns.Widths([3f, 1f, 2.5f, 1.5f], ContentWidth);

        widths.Sum().Should().BeApproximately(ContentWidth, 0.001f);
        widths.Should().AllSatisfy(w => w.Should().BeGreaterThan(0f));
    }

    [TestMethod]
    public void TableColumns_Widths_AreProportionalToTheWeights()
    {
        var widths = TableColumns.Widths([1f, 3f], 400f);

        widths[0].Should().BeApproximately(100f, 0.001f);
        widths[1].Should().BeApproximately(300f, 0.001f);
    }

    [TestMethod]
    public void TableColumns_Widths_NoColumnExceedsTheContentWidth()
    {
        var widths = TableColumns.Widths([1f, 1f, 1f, 1f, 1f, 1f], ContentWidth);

        widths.Should().AllSatisfy(w => w.Should().BeLessThanOrEqualTo(ContentWidth));
    }

    [TestMethod]
    public void TableColumns_Widths_RejectsEmptyAndNonPositiveWeights()
    {
        Action empty = () => TableColumns.Widths([], ContentWidth);
        Action zero = () => TableColumns.Widths([1f, 0f], ContentWidth);

        empty.Should().Throw<ArgumentException>();
        zero.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void NullModelIntro_SaysTheRunCount_WhenItIsNotTheCommittedFigure()
    {
        var report = new PermutationTest.Report(
            Runs: 500, Sets: Array.Empty<PermutationTest.SetResult>(), ObservedTotal: 5, NullMean: 4.1, PValue: 0.2);

        ReportText.NullModelIntro(report).Should().Contain("These figures come from 500 runs");
    }

    [TestMethod]
    public void NullModelIntro_DoesNotSayIt_ForTheCommittedRunCount()
    {
        var report = new PermutationTest.Report(
            Runs: 10_000, Sets: Array.Empty<PermutationTest.SetResult>(), ObservedTotal: 5, NullMean: 4.1, PValue: 0.2);

        ReportText.NullModelIntro(report).Should().NotContain("These figures come from");
    }
}
