namespace TheQuran.Analysis.Report;

/// <summary>One table cell of the Word report: its text and optional weight, text colour and shading.</summary>
/// <param name="Text">The cell text. Arabic runs inside it are marked right-to-left.</param>
/// <param name="Bold">True for bold text.</param>
/// <param name="Color">Text colour as a hex string, or null for the style's colour.</param>
/// <param name="Fill">Cell shading as a hex string, or null for no shading.</param>
public sealed record ReportCell(string Text, bool Bold = false, string? Color = null, string? Fill = null);
