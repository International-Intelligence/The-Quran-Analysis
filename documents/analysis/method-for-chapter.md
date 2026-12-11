# Method: how much of the result is decided by the way of counting

Material for the chapter. Script: `method-check.py` (re-run with `python -X utf8 documents/analysis/method-check.py`). Texts: `quran_simple.txt` (modern spelling) and `quran.txt` (Uthmanic spelling), both unaltered.

## The test

33 claims from Khalifa's [Appendix 1](https://www.masjidtucson.org/quran/appendices/appendix1.html) and [Appendix 24](https://www.masjidtucson.org/quran/appendices/appendix24.html). Eight choices a counter has to make:

1. Which text file.
2. Bismillahs above the suras counted or not.
3. 9:128–129 kept or removed.
4. ة counted as ه or not.
5. تالله and وتالله counted as "God" or not.
6. The initial ن of sura 68 written out (two ن) or not.
7. أبالله in 9:65 counted as "God" or not.
8. 7:69 read with س or with ص (this changes `quran.txt` only; `quran_simple.txt` already writes س).

That gives 256 methods. Each method was applied to all 33 claims at once. The eight choices are the only things that vary: which word forms a claim counts stays the same in every method, taken per claim at the reading closest to Khalifa's figure.

## Result

| Way of counting | Claims that hold, of 33 |
|---|---|
| A different method may be picked for every claim | 27 |
| The best single method for all claims | 20 |
| The best single method that keeps 9:128–129 | 15 |
| The worst single method | 9 |
| Modern spelling, numbered verses, nothing removed, letters as written | 9 |
| Uthmanic spelling, numbered verses, nothing removed, letters as written | 9 |
| Uthmanic spelling, Bismillahs counted, nothing removed, letters as written | 11 |
| Never reproduced in either file | 6 |

The gap between 27 and 20 is what changing the method from claim to claim buys. The best single method uses the Uthmanic file, counts the Bismillahs, removes 9:128–129, counts ة as ه, writes out the ن and reads 7:69 with س.

Six claims hold under all 256 methods, so they say nothing about the choice of method: 1:1 has 19 letters, 110:1 has 19 letters, ق 57 + 57, اسم 19, صلاة 67, ق in the verses numbered 19. The اسم result holds only with its own word list (اسم and اسمه). Under the book's word rule it fails everywhere, and every figure in the table is one lower (never reproduced: 7).

The six never reproduced: 96:1–5 as 19 words, the four tables with alef counts (A.L.M., A.L.R., A.L.M.R., A.L.M.S.), and the prayer sum 4674.

## The same choice, answered both ways

| Choice | One claim needs | Another claim needs |
|---|---|---|
| Bismillahs above the suras | **counted:** 6346 verses, sura 96 has 304 letters, ن 133, ح م 2147, ع س ق 209, ه table 1767, ك ه ي ع ص 798, ي س 285 | **not counted:** sura 110 has 19 words, God 2698, الرحمن 57, الرحيم 114, God 1273 to the end of sura 9, God 2641, 5263 verses from 2:1 to 68:1 |

No single method satisfies both columns.

Spelling works differently. 76 letters in 96:1–5, 304 letters in sura 96, sura 19 total 798 and sura 36 total 285 need the Uthmanic file. ص 152 holds in the modern file, and in the Uthmanic file only when 7:69 is read with س.

## One word instead of two verses

Appendix 24 offers the count of "God" as evidence against 9:128–129: the full text gives 2699 and 1274, removal gives 2698 and 1273.

9:128 does not contain the name and 9:129 contains it once, so for these counts removing two verses is removing one word. Keep both verses and leave out the one الله of **4:129** instead:

| Count | Khalifa | Full text | Without 9:128–129 | Without الله in 4:129 |
|---|---|---|---|---|
| God, total | 2698 | 2699 | **2698** | **2698** |
| God to the end of sura 9 | 1273 | 1274 | **1273** | **1273** |
| God from 2:1 to 68:1 | 2641 | 2642 | **2641** | **2641** |
| Sum of verse numbers with "God" | 118123 | 118252 | **118123** | **118123** |

All four figures come out the same. The script tried every single occurrence; 4:129 and 9:129 are the only two that give all four, because both stand in a verse numbered 129 before the end of sura 9.

Nothing in the text justifies dropping 4:129. That is the point: the counts cannot tell the two deletions apart.

These full-text figures count the forms Khalifa's totals imply, which leave out اللهم (5 times). Under the book's word rule below the totals are different.

