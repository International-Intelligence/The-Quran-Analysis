using DocumentFormat.OpenXml.Wordprocessing;

namespace TheQuran.Analysis.Report;

/// <summary>Paragraph choices the report makes on top of its style.</summary>
/// <param name="PageBreakBefore">Start the paragraph on a new page.</param>
/// <param name="Box">Shade the paragraph and give it a left rule, as a Quran verse box. Adjacent paragraphs with the same
/// settings form one box in Word.</param>
/// <param name="RightToLeft">Right-to-left paragraph direction (w:bidi).</param>
/// <param name="Align">Justification, or null for the style's default.</param>
public sealed record ParagraphLayout(
    bool PageBreakBefore = false,
    bool Box = false,
    bool RightToLeft = false,
    JustificationValues? Align = null);
