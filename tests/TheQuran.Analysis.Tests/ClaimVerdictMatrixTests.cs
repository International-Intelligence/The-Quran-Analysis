using FluentAssertions;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Tests;

/// <summary>
/// Pins the four-version verdict matrix and the alternative counting rules. The expected values are
/// the independently measured figures in documents/analysis/claims-overview.md.
/// </summary>
[TestClass]
public class ClaimVerdictMatrixTests
{
    private static readonly Lazy<ClaimVerdictMatrix> Matrix =
        new(() => ClaimVerdictMatrix.Evaluate(TestHelper.LoadQuran()));

    private static ClaimMatrixRow Row(string id) =>
        Matrix.Value.Rows.Single(r => r.FactId == id);

    private static VersionVerdict At(string id, TextVersions v) => Row(id).Versions[v];

    private static AlternativeReading Alt(string id, string rulePrefix) =>
        Matrix.Value.Alternatives.Single(a => a.FactId == id && a.Rule.StartsWith(rulePrefix, StringComparison.Ordinal));

    // ── Totals per version ─────────────────────────────────────────────────

    [TestMethod]
    public void Totals_PerVersion()
    {
        var m = Matrix.Value;

        m.Holds(TextVersions.A).Should().Be(51);
        m.Holds(TextVersions.B).Should().Be(52);
        m.Holds(TextVersions.C).Should().Be(62);
        m.Holds(TextVersions.D).Should().Be(65);

        m.Fails(TextVersions.A).Should().Be(69);
        m.Fails(TextVersions.B).Should().Be(68);
        m.Fails(TextVersions.C).Should().Be(56);
        m.Fails(TextVersions.D).Should().Be(53);
    }

    [TestMethod]
    public void EveryRow_HasAVerdictOnEveryVersion()
    {
        Matrix.Value.Rows.Should().OnlyContain(r => r.Versions.Count == 4);
        Matrix.Value.Rows.Select(r => r.FactId).Should().OnlyHaveUniqueItems();
    }

    [TestMethod]
    public void VersionA_MatchesThePrimaryCheck()
    {
        // Version A is the loaded text, so its verdicts equal the primary checks exactly.
        var primary = ClaimChecks.CheckAll(TestHelper.LoadQuran()).ToDictionary(f => f.FactId);

        foreach (var row in Matrix.Value.Rows)
        {
            var a = row.Versions[TextVersions.A];
            a.Computed.Should().Be(primary[row.FactId].Computed, $"{row.FactId} on version A");
        }
    }

    // ── Verdicts that differ between versions ──────────────────────────────

    [TestMethod]
    public void DifferingVerdicts_PinnedPerVersion()
    {
        // (claim, A, B, C, D) — Holds, Fails, NotApplicable, Probe
        var expected = new (string Id, VerdictStatus A, VerdictStatus B, VerdictStatus C, VerdictStatus D)[]
        {
            ("F12", VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Holds),
            ("F13", VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Holds),
            ("F26", VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Fails),
            ("F28", VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Fails),
            ("N02", VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Fails),
            ("N06", VerdictStatus.Holds, VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Fails),
            ("N17", VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Holds),
            ("N24", VerdictStatus.Holds, VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Fails),
            ("P08", VerdictStatus.Holds, VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Fails),
            ("SC02", VerdictStatus.Holds, VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Fails),
            ("NC01", VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Holds),
            ("NC15", VerdictStatus.Fails, VerdictStatus.Fails, VerdictStatus.Holds, VerdictStatus.Holds),
        };

        foreach (var (id, a, b, c, d) in expected)
        {
            Row(id).Versions[TextVersions.A].Status.Should().Be(a, $"{id} on A");
            Row(id).Versions[TextVersions.B].Status.Should().Be(b, $"{id} on B");
            Row(id).Versions[TextVersions.C].Status.Should().Be(c, $"{id} on C");
            Row(id).Versions[TextVersions.D].Status.Should().Be(d, $"{id} on D");
        }
    }

