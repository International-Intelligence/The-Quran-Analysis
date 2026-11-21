using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Grid;
using TheQuran.Analysis.Code19;

namespace TheQuran.Analysis.Report;

/// <summary>
/// Renders the Code-19 verdict report with the Syncfusion PDF library.
/// Arabic is drawn with Amiri and laid out right-to-left via
/// <see cref="PdfStringFormat.TextDirection"/>.
/// </summary>
public sealed class VerdictReport
{
    // ── Colours ────────────────────────────────────────────────────────────
    private static readonly PdfColor Accent = Hex("#1F4E79");
    private static readonly PdfColor Ink = Hex("#1A1A1A");
    private static readonly PdfColor Muted = Hex("#5F6B73");
    private static readonly PdfColor Rule = Hex("#D5DBE0");
    private static readonly PdfColor PassBg = Hex("#E8F5EC");
    private static readonly PdfColor PassFg = Hex("#1D6B34");
    private static readonly PdfColor FailBg = Hex("#FDECEB");
    private static readonly PdfColor FailFg = Hex("#A3281F");
    private static readonly PdfColor ProbeBg = Hex("#F0F2F4");
    private static readonly PdfColor SoftBg = Hex("#F7F9FB");
    private static readonly PdfColor ArabicInk = Hex("#243B53");

    // ── Fonts ──────────────────────────────────────────────────────────────
    private readonly PdfFont _body;
    private readonly PdfFont _small;
    private readonly PdfFont _smallBold;
    private readonly PdfFont _tiny;
    private readonly PdfFont _tinyBold;
    private readonly PdfFont _h1;
    private readonly PdfFont _h2;
    private readonly PdfFont _title;
    private readonly PdfFont _subtitle;
    private readonly PdfFont _stat;
    private readonly PdfFont _arabic;
    private readonly PdfFont _arabicTrans;

    // ── Layout ─────────────────────────────────────────────────────────────
    private const float MarginX = 51f;      // 18 mm
    private const float MarginTop = 51f;
    private const float MarginBottom = 51f;
    private const float Gap = 6f;

    private readonly IReadOnlyList<FactResult> _facts;
    private readonly IReadOnlyList<FactResult> _asserted;
    private readonly ClaimEdition _edition;
    private readonly string _docTitle;
    private readonly string _docSubtitle;
    private readonly (string Heading, string Text)[] _findings;
    private readonly (string Heading, string Text)[] _caveats;
    private readonly PermutationTest.Report? _permutation;
    private PdfDocument _doc = null!;
    private PdfPage _page = null!;
    private PdfGraphics _g = null!;
    private float _y;
    private int _pageNumber;

    public VerdictReport(
        ClaimEdition edition,
        IReadOnlyList<FactResult> allFacts,
        string fontDir,
        PermutationTest.Report? permutation = null)
    {
        _edition = edition;
        _facts = ClaimSets.For(edition, allFacts);
        _asserted = _facts.Where(f => f.IsAssertion).ToList();
        _permutation = permutation;

        (_docTitle, _docSubtitle, _findings, _caveats) = edition == ClaimEdition.Khalifa
            ? KhalifaCopy()
            : ProjectCopy();

        _body = new PdfStandardFont(PdfFontFamily.Helvetica, 9.6f);
        _small = new PdfStandardFont(PdfFontFamily.Helvetica, 8f);
        _smallBold = new PdfStandardFont(PdfFontFamily.Helvetica, 8f, PdfFontStyle.Bold);
        _tiny = new PdfStandardFont(PdfFontFamily.Helvetica, 7.2f);
        _tinyBold = new PdfStandardFont(PdfFontFamily.Helvetica, 7.2f, PdfFontStyle.Bold);
        _h1 = new PdfStandardFont(PdfFontFamily.Helvetica, 15f, PdfFontStyle.Bold);
        _h2 = new PdfStandardFont(PdfFontFamily.Helvetica, 11.5f, PdfFontStyle.Bold);
        _title = new PdfStandardFont(PdfFontFamily.Helvetica, 25f, PdfFontStyle.Bold);
        _subtitle = new PdfStandardFont(PdfFontFamily.Helvetica, 11.5f);
        _stat = new PdfStandardFont(PdfFontFamily.Helvetica, 30f, PdfFontStyle.Bold);

        var regular = File.ReadAllBytes(Path.Combine(fontDir, "Amiri-Regular.ttf"));
        _arabic = new PdfTrueTypeFont(new MemoryStream(regular), 16.5f);
        _arabicTrans = new PdfTrueTypeFont(new MemoryStream(regular), 9.2f);
    }

