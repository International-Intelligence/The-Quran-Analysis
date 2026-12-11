namespace TheQuran.Analysis.Code19;

/// <summary>
/// Which letters <see cref="PermutationTest"/> counts and draws from.
/// </summary>
public enum LetterReaders
{
    /// <summary>
    /// The engine's default reader (<see cref="Verse.Letters"/>): alef variants folded to alef, ة folded to ت
    /// and ى folded to ا.
    /// </summary>
    Default = 0,

    /// <summary>
    /// The letters of the book method (<see cref="BookRules.BookLetters"/>): the carrier of a hamza counts and the
    /// hamza never does, ة is not ه, and ى is counted as ي.
    /// </summary>
    Book = 1,
}
