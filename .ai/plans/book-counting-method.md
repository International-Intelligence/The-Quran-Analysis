# Book counting method in the tested engine

Approved by the user on 2026-12-05 ("check the method-check script first, then build it in"). Method:
`documents/analysis/method-for-chapter.md`, section "The method of the book". Check script (verified and corrected):
`documents/analysis/method-check.py`.

## The method

1. Arabic text never altered. 2. `quran_simple.txt`. 3. Numbered verses only. 4. 9:128-129 kept.
5. Letters as written. 6. One word rule. 7. A claim needing an exception is reported as needing it.
8. A match found after trying several methods is reported with the number tried.

Letters: أ إ آ ٱ read as ا; every other letter is itself (ة is not ه or ت, ى is not ا, ؤ ئ ء stay). In counts of the
letter ي, ى is counted with ي. ء counts as a letter. Sura 68 initial is one ن.

Letter values (user, 2026-12-05): ḥisāb al-jummal (abjad numerals), Mashriqi table of 28 letters
(https://en.wikipedia.org/wiki/Abjad_numerals, https://ar.wikipedia.org/wiki/حساب_الجمل). ى is yā' = 10 (this
replaces change 3 for ى). ة counts as ت = 400 (user, 2026-12-05). Not decided: ء, ؤ, ئ.

Word rule: the word in its singular, optionally with an attached particle (و ف ب ك ل), the article and the
accusative alif. No pronoun suffixes, duals, plurals or other words. Name of God: every form containing the name,
including تالله, وتالله, أبالله and اللهم. A claim about a plural or a verb form (أيام, قالوا, قل) counts that form
under the same particles. A claim about a named written form (وما, ومن, وان, وهو, انزل) counts that exact token.

## Changes

1. The book method becomes the primary rule set of `PhysicalFacts.CheckAll` / `CountingRules`. The book verdict of a
   claim is its verdict on version B under these rules. Versions A, C, D stay as sensitivity columns using the same
   rules. Old primary rules that differ stay available as alternative readings.
2. Do not change `ArabicNormalizer` defaults used by other engines; give the claim checks an explicit book
   normalisation.
3. Letter values not decided by the author: ة (400 or 5) and ى (10 or 1). A claim whose verdict differs between
   these values gets a new status `Open`, showing each result. A claim whose verdict is the same keeps it.
4. Correct wrong targets or definitions, checked against Khalifa App. 1
   (https://www.masjidtucson.org/quran/appendices/appendix1.html): F04 counts all words of 96:1-5 (not the first 19);
   F07 expects 304; F24 expects 133; F34 follows table 6 (ه in 19, 20; ط in 20, 26, 27, 28; س in 26, 27, 28; م in
   26, 28 = 1767); P03 أيام must not count أيأمركم or الأيامى.
5. Each claim that holds only with an exception, another file or another version keeps that visible in its notes.
6. `claim-verdicts.md` (and the PDFs' table) lead with the book verdict, then A, C, D and alternatives, with totals,
   and state the method.
7. Tests, README, Diagnostics follow.

## Expected book values (from the check script)

اسم 22, God 2704, to end of sura 9 1277, 2:1-68:1 2647, verse-number sum 118470, الرحمن 57, الرحيم 115, صلاة 67,
يوم 365, شهر 12, أيام 27, شيء 279. Holding from Khalifa's list: 1:1 19 letters, sura 110 19 words, 110:1 19 letters,
ق 57+57, ص 152.

## Done

Build clean, all analysis tests pass, matrix matches the expected values or each difference is explained.