    public int Passing => _asserted.Count(f => f.Passes);
    public int Failing => _asserted.Count - Passing;

    private float PageWidth => _doc.PageSettings.Size.Width;
    private float ContentWidth => PageWidth - 2 * MarginX;
    private float PageBottom => _doc.PageSettings.Size.Height - MarginBottom;

    public void Generate(string path)
    {
        using var doc = new PdfDocument();
        _doc = doc;

        TitleSection();
        if (_edition == ClaimEdition.Khalifa) VersesSection();
        SummarySection();
        ClaimTablesSection();
        ReferenceIndexSection();
        MethodSection();

        using var fs = File.Create(path);
        doc.Save(fs);
    }

    // ── Page plumbing ──────────────────────────────────────────────────────

    private void NewPage()
    {
        _page = _doc.Pages.Add();
        _g = _page.Graphics;
        _pageNumber++;
        _y = MarginTop;

        if (_pageNumber > 1)
        {
            _g.DrawLine(new PdfPen(Rule, 0.5f), MarginX, MarginTop - 14, PageWidth - MarginX, MarginTop - 14);
            _g.DrawString("Code-19 claims — verdict report", _tiny, new PdfSolidBrush(Muted),
                new PointF(MarginX, MarginTop - 26));
            DrawRight("The Quran · analysis engine", _tiny, Muted, MarginTop - 26);
        }

        float footerY = _doc.PageSettings.Size.Height - 30;
        _g.DrawLine(new PdfPen(Rule, 0.5f), MarginX, footerY, PageWidth - MarginX, footerY);
        _g.DrawString($"Generated {DateTime.Today:dd MMMM yyyy}", _tiny, new PdfSolidBrush(Muted),
            new PointF(MarginX, footerY + 6));
        DrawRight($"Page {_pageNumber}", _tiny, Muted, footerY + 6);
    }

    private void EnsureSpace(float height)
    {
        if (_y + height > PageBottom)
            NewPage();
    }

    private void DrawRight(string text, PdfFont font, PdfColor color, float y)
    {
        var size = font.MeasureString(text);
        _g.DrawString(text, font, new PdfSolidBrush(color),
            new PointF(PageWidth - MarginX - size.Width, y));
    }

    private void Paragraph(string text, PdfFont font, PdfColor color, float width, float gapAfter = Gap)
    {
        var layout = new PdfStringFormat { LineSpacing = 1.18f, WordWrap = PdfWordWrapType.Word };
        var size = font.MeasureString(text, new SizeF(width, 0), layout);
        EnsureSpace(size.Height + 4);
        _g.DrawString(text, font, new PdfSolidBrush(color),
            new RectangleF(MarginX, _y, width, size.Height), layout);
        _y += size.Height + gapAfter;
    }

    private void Heading(string text, PdfFont font, float gapBefore, float gapAfter)
    {
        var size = font.MeasureString(text);
        EnsureSpace(size.Height + gapBefore + gapAfter + 4);
        _y += gapBefore;
        _g.DrawString(text, font, new PdfSolidBrush(Accent), new PointF(MarginX, _y));
        _y += size.Height + gapAfter;
    }

    // ── Sections ───────────────────────────────────────────────────────────

