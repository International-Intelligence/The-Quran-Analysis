using FluentAssertions;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins how the four text versions are derived from the loaded text. Each version is a removal
/// of verse-0 Bismillahs, of 9:128–129, or of both, and the verse counts follow from that.
/// </summary>
[TestClass]
public class TextVersionsTests
{
    [TestMethod]
    public void VerseCounts_MatchTheFourVersions()
    {
        var texts = ClaimVerdictMatrix.DeriveAll(TestHelper.LoadQuran());

        texts[TextVersions.A].TotalVerseCount.Should().Be(6348);
        texts[TextVersions.B].TotalVerseCount.Should().Be(6236);
        texts[TextVersions.C].TotalVerseCount.Should().Be(6346);
        texts[TextVersions.D].TotalVerseCount.Should().Be(6234);
    }

    [TestMethod]
    public void VersionA_IsTheLoadedTextItself()
    {
        var loaded = TestHelper.LoadQuran();

        TextVersionFactory.Derive(loaded, TextVersions.A).Should().BeSameAs(loaded);
    }

    [TestMethod]
    public void BismillahRemoval_LeavesOnlyNumberedVerses()
    {
        var b = TextVersionFactory.Derive(TestHelper.LoadQuran(), TextVersions.B);

        b.AllVerses.Should().OnlyContain(v => v.Number > 0, "every verse-0 Bismillah is removed");
        b.TotalVerseCount.Should().Be(b.NumberedVerseCount);
    }

    [TestMethod]
    public void NineOneTwentyEightRemoval_RemovesOnlyTheTwoVerses()
    {
        var loaded = TestHelper.LoadQuran();
        var c = TextVersionFactory.Derive(loaded, TextVersions.C);

        TextVersionFactory.HasNine128To129(loaded).Should().BeTrue();
        TextVersionFactory.HasNine128To129(c).Should().BeFalse();
        c[9].Select(v => v.Number).Should().NotContain(128).And.NotContain(129);
        c[9].Count.Should().Be(loaded[9].Count - 2);

        // Nothing else moves: sura 10 and the Bismillahs are untouched.
        c[10].Count.Should().Be(loaded[10].Count);
        c.AllVerses.Count(v => v.Number == 0).Should().Be(loaded.AllVerses.Count(v => v.Number == 0));
    }

    [TestMethod]
    public void FlagsMatchTheDefinitions()
    {
        TextVersionFactory.WithoutBismillahs(TextVersions.A).Should().BeFalse();
        TextVersionFactory.WithoutBismillahs(TextVersions.B).Should().BeTrue();
        TextVersionFactory.WithoutBismillahs(TextVersions.C).Should().BeFalse();
        TextVersionFactory.WithoutBismillahs(TextVersions.D).Should().BeTrue();

        TextVersionFactory.WithoutNine128To129(TextVersions.A).Should().BeFalse();
        TextVersionFactory.WithoutNine128To129(TextVersions.B).Should().BeFalse();
        TextVersionFactory.WithoutNine128To129(TextVersions.C).Should().BeTrue();
        TextVersionFactory.WithoutNine128To129(TextVersions.D).Should().BeTrue();
    }
}