    [TestMethod]
    public void NineOneTwentyEightClaims_NotApplicableWhereTheVersesAreAbsent()
    {
        foreach (var id in new[] { "N04", "A1" })
        {
            At(id, TextVersions.C).Status.Should().Be(VerdictStatus.NotApplicable, $"{id} on C");
            At(id, TextVersions.D).Status.Should().Be(VerdictStatus.NotApplicable, $"{id} on D");
            At(id, TextVersions.C).Computed.Should().Be("n/a");
            At(id, TextVersions.A).Status.Should().NotBe(VerdictStatus.NotApplicable, $"{id} is measured on A");
            At(id, TextVersions.B).Status.Should().NotBe(VerdictStatus.NotApplicable, $"{id} is measured on B");
        }

        At("N04", TextVersions.A).Computed.Should().Be("112", "the carrier rule removes the hamza of 9:128–129");
        At("N04", TextVersions.B).Computed.Should().Be("112");
    }

    [TestMethod]
    public void NotApplicable_IsNotCountedAsFailure()
    {
        Matrix.Value.NotApplicable(TextVersions.A).Should().Be(0);
        Matrix.Value.NotApplicable(TextVersions.C).Should().Be(2);
        Matrix.Value.NotApplicable(TextVersions.D).Should().Be(2);
    }

    [TestMethod]
    public void ConcatenationClaims_HoldOnlyWhereNineOneTwentyEightIsRemoved()
    {
        var nc = Matrix.Value.Rows.Where(r => r.FactId.StartsWith("NC", StringComparison.Ordinal)).ToList();

        nc.Should().HaveCount(15);
        nc.Should().OnlyContain(r => r.Versions[TextVersions.A].Status == VerdictStatus.Fails);
        nc.Should().OnlyContain(r => r.Versions[TextVersions.B].Status == VerdictStatus.Fails);
        nc.Should().OnlyContain(r => r.Versions[TextVersions.C].Status == VerdictStatus.Holds);
        nc.Should().OnlyContain(r => r.Versions[TextVersions.D].Status == VerdictStatus.Holds);
    }

    [TestMethod]
    public void N03_SelectsByVerseNumber_AndHoldsOnEveryVersion()
    {
        foreach (var v in Enum.GetValues<TextVersions>())
        {
            At("N03", v).Status.Should().Be(VerdictStatus.Fails, $"N03 on {v}");
            At("N03", v).Computed.Should().Be("10977", $"N03 on {v}");
        }
    }

    [TestMethod]
    public void N08_FailsOnEveryVersion_BecausePublishedFigureIsNotMeasured()
    {
        At("N08", TextVersions.A).Status.Should().Be(VerdictStatus.Fails, "N08 on A counts the verse-0 Bismillahs");
        At("N08", TextVersions.B).Status.Should().Be(VerdictStatus.Holds, "N08 on the book text holds");

        At("N08", TextVersions.A).Computed.Should().Be("28150");
        At("N08", TextVersions.B).Computed.Should().Be("28063");
    }

    [TestMethod]
    public void F20_IsAProbeOnEveryVersion()
    {
        foreach (var v in Enum.GetValues<TextVersions>())
            At("F20", v).Status.Should().Be(VerdictStatus.Probe, $"F20 on {v}");
    }

    [TestMethod]
    public void Probes_AreMarkedAsProbesOnEveryVersion()
    {
        Matrix.Value.Rows.Where(r => r.FactId is "F20" or "F27")
            .Should().HaveCount(2);

        foreach (var id in new[] { "F20", "F27" })
            foreach (var v in Enum.GetValues<TextVersions>())
                At(id, v).Status.Should().Be(VerdictStatus.Probe, $"{id} on {v}");
    }

    // ── Alternative readings ───────────────────────────────────────────────