    private void TitleSection()
    {
        NewPage();
        _y += 40;

        _g.DrawString(_docTitle, _title, new PdfSolidBrush(Accent), new PointF(MarginX, _y));
        _y += _title.Height + 8;
        _g.DrawString(_docSubtitle, _subtitle, new PdfSolidBrush(Muted), new PointF(MarginX, _y));
        _y += _subtitle.Height + 26;

        float colWidth = ContentWidth / 2;
        DrawCentred(Passing.ToString(), _stat, PassFg, MarginX, colWidth);
        DrawCentred("claims hold", _body, Muted, MarginX, colWidth, _stat.Height + 2);
        DrawCentred(Failing.ToString(), _stat, FailFg, MarginX + colWidth, colWidth);
        DrawCentred("claims fail", _body, Muted, MarginX + colWidth, colWidth, _stat.Height + 2);
        _y += _stat.Height + _body.Height + 12;

        _g.DrawLine(new PdfPen(Rule, 0.5f), MarginX, _y, PageWidth - MarginX, _y);
        _y += 14;

        Paragraph(
            $"{_asserted.Count} claims were checked. One further probe records a measurement "
            + "without asserting anything and is excluded from these totals.", _body, Ink, ContentWidth);

        Heading("What this document is", _h2, 8, 4);
        Paragraph(_edition == ClaimEdition.Khalifa
            ? "These are the claims Rashad Khalifa published as the mathematical proof of the "
              + "Quran's divine origin. They are measured here against quran_simple.txt, a "
              + "6348-verse Ḥafṣ text (6236 numbered verses plus 112 unnumbered Bismillahs stored "
              + "as verse 0) — not against Khalifa's own modified edition. Each claim is reported "
              + "with its source reference, the value it expects, the value actually measured, and "
              + "a verdict. Nothing is rounded in favour of the claim."
            : "These are the findings this project originated while searching the text, together "
              + "with the site and claim-sheet claims transcribed for comparison. They are measured "
              + "against quran_simple.txt, a 6348-verse Ḥafṣ text (6236 numbered verses plus 112 "
              + "unnumbered Bismillahs stored as verse 0). Each claim is reported with its source "
              + "reference, the value it expects, the value actually measured, and a verdict.",
            _body, Ink, ContentWidth);

        Heading("How to read the verdicts", _h2, 8, 4);
        Paragraph(
            "HOLDS — the measured value satisfies the claim as stated. "
            + "FAILS — it does not. "
            + "PROBE — a measurement recorded for reference, asserting nothing.", _body, Ink, ContentWidth);
        Paragraph(_edition == ClaimEdition.Khalifa
            ? "The Reference column gives the Quran passage the claim turns on. Q is the Quran "
              + "(sura:ayah); Khalifa App. 1 is Appendix 1 of Rashad Khalifa's translation, where "
              + "the numbered facts are set out."
            : "The Reference column gives the Quran passage the claim turns on, or the source it "
              + "is taken from. Q is the Quran (sura:ayah); Site is the reproducible-miracle site; "
              + "PDF is the circulated claim sheet the P-series was transcribed from.",
            _body, Ink, ContentWidth);
        Paragraph(_edition == ClaimEdition.Khalifa
            ? "A failure is not always a refutation of the underlying idea. Several failures turn "
              + "on the text edition rather than on arithmetic: the simple-clean text writes الإنسان "
              + "with an explicit alef where the ʿUthmānī rasm uses a dagger alef, which shifts "
              + "Sura 96's letter counts by three. Khalifa worked from his own modified edition, so "
              + "a claim that fails here may still hold in his. Those claims are marked "
              + "edition-sensitive and discussed in the caveats."
            : "A failure is not always a refutation of the underlying idea. Some failures turn on "
              + "the text edition rather than on arithmetic, notably the abjad claims, which depend "
              + "on how the script is normalised. Those are discussed in the caveats.",
            _body, Ink, ContentWidth);
    }

    private void DrawCentred(string text, PdfFont font, PdfColor color, float x, float width,
                             float yOffset = 0)
    {
        var size = font.MeasureString(text);
        _g.DrawString(text, font, new PdfSolidBrush(color),
            new PointF(x + (width - size.Width) / 2, _y + yOffset));
    }

    private void VersesSection()
    {
        NewPage();
        Heading("The verses the claims rest on", _h1, 0, 6);
        Paragraph(
            "Four passages carry most of the argument. They are quoted here in the Arabic of the "
            + "analysed text, with the translation used by the project.", _body, Ink, ContentWidth);

        ArabicBox("بسم الله الرحمن الرحيم",
            "In the name of God, the Compassionate, the Merciful.",
            "Q 1:1 — the Bismillah, 19 letters");
        ArabicBox("عليها تسعة عشر", "Over it are nineteen.", "Q 74:30 — the word 'nineteen'");
        ArabicBox("الم", "A, L, M.", "Q 2:1 — the muqattaʿāt, opening Sura 2");
        ArabicBox("عسق", "Ain, Sin, Qaf.", "Q 42:2 — the muqattaʿāt, opening Sura 42");

        Heading("The two verses claim A1 is about", _h2, 12, 4);
        Paragraph(
            "The claim is that these two verses were added to Sura 9. They are quoted in full so "
            + "the reader can judge the letter counts the claim depends on.", _body, Ink, ContentWidth);

        ArabicBox("لقد جاءكم رسول من أنفسكم عزيز عليه ما عنتم حريص عليكم بالمؤمنين رءوف رحيم",
            "A messenger has come to you from among yourselves; grievous to him is your burden; "
            + "he is full of concern for you, compassionate and merciful to the believers.",
            "Q 9:128");
        ArabicBox("فإن تولوا فقل حسبي الله لا إله إلا هو عليه توكلت وهو رب العرش العظيم",
            "But if they turn away, say: God is sufficient for me; there is no god but He; "
            + "in Him I put my trust, and He is the Lord of the Mighty Throne.",
            "Q 9:129");
    }