A [later study](https://qurantalk.gitbook.io/quran-initial-count/introduction/counting-alifs) reports that Khalifa's printout counted one occurrence in 9:129 and missed one in 9:15. This has not been checked against the printout.

## Choices Khalifa states himself

| Choice | What it does | Where |
|---|---|---|
| The initial of sura 68 is read as نون and counted as two ن | 132 becomes 133 | App. 1 |
| In 7:69 he reads س, not the ص of some printings | keeps ص at 152 | App. 1 |
| "Quran" occurs 58 times; 10:15 means "another Quran" and is dropped | 57 | App. 1 |
| "Messenger" 116 times; 9:128 is dropped, and 12:50 as Pharaoh's messenger | 114 | App. 24 item 8 |
| "Throne" 22 times; 9:129, 12:100 and 27:23 are dropped | 19 | App. 24 item 10 |
| الرحيم of 9:128 is dropped, as it refers to the prophet | 114 | App. 24 item 9 |
| "One" 25 times; 6 that do not refer to God are dropped | 19 | App. 1 |
| Sura and verse numbers of the Zakat verses add up to 2395 (one too many), those of the Hajj verses to 645 (one too few); the two are added together | 3040 = 19 × 160 | App. 1, "Five Pillars" |
| 114 + 1161 − 2 | 1273 | App. 24 item 43 |
| 130 + 1280 − sura 9 − 128 verses | 1273 | App. 24 item 44 |

The kind of calculation also changes: addition, multiplication of digit sums, digits placed side by side, only odd suras, only suras without initials, only suras whose verse count contains a 1 and a 2 (App. 24 items 16–38).

## The same problem in this project's own checks

Before the method was fixed, this project's checks counted the letter ة as ت in one claim, as ه in another and as its own letter in a third, and counted ى as alef. Under the fixed method some results turned around: يوم 365, صلاة 67 and ا 28063 in the lettered suras now hold; اسم 19 and شيء 190 now fail.

One small sign decides a whole group. With ء counted as a letter, sura 9 has 11115 letters and 11001 without 9:128–129, both multiples of 19. Without it the figures are 11089 and 10977, and neither is. Suras 7 and 108 together give 14478 letters with it and 14402 without it: both are multiples of 19, but only one is the figure claimed.

The rule on the hamza was chosen for a reason outside the counts, and it cost claims (110:1, sura 9, sura 107, two sura pairs) as well as gaining some (ي in sura 41, the letter values of suras 57 and 87). The effect on the totals was calculated before the rule was adopted, and the chapter should say so.

### The random-text test

The test replaces the letters of the suras with opening letters by letters drawn at random from the frequencies of the whole text, and counts how many per-sura totals of those letters are multiples of 19: 32 totals, 10,000 runs, one fixed seed. It does not test the combined totals Khalifa states over several suras.

| Unnumbered Bismillahs | Letter reading | Real text | Random mean | p |
|---|---|---|---|---|
| not counted | book method | 3 of 32 | 1.73 | 0.24 |
| not counted | older reader (ة as ت, ى as ا) | 5 of 32 | 1.69 | 0.026 |
| counted | older reader | 4 of 32 | 1.72 | 0.09 |
| counted | book method | 7 of 32 | 1.71 | 0.0012 |

The first row is the method of the book: the real text is not distinguishable from random text on this test. Two choices, the Bismillahs and the reading of a few signs, move the answer from p = 0.24 to p = 0.0012. The test was written before the method was fixed; the book reading was added to it afterwards, so that one method applies everywhere.

## The hamza

The sign ء is a later addition to the script, and early Quran manuscripts had no regular sign of their own for the sound: [Van Putten, *Hamzah in the Quranic Consonantal Text*, Orientalia 87 (2018) 93–120](https://www.academia.edu/35556452). The words were written السما (السماء), يشا (يشاء), يسل (يسأل), with و or ي where one now sees ؤ or ئ, and in 18:23 and 39:69 with spellings in اى that `quran.txt` still keeps (لشاىء, وجاىء). One early manuscript from Sanaa (DAM 01-29.1) sometimes writes the sound with an alif; the author judges this its own innovation. There are scarce early attempts to mark the sound with dots, whose meaning is hard to judge.

The same manuscripts differ from the modern spelling in other ways too, for instance in the alef. The method uses this evidence for the hamza only.

## The method of the book

Adopted by the author on 2026-12-05.

1. The Arabic text is not changed: no verse removed, no letter added, replaced or reinterpreted.
2. One text file for every claim: `quran_simple.txt`, read from the app repository.
3. Numbered verses only. The unnumbered Bismillahs above the suras are not counted.
4. Both closing verses of sura 9 are part of the text.
5. Letters as written: ة (tāʾ marbūṭa) is not ه (hāʾ), and the initial of sura 68 is one ن. Khalifa's totals for ك ه ي ع ص (798) and for the table of sura 19, 20 and 26–28 (1767) are reached only when ة is counted as ه, so they do not hold here.
6. The hamza is a sound mark. The letter that carries it counts, the hamza itself never: أ إ are alif, ؤ is و (6), ئ is ي (10), and ء on its own is not a letter and has no value. Words are still recognised as written.
7. Letter values by ḥisāb al-jummal (abjad numerals), the eastern (Mashriqi) table of [28 letters](https://en.wikipedia.org/wiki/Abjad_numerals). ى is ي (10). ة counts as ت (400).
8. One word rule, written down below.
9. A claim that needs an exception is reported as needing it.
10. A match found after trying several methods is reported with the number of methods tried.

### Word rule

A word is counted in its singular, with any attached particle (و ف ب ك ل), the article and the accusative alif. Forms with a pronoun suffix, duals, plurals and other words that share the letters are not counted. For the name of God every form that contains the name counts, including the oath forms, أبالله and اللهم. A claim about a plural (أيام) counts that plural under the same particles.

This wording was fixed after the counts had been seen. It is not a prediction made in advance, and the chapter should say so.

### Words under the rule

| Word | Claimed | Counted | Holds |
|---|---|---|---|
| يوم (day) | 365 | 365 | yes |
| شهر (month) | 12 | 12 | yes |
| صلاة (prayer) | 67 | 67 | yes |
| الرحمن | 57 | 57 | yes |
| الرحيم | 114 | 115 | no |
| اسم (name) | 19 | 22 | no |
| God | 2698 | 2704 | no |
| God to the end of sura 9 | 1273 | 1277 | no |
| God from 2:1 to 68:1 | 2641 | 2647 | no |
| Sum of verse numbers with "God" | 118123 | 118470 | no |
| أيام (days, plural) | 30 | 27 | no |
| شيء (thing) | 190 | 279 | no |

The يوم and شهر results follow from the general rule; no form had to be picked for them. اسم reaches 19 only if بسم, باسم and الاسم are dropped and اسمه, which has a pronoun suffix, is added. يومئذ and its forms (70) are not counted: it is a different word.

### Khalifa's 33 claims under the method

7 hold: 1:1 has 19 letters; sura 110 has 19 words; ق occurs 57 times in sura 42 and in sura 50; ص in suras 7, 19, 38 totals 152; الرحمن 57; صلاة 67; ق in all verses numbered 19 totals 76. The prayer sum 4674 does not hold. 110:1 has 18 letters, not 19, because the ء of جاء is not counted.

### Still open

- Claims about a written form (وما, ومن, وان, وهو, انزل) count one exact spelling.

## Structure and word claims

The same method applies to two more families. Structure (G01–G10): the golden-ratio ratio of sura number plus verse count is 1.6184 on version B (0.024% from φ) and 1.6191 on C and D (0.065%). The sum identities and the 57/57 split hold; the 6×19 parity pattern fails at block 2; the verse-number sums are 166,649 and 167,018, not 6,236 each, and 333,667 holds only where 9:128–129 is kept. The shuffle test keeps the metric, so it does not correct for choosing that metric.

Word counts (W01–W17) use the word rule above, with the forms listed in each claim. Homographs that the unvocalised text does not separate are excluded by the rule and named in the claim. Of 17 word claims, 4 hold on version B (this world 115, hereafter 115, Adam 25, Jesus 25). Hereafter reaches 115 only with the three forms with لـ, which the rule counts; without them 112, the book repository's figure. The day family is 365 under the rule, not the site's 354 (C-550: the site's own forms sum to 274).

The G and W claims are sums, ratios and word counts, not checks that a number is a multiple of 19. No 1-in-19 expectation applies to them, so they are not placed in a chance family, and their evidence class is SELECTED with no chance figure. Their pass shows that a figure is reached, not that the figure was expected.

## Limits

- The 33 claims are a selection from two appendices. Several depend on each other, and the fifteen long numbers count as one.
- 256 methods cover eight choices. More choices exist.
- Fixed in every method of the 256-method test: the forms أ إ آ ٱ are read as ا; ء counts as a letter, unlike in the method of the book (without it 110:1 has 18 letters and sura 96 has 300 in `quran.txt`); ى is counted with ي in the letter counts of ي.
- Appendix 1 also states 342 words between the two Bismillahs of sura 27. It is not among the 33: we count 354 in `quran_simple.txt` and 349 in `quran.txt`.
- Khalifa's counts are reported by a [later study](https://qurantalk.gitbook.io/quran-initial-count/introduction/counting-alifs) to follow the 1924 Cairo edition except for ن in sura 68, one ل in suras 11 and 30, and the alefs. It has not been established that `quran.txt` is that edition, so this test says nothing final about his text.
- The 256-method test comes from the script. The tested engine applies the method of the book to its 97 claims: 43 hold, 52 fail, 2 are not claims (`claims-overview.md`).
- Intent cannot be shown by counting. What can be shown is that the method moves with the wanted result.