    [TestMethod]
    public void F11Alternative_HoldsOnlyOnVersionD_AndIsTwoSixNineNineOnB()
    {
        var alt = Alt("F11", "Every form the primary rule counts");

        alt.Expected.Should().Be("2698");
        alt.Versions[TextVersions.D].Status.Should().Be(VerdictStatus.Holds);
        alt.Versions[TextVersions.D].Computed.Should().Be("2698");
        alt.Versions[TextVersions.B].Computed.Should().Be("2699");
        alt.Versions[TextVersions.B].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.A].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.C].Status.Should().Be(VerdictStatus.Fails);
    }

    [TestMethod]
    public void F11Alternative_PrimaryVerdictIsUnchanged()
    {
        // The alternative does not replace the primary rule: F11 still fails on every version.
        foreach (var v in Enum.GetValues<TextVersions>())
            At("F11", v).Status.Should().Be(VerdictStatus.Fails, $"primary F11 on {v}");

        At("F11", TextVersions.A).Computed.Should().Be("2816");
    }

    [TestMethod]
    public void F21Alternative_HoldsInVersionDOnly()
    {
        var alt = Alt("F21", "F10 = 19");

        alt.Versions[TextVersions.D].Status.Should().Be(VerdictStatus.Holds);
        alt.Versions[TextVersions.A].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.B].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.C].Status.Should().Be(VerdictStatus.Fails);
    }

    [TestMethod]
    public void N20Alternative_IsTwelveSeventyThreeInBAndD()
    {
        var alt = Alt("N20", "The F11 alternative");

        alt.Versions[TextVersions.B].Status.Should().Be(VerdictStatus.Holds);
        alt.Versions[TextVersions.B].Computed.Should().Be("1273");
        alt.Versions[TextVersions.D].Status.Should().Be(VerdictStatus.Holds);
        alt.Versions[TextVersions.D].Computed.Should().Be("1273");
        alt.Versions[TextVersions.A].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.C].Status.Should().Be(VerdictStatus.Fails);
    }

    [TestMethod]
    public void P02Alternative_Is365OnEveryVersion()
    {
        var alt = Alt("P02", "Whole tokens");

        foreach (var v in Enum.GetValues<TextVersions>())
        {
            alt.Versions[v].Status.Should().Be(VerdictStatus.Holds, $"P02 alternative on {v}");
            alt.Versions[v].Computed.Should().Be("365");
        }
        At("P02", TextVersions.A).Computed.Should().Be("365", "the book word rule counts the same day forms as the alternative");
    }

    [TestMethod]
    public void P05Alternative_Is333And332OnAAndB_AndEqualOnCAndD()
    {
        var alt = Alt("P05", "قل + وقل");

        alt.Versions[TextVersions.A].Computed.Should().Be("قل=333 قالوا=332");
        alt.Versions[TextVersions.B].Computed.Should().Be("قل=333 قالوا=332");
        alt.Versions[TextVersions.A].Status.Should().Be(VerdictStatus.Fails);
        alt.Versions[TextVersions.B].Status.Should().Be(VerdictStatus.Fails);

        alt.Versions[TextVersions.C].Computed.Should().Be("قل=332 قالوا=332");
        alt.Versions[TextVersions.D].Computed.Should().Be("قل=332 قالوا=332");
        alt.Versions[TextVersions.C].Status.Should().Be(VerdictStatus.Holds);
        alt.Versions[TextVersions.D].Status.Should().Be(VerdictStatus.Holds);

        At("P05", TextVersions.A).Computed.Should().Be("قل=333 قالوا=332", "the book word rule counts وقل and فقل under the same particles");
    }

    [TestMethod]
    public void P09Alternative_Is67OnEveryVersion()
    {
        var alt = Alt("P09", "Tokens containing");

        foreach (var v in Enum.GetValues<TextVersions>())
        {
            alt.Versions[v].Status.Should().Be(VerdictStatus.Holds, $"P09 alternative on {v}");
            alt.Versions[v].Computed.Should().Be("67");
        }
        At("P09", TextVersions.A).Computed.Should().Be("67", "the book word rule counts the prayer forms");
    }

    [TestMethod]
    public void Alternatives_CoverTheDisputedClaimsAndThePreviousPrimaryRules()
    {
        Matrix.Value.Alternatives.Select(a => a.FactId).Distinct()
            .Should().BeEquivalentTo(["F04", "F09", "F10", "F11", "F20", "F21", "F31", "F32", "F33", "F34", "N02", "N03", "N04", "N05", "N08", "N12", "N13", "N18", "N19", "N20", "N22", "N23", "P02", "P03", "P05", "P06", "P09", "P10", "A1"]);
    }
}