    private void ArabicBox(string arabic, string translation, string reference)
    {
        const float pad = 8;
        float innerWidth = ContentWidth - pad * 2 - 4;

        var refSize = _smallBold.MeasureString(reference);
        var transLayout = new PdfStringFormat { LineSpacing = 1.15f, WordWrap = PdfWordWrapType.Word };
        var transSize = _arabicTrans.MeasureString(translation, new SizeF(innerWidth, 0), transLayout);
        var arabicSize = _arabic.MeasureString(arabic);

        float boxHeight = pad + refSize.Height + 4 + arabicSize.Height + 6 + transSize.Height + pad;
        EnsureSpace(boxHeight + 8);

        _g.DrawRectangle(new PdfSolidBrush(SoftBg), new RectangleF(MarginX, _y, ContentWidth, boxHeight));
        _g.DrawRectangle(new PdfSolidBrush(Accent), new RectangleF(MarginX, _y, 2.6f, boxHeight));

        float y = _y + pad;
        _g.DrawString(reference, _smallBold, new PdfSolidBrush(Accent), new PointF(MarginX + pad + 2, y));
        y += refSize.Height + 4;

        var rtl = new PdfStringFormat { TextDirection = PdfTextDirection.RightToLeft };
        _g.DrawString(arabic, _arabic, new PdfSolidBrush(ArabicInk),
            new RectangleF(MarginX + pad + 2, y, innerWidth, arabicSize.Height), rtl);
        y += arabicSize.Height + 6;

        _g.DrawString(translation, _arabicTrans, new PdfSolidBrush(Ink),
            new RectangleF(MarginX + pad + 2, y, innerWidth, transSize.Height), transLayout);

        _y += boxHeight + 8;
    }

    private void SummarySection()
    {
        NewPage();
        Heading("Summary", _h1, 0, 6);

        DrawTable(
            ["Claims", "Hold", "Fail", "Pass rate"],
            [[_asserted.Count.ToString(), Passing.ToString(), Failing.ToString(),
              $"{Passing * 100.0 / _asserted.Count:F0}%"]],
            [3f, 1f, 1f, 1.2f]);

        Heading("By claim family", _h2, 12, 4);
        DrawTable(
            ["Family", "Claims", "Hold", "Fail", "Pass rate"],
            Families(_asserted)
                .Select(g => new[]
                {
                    g.Title, g.Facts.Count.ToString(),
                    g.Facts.Count(f => f.Passes).ToString(),
                    g.Facts.Count(f => !f.Passes).ToString(),
                    $"{g.Facts.Count(f => f.Passes) * 100.0 / g.Facts.Count:F0}%",
                }).ToList(),
            [3.4f, 1f, 1f, 1f, 1.2f]);

        Heading("By tier and layer", _h2, 12, 4);
        Paragraph(
            "Tier separates claims that follow from the two root axioms (114 suras, a 19-letter "
            + "Bismillah) from those that require actually counting the text. Layer is the dimension "
            + "measured.", _body, Ink, ContentWidth);
        DrawTable(
            ["Dimension", "Claims", "Hold", "Fail", "Pass rate"],
            ClaimSets.Dimensions(_asserted)
                .Select(d => new[]
                {
                    d.Label, d.Facts.Count.ToString(),
                    d.Facts.Count(f => f.Passes).ToString(),
                    d.Facts.Count(f => !f.Passes).ToString(),
                    $"{d.Facts.Count(f => f.Passes) * 100.0 / d.Facts.Count:F0}%",
                }).ToList(),
            [3.4f, 1f, 1f, 1f, 1.2f]);

        Heading("The findings that matter", _h1, 14, 6);
        foreach (var (heading, text) in _findings)
        {
            Heading(heading, _h2, 4, 3);
            Paragraph(text, _body, Ink, ContentWidth);
        }

        EvidenceSection();
    }

