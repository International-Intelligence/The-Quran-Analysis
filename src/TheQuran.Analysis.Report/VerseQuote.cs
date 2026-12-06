namespace TheQuran.Analysis.Report;

/// <summary>A verse quoted in the report: the Arabic is taken from the loaded text, the translation is for orientation.</summary>
/// <param name="Reference">Sura and verse, with a short note on why the verse is quoted.</param>
/// <param name="Arabic">The verse as stored in the loaded text.</param>
/// <param name="Translation">An English rendering for orientation. Counts are made on the Arabic.</param>
/// <param name="Thesis">True for the two verses the 9:128–129 claim is about.</param>
public sealed record VerseQuote(string Reference, string Arabic, string Translation, bool Thesis);