    /// <summary>
    /// The second verdict axis: what a pass actually establishes. This is the section that
    /// separates "the number is divisible" from "the claim is validated".
    /// </summary>
    private void EvidenceSection()
    {
        Heading("What the verdicts actually establish", _h1, 16, 6);
        Paragraph(
            "A claim can be arithmetically true and still prove nothing. Any letter in any sura "
            + "has a 1-in-19 chance of landing on a multiple by accident, and a search over "
            + "thousands of combinations will find hits by construction. This section records what "
            + "a pass establishes, separately from whether the arithmetic holds.",
            _body, Ink, ContentWidth);

        var classes = Enum.GetValues<EvidenceClass>()
            .Select(c => (Class: c, Facts: _facts.Where(f => EvidenceClassifier.Classify(f, _facts) == c).ToList()))
            .Where(x => x.Facts.Count > 0)
            .ToList();

        DrawTable(
            ["Evidence class", "Claims", "Hold", "What it means"],
            classes.Select(c => new[]
            {
                EvidenceClassifier.Label(c.Class),
                c.Facts.Count.ToString(),
                c.Facts.Count(f => f.Passes).ToString(),
                EvidenceMeaning(c.Class),
            }).ToList(),
            [2.2f, 1f, 1f, 6f]);

        // The permutation result, when available, is the strongest single piece of evidence.
        if (_permutation is not null && _edition == ClaimEdition.Khalifa)
        {
            Heading("The null-model test", _h2, 12, 4);
            Paragraph(
                "Each run replaces every letter of every counted sura with one drawn from the "
                + "corpus-wide letter distribution, keeping sura lengths, then recounts every "
                + "initial set. This varies the per-sura counts, which merely shuffling the letters "
                + "cannot do. The question is whether the real text produces more divisible sets "
                + "than a text with the same letter statistics.",
                _body, Ink, ContentWidth);

            var p = _permutation;
            DrawTable(
                ["Measure", "Value"],
                [
                    ["Divisible sets in the real text", $"{p.ObservedTotal} of 29"],
                    ["Mean under the null model", $"{p.NullMean:F2} of 29"],
                    ["p-value", $"{p.PValue:F4}"],
                    ["Significant at 0.05?", p.Significant ? "yes" : "no"],
                ],
                [4f, 2f]);

            Paragraph(
                p.Significant
                    ? "The real text produces more divisible sets than the null model, and the "
                      + "difference is unlikely to be chance. The placement of the initials would "
                      + "then be evidence of design rather than of counting."
                    : $"The real text produces {p.ObservedTotal} divisible sets against a null mean "
                      + $"of {p.NullMean:F2} — more than chance, but p = {p.PValue:F4} does not reach "
                      + "the conventional 0.05 threshold. The result is suggestive, not established. "
                      + "Note also that the null model is conservative: it destroys the language's "
                      + "own letter clustering, so some of the excess may be linguistic rather than "
                      + "deliberate.",
                _body, Ink, ContentWidth);
        }
    }

    private static string EvidenceMeaning(EvidenceClass cls) => cls switch
    {
        EvidenceClass.PreRegistered => "Follows from the text's own structure; no search space to correct for.",
        EvidenceClass.Selected => "One hit from a large family; consistent with chance once the number of chances is counted.",
        EvidenceClass.BelowChance => "Its family produces fewer hits than random text would.",
        EvidenceClass.Unreproducible => "The published input cannot be derived from this text under any consistent rule.",
        _ => "Recorded for reference; asserts nothing.",
    };

    private IEnumerable<(string Title, IReadOnlyList<FactResult> Facts)> Families(
        IReadOnlyList<FactResult> facts) =>
        ClaimSets.FamiliesOf(_edition).Select(f =>
        {
            var subset = facts.Where(x => ClaimSets.Of(_edition, x.FactId) == f.Key).ToList();
            return (f.Title, (IReadOnlyList<FactResult>)subset);
        }).Where(g => g.Item2.Count > 0);

    // ── Edition copy ───────────────────────────────────────────────────────

    private static (string Title, string Subtitle,
                    (string, string)[] Findings, (string, string)[] Caveats) KhalifaCopy() => (
        "Khalifa's Code-19 Claims",
        "Rashad Khalifa's published claims, measured against the Ḥafṣ text we hold",
        [
            ("The 9:128–129 thesis does not hold",
             "Khalifa's system rests on the claim that 9:128–129 were added to the Quran. Three of "
             + "its five sub-checks pass, but the two that matter do not: the famous '1273' proof "
             + "measures 1001 on our text, and removing the two verses breaks three of the fourteen "
             + "syndrome constraints. The letter volumes that do survive survive because they are "
             + "volume-based, not because they single out these two verses."),
            ("The muqattaʿāt sets fail — and his alef count cannot be reproduced",
             "Six of the seven initial-letter claims (F29–F34) fail, and no counting convention "
             + "rescues them. The reason is now traceable: Khalifa states Sura 2 has 4502 alefs, "
             + "3202 lams and 2195 meems. Our text gives 2195 meems exactly and 3205 lams — off by "
             + "three — but 4927 alefs, off by 425. Since lam and meem reproduce, the text is "
             + "essentially his; the alef figure cannot be derived from any combination of the alef "
             + "forms in the Ḥafṣ text. The other sets (ALR, ALMR, ALMSS, KHYAS, THSM) fail for the "
             + "same reason. Only F26 (ح+م) holds."),
            ("The Bismillah facts hold",
             "The claims built directly on the 19-letter Bismillah — F01, F19, F22, N10, N11 and "
             + "the abjad values of واحد, عشر and سبعة — hold. These are the axiom-derived core: "
             + "they follow from 114 suras and a 19-letter opening, and they are the part of the "
             + "system that does not depend on the edition."),
        ],
        [
            ("Khalifa measured a different text",
             "Khalifa worked from his own edition, which removes 9:128–129 and alters spellings. "
             + "Comparing his published figures with a Ḥafṣ text is comparing two different books. "
             + "A claim failing here may still be true of his edition — and the reverse. The "
             + "edition-sensitive claims are marked in the engine."),
            ("Edition-sensitive failures",
             "F03, F04, F07, F17 and FX10 turn on orthography and word boundaries. The simple-clean "
             + "text splits ما لم in 96:5 and writes الإنسان with an explicit alef; the ʿUthmānī "
             + "rasm does neither. These would need a rasm-faithful text to settle."),
            ("Counting-rule dependence",
             "F11, F12, F13 and F21 depend on whether prefixed forms (بالله, للرحمن) count. The "
             + "engine counts them; Khalifa did not. The rules are now explicit and tested: the "
             + "oath particle تالله, the verb يضلله and the interrogative ابالله are excluded from "
             + "الله, and رحمن counts only its three nominal forms, not the verbs وارحمنا and رحمنا."),
            ("What a pass proves",
             "A pass means the measured value satisfies the claim on this text. It does not "
             + "establish that the claim was not found by searching — only that it is true of the "
             + "text as measured."),
        ]);

    private static (string Title, string Subtitle,
                    (string, string)[] Findings, (string, string)[] Caveats) ProjectCopy() => (
        "Our Code-19 Findings",
        "Claims originated by this project, measured against the Ḥafṣ text we hold",
        [
            ("All fifteen concatenations fail",
             "NC01–NC15 are purely structural — they depend on verse counts, not on letters — so "
             + "they are edition-independent. Every one fails, with remainders from 1 to 18. This "
             + "is the strongest evidence against the whole-number style of claim, and it is the "
             + "clearest result the project produced."),
            ("The word and letter counts mostly hold",
             "The N-series fares better than the rest: N02–N09, N12–N16 and N19–N25 hold. These "
             + "are direct measurements of the text, and the ones that pass do so without any "
             + "adjustment. The failures are concentrated in the abjad claims (N22, N23) and in "
             + "single-letter counts on short suras (N17, N18)."),
            ("The site and claim-sheet claims mostly fail",
             "Of the sixteen transcribed claims, only six hold: SC02, SC04, SC05, SC06, P04 and "
             + "P07. The calendar-word claims (P02, P03) and the prayer counts (P09, P10) do not "
             + "survive honest counting — they need ad-hoc exclusion lists to approach their "
             + "targets, which is a sign the claim does not hold."),
        ],
        [
            ("The probability estimate is not evidence",
             "The engine prints (1/19)^n as an upper bound on improbability. It is misleading: "
             + "these claims were selected from a far larger search space, and the engine's own "
             + "null-model ratios show several families producing fewer multiples of 19 than "
             + "chance would give (letter × single sura 0.74, letter × named group 0.60)."),
            ("Abjad failures are normalisation-dependent",
             "N22 and N23 turn on how the script is normalised — alef variants, ta marbuta, "
             + "hamza. A different normalisation would give different totals. These claims are "
             + "the least robust in the set."),
            ("Counting-rule dependence",
             "P02, P03, P05, P09 and P10 depend on which inflected forms count. The engine counts "
             + "tokens containing the root; a stricter or looser rule would move every one of "
             + "these numbers."),
            ("What a pass proves",
             "A pass means the measured value satisfies the claim on this text. It does not "
             + "establish that the claim was not found by searching — only that it is true of the "
             + "text as measured."),
        ]);

    private void ClaimTablesSection()
    {
        NewPage();
        Heading("Every claim, with its verdict", _h1, 0, 6);
        Paragraph(
            "Grouped by family. Expected is what the claim asserts; Measured is what the engine "
            + "counted. Where a claim is a congruence, the measured value is the remainder.",
            _body, Ink, ContentWidth);

        foreach (var (key, title, blurb) in ClaimSets.FamiliesOf(_edition))
        {
            var subset = _facts.Where(f => ClaimSets.Of(_edition, f.FactId) == key).ToList();
            if (subset.Count == 0) continue;

            var asserted = subset.Where(f => f.IsAssertion).ToList();
            int p = asserted.Count(f => f.Passes);

            Heading($"{title} — {p} of {asserted.Count} hold", _h1, 14, 4);
            Paragraph(blurb, _body, Ink, ContentWidth);

            DrawClaimTable(subset);
        }
    }

    private void DrawClaimTable(List<FactResult> facts)
    {
        var grid = NewGrid(7, [1.3f, 4.2f, 2.2f, 1.4f, 1.5f, 2.1f, 2.4f],
            ["ID", "Claim", "Reference", "Expected", "Measured", "Verdict", "Evidence"]);

        foreach (var f in facts)
        {
            bool probe = f.FactId == "F27";
            var row = grid.Rows.Add();
            row.Cells[0].Value = f.FactId;
            row.Cells[0].Style.Font = _tinyBold;
            row.Cells[1].Value = f.Description;
            row.Cells[2].Value = ClaimReferences.For(f.FactId);
            row.Cells[2].Style.TextBrush = new PdfSolidBrush(Muted);
            row.Cells[3].Value = f.Expected;
            row.Cells[4].Value = f.Computed;

            var verdict = row.Cells[5];
            verdict.Value = probe ? "PROBE" : f.Passes ? "HOLDS" : "FAILS";
            verdict.Style.Font = _tinyBold;
            verdict.Style.BackgroundBrush = new PdfSolidBrush(probe ? ProbeBg : f.Passes ? PassBg : FailBg);
            verdict.Style.TextBrush = new PdfSolidBrush(probe ? Muted : f.Passes ? PassFg : FailFg);

            var evidence = row.Cells[6];
            var cls = EvidenceClassifier.Classify(f, _facts);
            evidence.Value = EvidenceClassifier.Label(cls);
            evidence.Style.Font = _tinyBold;
            evidence.Style.TextBrush = new PdfSolidBrush(EvidenceColor(cls));
        }

        DrawGrid(grid);
    }

    private static PdfColor EvidenceColor(EvidenceClass cls) => cls switch
    {
        EvidenceClass.PreRegistered => PassFg,
        EvidenceClass.Selected => Muted,
        EvidenceClass.BelowChance => FailFg,
        EvidenceClass.Unreproducible => FailFg,
        _ => Muted,
    };

    private void ReferenceIndexSection()
    {
        NewPage();
        Heading("Reference index", _h1, 0, 6);
        Paragraph(
            "Every claim in one list, with the passage or source it is taken from, so a claim can "
            + "be looked up by its code without reading the tables.", _body, Ink, ContentWidth);

        var grid = NewGrid(5, [1.3f, 2.3f, 4.8f, 1.8f, 2.2f],
            ["ID", "Reference", "Claim", "Verdict", "Evidence"]);

        foreach (var f in _facts)
        {
            bool probe = f.FactId == "F27";
            var row = grid.Rows.Add();
            row.Cells[0].Value = f.FactId;
            row.Cells[0].Style.Font = _tinyBold;
            row.Cells[1].Value = ClaimReferences.For(f.FactId);
            row.Cells[2].Value = f.Description;

            var verdict = row.Cells[3];
            verdict.Value = probe ? "PROBE" : f.Passes ? "HOLDS" : "FAILS";
            verdict.Style.Font = _tinyBold;
            verdict.Style.BackgroundBrush = new PdfSolidBrush(probe ? ProbeBg : f.Passes ? PassBg : FailBg);
            verdict.Style.TextBrush = new PdfSolidBrush(probe ? Muted : f.Passes ? PassFg : FailFg);

            var cls = EvidenceClassifier.Classify(f, _facts);
            row.Cells[4].Value = EvidenceClassifier.Label(cls);
            row.Cells[4].Style.TextBrush = new PdfSolidBrush(EvidenceColor(cls));
        }

        DrawGrid(grid);
    }

    private PdfGrid NewGrid(int columns, float[] weights, string[] headers)
    {
        var grid = new PdfGrid
        {
            Style = new PdfGridStyle
            {
                CellPadding = new PdfPaddings(3.6f, 3.6f, 3f, 3f),
                Font = _tiny,
                TextBrush = new PdfSolidBrush(Ink),
            },
        };
        grid.Columns.Add(columns);

        float totalWeight = weights.Sum();
        for (int i = 0; i < weights.Length; i++)
            grid.Columns[i].Width = ContentWidth * weights[i] / totalWeight;

        var header = grid.Headers.Add(1)[0];
        header.Style.BackgroundBrush = new PdfSolidBrush(Accent);
        header.Style.TextBrush = PdfBrushes.White;
        header.Style.Font = _tinyBold;
        for (int i = 0; i < headers.Length; i++)
            header.Cells[i].Value = headers[i];

        return grid;
    }

    private void DrawGrid(PdfGrid grid)
    {
        foreach (var row in grid.Rows)
        {
            foreach (var cell in row.Cells)
                ((PdfGridCell)cell).Style.Borders.Bottom = new PdfPen(Rule, 0.35f);
        }

        var layout = new PdfGridLayoutFormat
        {
            Layout = PdfLayoutType.Paginate,
            Break = PdfLayoutBreakType.FitPage,
        };
        var result = grid.Draw(_page, new PointF(MarginX, _y), layout);
        _page = result.Page;
        _g = _page.Graphics;
        _y = result.Bounds.Bottom + 6;
    }

    private void DrawTable(string[] headers, List<string[]> rows, float[] weights)
    {
        var grid = new PdfGrid
        {
            Style = new PdfGridStyle
            {
                CellPadding = new PdfPaddings(4, 4, 3.4f, 3.4f),
                Font = _small,
                TextBrush = new PdfSolidBrush(Ink),
            },
        };
        grid.Columns.Add(headers.Length);

        float totalWeight = weights.Sum();
        for (int i = 0; i < weights.Length; i++)
            grid.Columns[i].Width = ContentWidth * weights[i] / totalWeight;

        var header = grid.Headers.Add(1)[0];
        header.Style.BackgroundBrush = new PdfSolidBrush(Accent);
        header.Style.TextBrush = PdfBrushes.White;
        header.Style.Font = _smallBold;
        for (int i = 0; i < headers.Length; i++)
            header.Cells[i].Value = headers[i];

        foreach (var values in rows)
        {
            var row = grid.Rows.Add();
            for (int i = 0; i < values.Length; i++)
                row.Cells[i].Value = values[i];
        }

        DrawGrid(grid);
    }

    private void MethodSection()
    {
        NewPage();
        Heading("Method", _h1, 0, 6);
        Paragraph(
            "Text. quran_simple.txt, 114 suras, 6348 verses, of which 6236 are numbered. "
            + "Normalisation strips diacritics, maps alef variants to alef, waw-hamza to waw, "
            + "yeh-hamza to yeh, alef maksura to alef, and ta marbuta to teh. Multi-letter initials "
            + "(الم, كهيعص, طسم) are split into individual letter tokens so word counting is correct.",
            _body, Ink, ContentWidth);
        Paragraph(
            "Counting convention. Claims about a sura's total letters or words count numbered verses "
            + "only. The 6348-verse edition stores an unnumbered Bismillah as verse 0; including it "
            + "adds 19 letters and 4 words to every sura and silently breaks claims stated against "
            + "numbered-only figures. This was the largest source of false failures before the engine "
            + "was corrected.", _body, Ink, ContentWidth);
        Paragraph(
            "Probes. F27 records ع+س+ق in Sura 42 without asserting a value. It is reported but "
            + "excluded from every total.", _body, Ink, ContentWidth);
        Paragraph(_edition == ClaimEdition.Khalifa
            ? "Edition. Khalifa's published figures come from his own edition, which removes "
              + "9:128–129 and alters spellings. This report measures his claims against the Ḥafṣ "
              + "text we hold, so a difference may come from the edition rather than from the claim."
            : "Edition. All claims here are measured against the same Ḥafṣ text, so the verdicts "
              + "compare like with like. Where a claim depends on a counting rule, the rule is "
              + "stated in the caveats.",
            _body, Ink, ContentWidth);
        Paragraph(
            "Arabic. The Arabic in this document is rendered with the Amiri typeface and laid out "
            + "right-to-left by the PDF engine. The letter counts in the tables are computed on the "
            + "same text, not on the rendered glyphs.", _body, Ink, ContentWidth);

        Heading("Caveats", _h1, 14, 6);
        foreach (var (heading, text) in _caveats)
        {
            Heading(heading, _h2, 4, 3);
            Paragraph(text, _body, Ink, ContentWidth);
        }
    }

    private static PdfColor Hex(string hex) =>
        new(Convert.ToByte(hex.Substring(1, 2), 16),
            Convert.ToByte(hex.Substring(3, 2), 16),
            Convert.ToByte(hex.Substring(5, 2), 16));
}
