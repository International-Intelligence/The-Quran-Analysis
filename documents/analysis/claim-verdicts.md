# Claim verdicts across four text versions

Generated 06 December 2026 by `TheQuran.Analysis.Report` from `quran_simple.txt` in the app repository (`The Quran/resources/Quran/`, or the folder named by `QURAN_SOURCE`). Each figure is computed by the engine; nothing is typed in. The primary verdicts use the primary counting rules. The alternative readings are listed separately and do not replace them.

## Method

The book verdict of each claim is its verdict on version B, under the method of the book (`documents/analysis/method-for-chapter.md`): the text is never altered, numbered verses only, 9:128–129 kept, words identified as written, one word rule. Hamza carrier rule: the hamza is a sound mark, so the carrier counts and the hamza itself never does. ؤ counts as و (6), ئ as ي (10, counted with ي and ى), and ء is not a letter (0). ى is yā' (10) and ة is 400. A and C and D are sensitivity columns under the same rules. Figures are ḥisāb al-jummal (abjad numerals) where a claim uses letter values.

## The four versions

| Version | Verse-0 Bismillahs | 9:128–129 | Verses |
|---|---|---|---|
| A | counted | included | 6348 |
| B | removed | included | 6236 |
| C | counted | removed | 6346 |
| D | removed | removed | 6234 |

## Summary

| Version | Hold | Fail | Not applicable | Probe |
|---|---|---|---|---|
| A | 51 | 69 | 0 | 4 |
| B | 52 | 68 | 0 | 4 |
| C | 62 | 56 | 2 | 4 |
| D | 65 | 53 | 2 | 4 |

Not applicable is not a failure. N04 and A1 concern 9:128–129, which versions C and D do not contain, so nothing is measured there. Probes assert nothing and are excluded from the hold and fail counts.

## Verdicts

| ID | Claim | Expected | Book (B) | A | C | D |
|---|---|---|---|---|---|---|
| F01 | Bismillah (1:1) consists of 19 Arabic letters | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F02 | Quran sura count = 114 = 6×19 | 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 |
| F03 | Sura 96 vv.1-5 word count = 19 | 19 | FAILS: 20 | FAILS: 20 | FAILS: 20 | FAILS: 20 |
| F04 | All words of Sura 96 vv.1–5 = 76 = 4×19 letters | 76 | FAILS: 78 | FAILS: 78 | FAILS: 78 | FAILS: 78 |
| F05 | Sura 96 verse count = 19 | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F06 | Sura 96 is the 19th sura from the end | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F07 | Sura 96 total letters = 304 = 16×19 | 304 | FAILS: 288 | FAILS: 288 | FAILS: 288 | FAILS: 288 |
| F08 | Sura 110 total word count = 19 | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F09 | Sura 110 first verse letter count = 19 | 19 | FAILS: 18 | FAILS: 18 | FAILS: 18 | FAILS: 18 |
| F10 | Word اسم (name) under the book word rule = 19 | 19 | FAILS: 22 | FAILS: 134 | FAILS: 134 | FAILS: 22 |
| F11 | Word الله (ALLAH), every form under the book word rule = 2698 = 142×19 | 2698 | FAILS: 2704 | FAILS: 2816 | FAILS: 2815 | FAILS: 2703 |
| F12 | All رحمن nominal forms in Quran = 57 = 3×19 | 57 | HOLDS: 57 | FAILS: 169 | FAILS: 169 | HOLDS: 57 |
| F13 | All رحيم-root forms in Quran = 114 = 6×19 | 114 | FAILS: 115 | FAILS: 227 | FAILS: 226 | HOLDS: 114 |
| F14 | Sura 9 missing Bismillah; 27:30 has extra Bismillah | true | HOLDS: true | HOLDS: true | HOLDS: true | HOLDS: true |
| F15 | Gap from Sura 9 to Sura 27 (inclusive) = 19 chapters | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F16 | Total Bismillahs in Quran = 114 = 6×19 | 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 |
| F17 | Sura 73 vv.1-10 word count = 57 = 3×19 | 57 | FAILS: 59 | FAILS: 59 | FAILS: 59 | FAILS: 59 |
| F18 | Sura 74:30 contains the word 'nineteen' (تسعة عشر) | true | HOLDS: true | HOLDS: true | HOLDS: true | HOLDS: true |
| F19 | Sura 1 Bismillah = 19 letters (also 5th revelation) | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F20 | F01 + F03–F11 = 570 = 30×19, every component itself ÷19 (not asserted: defective) | n/a | PROBE: 3202 | PROBE: 3426 | PROBE: 3425 | PROBE: 3201 |
| F21 | Bismillah word comprehensive counts: اسم=19, الله=2698, الرحمن=57, الرحيم=114 | true | FAILS: false | FAILS: false | FAILS: false | FAILS: false |
| F22 | ḥisāb al-jummal of واحد (ONE) = 19 | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F23a | Letter ق in Sura 42 = 57 = 3×19 | 57 | HOLDS: 57 | HOLDS: 57 | HOLDS: 57 | HOLDS: 57 |
| F23b | Letter ق in Sura 50 = 57 = 3×19 | 57 | HOLDS: 57 | HOLDS: 57 | HOLDS: 57 | HOLDS: 57 |
| F23c | Total ق in Suras 42+50 = 114 = 6×19 | 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 |
| F24 | Letter ن in Sura 68 = 133 (App. 1; initial counted as one ن) | 133 | FAILS: 131 | FAILS: 132 | FAILS: 132 | FAILS: 131 |
| F25 | Letter ص in Suras 7+19+38 = 152 = 8×19 | 152 | HOLDS: 152 | HOLDS: 152 | HOLDS: 152 | HOLDS: 152 |
| F26 | ح+م in Suras 40–46 (incl. Bismillah) = 2147 = 113×19 | 2147 | FAILS: 2112 | HOLDS: 2147 | HOLDS: 2147 | FAILS: 2112 |
| F27 | PROBE (no assertion): ع+س+ق in Sura 42 — recorded for F28 | n/a | PROBE: 208 | PROBE: 209 | PROBE: 209 | PROBE: 208 |
| F28 | ع+س+ق in Sura 42 = 209 = 11×19 | 209 | FAILS: 208 | HOLDS: 209 | HOLDS: 209 | FAILS: 208 |
| F29 | ALM (ا+ل+م) in each of Suras 2,3,29,30,31,32 divisible by 19 | all÷19 | FAILS: FAIL | FAILS: FAIL | FAILS: FAIL | FAILS: FAIL |
| F30 | ALR (ا+ل+ر) in each of Suras 10,11,12,14,15 divisible by 19 | all÷19 | FAILS: FAIL | FAILS: FAIL | FAILS: FAIL | FAILS: FAIL |
| F31 | ALMR (ا+ل+م+ر) in Sura 13 = 1482 = 78×19 | 1482 | FAILS: 1496 | FAILS: 1508 | FAILS: 1508 | FAILS: 1496 |
| F32 | ALMSS (ا+ل+م+ص) in Sura 7 = 5320 = 280×19 | 5320 | FAILS: 5436 | FAILS: 5446 | FAILS: 5446 | FAILS: 5436 |
| F33 | ك+ه+ي+ع+ص in Sura 19 = 798 = 42×19 | 798 | FAILS: 777 | FAILS: 779 | FAILS: 779 | FAILS: 777 |
| F34 | ه (19, 20) + ط (20, 26, 27, 28) + س (26, 27, 28) + م (26, 28) = 1767 = 93×19 | 1767 | FAILS: 1694 | FAILS: 1705 | FAILS: 1705 | FAILS: 1694 |
| FX08 | Sura 1 Bismillah matches the expected opening words | true | HOLDS: true | HOLDS: true | HOLDS: true | HOLDS: true |
| FX10 | First 9 verses of Sura 96 consist of 38 words | 38 | FAILS: 34 | FAILS: 34 | FAILS: 34 | FAILS: 34 |
| FX14 | Each word in Sura 1 Bismillah appears a multiple of 19 times in the Quran | true | FAILS: false | FAILS: false | FAILS: false | FAILS: false |
| FX15 | بسم (3 occurrences): count + sum(sura+verse) = 3+111 = 114 = 6×19 | 114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 |
| N01 | Sum 1+2+…+114 = 6555 = 345×19 | 6555 | HOLDS: 6555 | HOLDS: 6555 | HOLDS: 6555 | HOLDS: 6555 |
| N02 | Sura 9 total letters = 11115 = 585×19 | 11115 | FAILS: 11089 | FAILS: 11089 | FAILS: 10977 | FAILS: 10977 |
| N03 | Sura 9 minus v128-129 letters = 11001 = 579×19 | 11001 | FAILS: 10977 | FAILS: 10977 | FAILS: 10977 | FAILS: 10977 |
| N04 | Sura 9 v128+v129 letter count = 114 = 6×19 | 114 | FAILS: 112 | FAILS: 112 | N/A | N/A |
| N05 | Sura 107 total letters = 114 = 6×19 | 114 | FAILS: 113 | FAILS: 113 | FAILS: 113 | FAILS: 113 |
| N06 | Letter ع (ayin) in full Quran = 9405 = 495×19 | 9405 | HOLDS: 9405 | HOLDS: 9405 | FAILS: 9398 | FAILS: 9398 |
| N07 | Letter ط (ta) in full Quran = 1273 = 67×19 | 1273 | HOLDS: 1273 | HOLDS: 1273 | HOLDS: 1273 | HOLDS: 1273 |
| N08 | Letter ا (alef) in 29 initialed suras = 28063 = 1477×19 | 28063 | HOLDS: 28063 | FAILS: 28150 | FAILS: 28150 | HOLDS: 28063 |
| N09 | Letter ص (saad) in 29 initialed suras = 988 = 52×19 | 988 | HOLDS: 988 | HOLDS: 988 | HOLDS: 988 | HOLDS: 988 |
| N10 | ḥisāb al-jummal of عشر (TEN) = 570 = 30×19 | 570 | HOLDS: 570 | HOLDS: 570 | HOLDS: 570 | HOLDS: 570 |
| N11 | ḥisāb al-jummal of سبعة (SEVEN) = 532 = 28×19 | 532 | HOLDS: 532 | HOLDS: 532 | HOLDS: 532 | HOLDS: 532 |
| N12 | S6+S109: verse sum = 171 = 9×19 AND letter sum = 12825 = 675×19 | 171 & 12825 | FAILS: vc=171 lc=12745 | FAILS: vc=171 lc=12783 | FAILS: vc=171 lc=12783 | FAILS: vc=171 lc=12745 |
| N13 | S7+S108: verse sum = 209 = 11×19 AND letter sum = 14478 = 762×19 | 209 & 14478 | FAILS: vc=209 lc=14402 | FAILS: vc=209 lc=14440 | FAILS: vc=209 lc=14440 | FAILS: vc=209 lc=14402 |
| N14 | وما = 646 = 34×19 occurrences; هذا = 190 = 10×19 | 646 & 190 | HOLDS: وما=646 هذا=190 | HOLDS: وما=646 هذا=190 | HOLDS: وما=646 هذا=190 | HOLDS: وما=646 هذا=190 |
| N15 | ومن (and whoever/from) = 342 = 18×19 | 342 | HOLDS: 342 | HOLDS: 342 | HOLDS: 342 | HOLDS: 342 |
| N16 | وان (and if/that) = 323 = 17×19 | 323 | HOLDS: 323 | HOLDS: 323 | HOLDS: 323 | HOLDS: 323 |
| N17 | Letter ر in Sura 7 = 532 = 28×19 (= ḥisāb al-jummal of سبعة) | 532 | HOLDS: 532 | FAILS: 534 | FAILS: 534 | HOLDS: 532 |
| N18 | Letter ي in Sura 41 = 285 = 15×19 | 285 | HOLDS: 285 | FAILS: 286 | FAILS: 286 | HOLDS: 285 |
| N19 | Word شيء (thing/anything) = 190 = 10×19 | 190 | FAILS: 279 | FAILS: 279 | FAILS: 279 | FAILS: 279 |
| N20 | الله in Suras 1–9:127 = 1273 = 67×19 (false-verse proof) | 1273 | FAILS: 1276 | FAILS: 1283 | FAILS: 1283 | FAILS: 1276 |
| N21 | بسم (3 occurrences): count + sura/verse sum = 3+111 = 114 = 6×19 | 114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 | HOLDS: count=3 locSum=111 total=114 |
| N22 | Sura 57 (Al-Hadid): sura# 57=3×19 AND total ḥisāb al-jummal ÷ 19 | both÷19 | HOLDS: sura=57 av=195377 | HOLDS: sura=57 av=195377 | HOLDS: sura=57 av=195377 | HOLDS: sura=57 av=195377 |
| N23 | Sura 87: verse count = 19 AND total ḥisāb al-jummal = 26296 = 1384×19 | vc=19 & av÷19 | HOLDS: vc=19 av=26296 | HOLDS: vc=19 av=26296 | HOLDS: vc=19 av=26296 | HOLDS: vc=19 av=26296 |
| N24 | وهو (and he/it is) = 171 = 9×19 | 171 | HOLDS: 171 | HOLDS: 171 | FAILS: 170 | FAILS: 170 |
| N25 | انزل (sent down/revealed) = 95 = 5×19 | 95 | HOLDS: 95 | HOLDS: 95 | HOLDS: 95 | HOLDS: 95 |
| NC01 | Concatenate: (chapter verse-count, then each verse-number), for all chapters | ≡ 0 (mod 19) | FAILS: rem 4 | FAILS: rem 4 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC02 | Concatenate: (verse-numbers, chapter-verse-count), for all chapters, then total-Quran-verses | ≡ 0 (mod 19) | FAILS: rem 14 | FAILS: rem 14 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC03 | Concatenate: (verse-numbers, chapter, chapter-verse-count), for all chapters, then total-Quran-verses | ≡ 0 (mod 19) | FAILS: rem 11 | FAILS: rem 11 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC04 | Concatenate: (chapter-verse-count, verse-numbers, chapter), for all chapters, then total-Quran-verses | ≡ 0 (mod 19) | FAILS: rem 6 | FAILS: rem 6 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC05 | Concatenate: (verse-numbers, sum-of-verse-numbers), for all chapters | ≡ 0 (mod 19) | FAILS: rem 12 | FAILS: rem 12 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC06 | Concatenate: (sum-of-verse-numbers, verse-numbers), for all chapters | ≡ 0 (mod 19) | FAILS: rem 9 | FAILS: rem 9 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC07 | Same as NC05 but reverse order of chapters (114→1) | ≡ 0 (mod 19) | FAILS: rem 7 | FAILS: rem 7 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC08 | Concatenate: total-verse-sum, total-verses, total-chapters, then (chapter, chapter-verse-count) per chapter | ≡ 0 (mod 19) | FAILS: rem 17 | FAILS: rem 17 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC09 | Concatenate: total-verse-sum, total-verses, total-chapters, then (chapter-verse-count, chapter) per chapter | ≡ 0 (mod 19) | FAILS: rem 1 | FAILS: rem 1 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC10 | Concatenate: sum-of-verse-numbers for each chapter, then total-sum-of-verse-numbers | ≡ 0 (mod 19) | FAILS: rem 18 | FAILS: rem 18 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC11 | Concatenate: total-chapters, total-verses, then (chapter, sum-of-verse-numbers) per chapter | ≡ 0 (mod 19) | FAILS: rem 10 | FAILS: rem 10 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC12 | Concatenate: total-chapters, total-verses, total-verse-sum, then (chapter, verse-numbers) per chapter | ≡ 0 (mod 19) | FAILS: rem 18 | FAILS: rem 18 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC13 | Concatenate: total-verses, then (chapter-verse-count) for all chapters, then total-verses | ≡ 0 (mod 19) | FAILS: rem 16 | FAILS: rem 16 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC14 | Concatenate: total-verses, total-chapters, (verse-numbers for all chapters), total-verses, total-chapters | ≡ 0 (mod 19) | FAILS: rem 13 | FAILS: rem 13 | HOLDS: rem 0 | HOLDS: rem 0 |
| NC15 | Concatenate: (verse-numbers, SUM(chapter + chapter-verse-count)), for all chapters | ≡ 0 (mod 19) | FAILS: rem 17 | FAILS: rem 17 | HOLDS: rem 0 | HOLDS: rem 0 |
| SC01 | Site 4.1.2.3: [chapter/verses/words] per chapter, 6348-verse text | ≡ 0 (mod 19) | FAILS: rem 11 | FAILS: rem 7 | FAILS: rem 6 | FAILS: rem 7 |
| SC02 | Site 4.1.2.4: Even/Odd paired [chapter/verses/words], 6348-verse text | ≡ 0 (mod 19) | FAILS: rem 14 | HOLDS: rem 0 | FAILS: rem 1 | FAILS: rem 18 |
| SC03 | Site 4.1.2.4.1: Even/Odd paired [chapter/verses/words], 6236-verse text | ≡ 0 (mod 19) and ≡ 0 (mod 361) | FAILS: rem 19=14, rem 361=185 | FAILS: rem 19=14, rem 361=185 | FAILS: rem 19=18, rem 361=227 | FAILS: rem 19=18, rem 361=227 |
| SC04 | Site Ch4: Al-Fatiha 1/7/29 = 1729 = 91×19 | 1729 | HOLDS: 1729 | HOLDS: 1729 | HOLDS: 1729 | HOLDS: 1729 |
| SC05 | Site Ch4: Verse 83:20: 83/20/words/letters = 8320(wc)(lc) ÷ 19 | ≡ 0 (mod 19) | HOLDS: rem 0 | HOLDS: rem 0 | HOLDS: rem 0 | HOLDS: rem 0 |
| SC06 | Site Ch4: Verse 10:38: 10/38/words ÷ 19, quotient digit-sum = 19 | ≡ 0 (mod 19) & quotient digit-sum=19 | HOLDS: pass | HOLDS: pass | HOLDS: pass | HOLDS: pass |
| P01 | 67 suras in the Quran contain a verse numbered 30 | 67 | FAILS: 66 | FAILS: 66 | FAILS: 66 | FAILS: 66 |
| P02 | Word يوم (day) all forms = 365 = days in solar year | 365 | HOLDS: 365 | HOLDS: 365 | HOLDS: 365 | HOLDS: 365 |
| P03 | Word أيام (days) all forms = 30 = days in lunar month | 30 | FAILS: 27 | FAILS: 27 | FAILS: 27 | FAILS: 27 |
| P04 | Word شهر (month) all forms = 12 = months in year | 12 | HOLDS: 12 | HOLDS: 12 | HOLDS: 12 | HOLDS: 12 |
| P05 | Word قل (say!) = 332 AND قالوا all prefix-forms = 332 — equal quotation counts | 332 & 332 | FAILS: قل=333 قالوا=332 | FAILS: قل=333 قالوا=332 | HOLDS: قل=332 قالوا=332 | HOLDS: قل=332 قالوا=332 |
| P06 | ب+ي+ن+ه (name letters of Al-Bayyinah) in Sura 98 = 114 = 6×19 | 114 | FAILS: 105 | FAILS: 109 | FAILS: 109 | FAILS: 105 |
| P07 | Letter ط before Sura 20:1 = 636 AND after Sura 20:1 = 636 (symmetric at Taha initial) | 636 & 636 | HOLDS: before=636 20:1=1 after=636 | HOLDS: before=636 20:1=1 after=636 | HOLDS: before=636 20:1=1 after=636 | HOLDS: before=636 20:1=1 after=636 |
| P08 | Sum of sura numbers containing verse 129 = 114 = 6×19 | 114 | HOLDS: 114 | HOLDS: 114 | FAILS: 105 | FAILS: 105 |
| P09 | All forms of صلاة (prayer/salat) = 67 = 19th prime | 67 | HOLDS: 67 | HOLDS: 67 | HOLDS: 67 | HOLDS: 67 |
| P10 | Sum of (sura+verse) for each صلاة occurrence = 4674 = 246×19 | 4674 | FAILS: 5451 | FAILS: 5451 | FAILS: 5451 | FAILS: 5451 |
| A1 | Claim: 9:128–129 are interpolations — all five sub-checks must hold | 5/5 sub-checks | FAILS: 1/5 | FAILS: 1/5 | N/A | N/A |
| G01 | The ratio of repeated to unique sums of (sura number + numbered verse count) is within 0.1% of the golden ratio φ = 1.6180. The metric is the engine's choice and is not corrected for. | within 0.1% of 1.6180 | HOLDS: 1.6184, 0.024% from φ | HOLDS: 1.6184, 0.024% from φ | HOLDS: 1.6191, 0.065% from φ | HOLDS: 1.6191, 0.065% from φ |
| G02 | The sum of the (sura number + numbered verse count) values that are even equals the total number of numbered verses. | 6236 (total verses) | HOLDS: 6236 (total 6236) | HOLDS: 6236 (total 6236) | HOLDS: 6234 (total 6234) | HOLDS: 6234 (total 6234) |
| G03 | The sum of the (sura number + numbered verse count) values that are odd equals 6555 (the sum 1 + … + 114). | 6555 | HOLDS: 6555 | HOLDS: 6555 | HOLDS: 6555 | HOLDS: 6555 |
| G04 | 57 suras have more than 39 numbered verses, 57 have fewer, and none has exactly 39. | 57 / 57 / 0 | HOLDS: 57 / 57 / 0 | HOLDS: 57 / 57 / 0 | HOLDS: 57 / 57 / 0 | HOLDS: 57 / 57 / 0 |
| G05 | Six blocks of 19 suras. In each block a sura is homogeneous when its position and its numbered verse count have the same parity, heterogeneous otherwise. Blocks 1, 3, 5 have homogeneous ≥ heterogeneous; blocks 2, 4, 6 have heterogeneous ≥ homogeneous. | pattern holds in all six blocks | FAILS: 1: 11/8; 2: 12/7; 3: 5/14; 4: 8/11; 5: 9/10; 6: 12/7 (homogeneous/heterogeneous) | FAILS: 1: 11/8; 2: 12/7; 3: 5/14; 4: 8/11; 5: 9/10; 6: 12/7 (homogeneous/heterogeneous) | FAILS: 1: 11/8; 2: 12/7; 3: 5/14; 4: 8/11; 5: 9/10; 6: 12/7 (homogeneous/heterogeneous) | FAILS: 1: 11/8; 2: 12/7; 3: 5/14; 4: 8/11; 5: 9/10; 6: 12/7 (homogeneous/heterogeneous) |
| G06 | Probe: suras whose numbered verse count is a Fibonacci number (engine list up to 300). | n/a (probe) | PROBE: 17 suras; verse counts 34, 89, 55, 13, 21, 8, 8, 5, 8, 8, 8, 3, 5, 3, 3, 5, 5 | PROBE: 17 suras; verse counts 34, 89, 55, 13, 21, 8, 8, 5, 8, 8, 8, 3, 5, 3, 3, 5, 5 | PROBE: 17 suras; verse counts 34, 89, 55, 13, 21, 8, 8, 5, 8, 8, 8, 3, 5, 3, 3, 5, 5 | PROBE: 17 suras; verse counts 34, 89, 55, 13, 21, 8, 8, 5, 8, 8, 8, 3, 5, 3, 3, 5, 5 |
| G07 | Probe: the verse reference 16:18 is said to match the golden ratio (quranic-miracles.com, mathematical page). A verse reference is not a number in the text; this row records the arithmetic only. | n/a (not a claim about the text) | PROBE: 16/18 = 0.8889; 18/16 = 1.1250; φ = 1.6180 | PROBE: 16/18 = 0.8889; 18/16 = 1.1250; φ = 1.6180 | PROBE: 16/18 = 0.8889; 18/16 = 1.1250; φ = 1.6180 | PROBE: 16/18 = 0.8889; 18/16 = 1.1250; φ = 1.6180 |
| G08 | The sum of all verse numbers, 1 + 2 + … + n over every sura, is 333,667 (quranic-miracles.com, mathematical page). | 333,667 | HOLDS: 333,667 | HOLDS: 333,667 | FAILS: 333,410 | FAILS: 333,410 |
| G09 | The sum of the odd verse numbers equals 6,236, the total number of verses (quranic-miracles.com, mathematical page). | 6,236 | FAILS: 166,649 | FAILS: 166,649 | FAILS: 166,520 | FAILS: 166,520 |
| G10 | The sum of the even verse numbers equals 6,236, the total number of verses (quranic-miracles.com, mathematical page). | 6,236 | FAILS: 167,018 | FAILS: 167,018 | FAILS: 166,890 | FAILS: 166,890 |
| W01 | Angels (plural ملائكة) = 88, quranic-miracles.com (mathematical page). Forms: ملائكة, الملائكة, والملائكة, للملائكة, بالملائكة. Suffixed وملائكته is not counted. Counted in the plural because the claim is stated in the plural. The singular ملك is not counted: without vowels it cannot be told from mulk (dominion) or malik (king). | 88 | FAILS: 68 | FAILS: 68 | FAILS: 68 | FAILS: 68 |
| W02 | Devils (plural شياطين) = 88, quranic-miracles.com (mathematical page). Forms: شياطين, الشياطين, والشياطين, للشياطين. Suffixed شياطينهم is not counted. The plural is counted because the claim is stated in the plural. | 88 | FAILS: 17 | FAILS: 17 | FAILS: 17 | FAILS: 17 |
| W03 | Faith (إيمان, singular) = 17, quranic-miracles.com (mathematical page). Forms: ايمان, الايمان, بالايمان, للايمان, والايمان, بايمان, ايمانا (accusative). Suffixed forms (ايمانهم, ايمانكم, ايمانه) are not counted. | 17 | FAILS: 30 | FAILS: 30 | FAILS: 30 | FAILS: 30 |
| W04 | Disbelief (كفر, the noun) = 17, quranic-miracles.com (mathematical page). Forms: الكفر, بالكفر, للكفر, والكفر, كفرا and وكفرا (accusative). The bare كفر and وكفر are the verb (he disbelieved) or the noun, and the text does not mark which, so they are not counted. The count is therefore a lower bound. | 17 | FAILS: 24 | FAILS: 24 | FAILS: 24 | FAILS: 24 |
| W05 | Hot (heat, حر) = 4, quranic-miracles.com (mathematical page, hot/cold). Forms: الحر, بالحر, حرا (accusative), in the sense of heat. Not counted: the free person in 2:178 (الحر بالحر, the same form) and the sea بحر in 24:40. | 4 | FAILS: 3 | FAILS: 3 | FAILS: 3 | FAILS: 3 |
| W06 | Cold (برد) = 4, quranic-miracles.com (mathematical page, hot/cold). Forms: بردا (accusative, 21:69 and 78:24) and برد (24:43, hail, after من). Suffixed بردهن (2:228, the return) is not counted. | 4 | FAILS: 3 | FAILS: 3 | FAILS: 3 | FAILS: 3 |
| W07 | Land (البر, the land sense only) = 13, quranic-miracles.com (mathematical page, detail page; the index page says 12). Forms: البر, بالبر, والبر, للبر. The land sense is counted at 12 verses (5:96, 6:59, 6:63, 6:97, 10:22, 17:67, 17:68, 17:70, 27:63, 29:65, 30:41, 31:32). The other tokens are piety (2:44, 2:177, 2:189, 3:92, 5:2, 58:9) or the divine name al-Barr (52:28). | 13 | FAILS: 12 | FAILS: 12 | FAILS: 12 | FAILS: 12 |
| W08 | Sea (البحر, بحر) = 32, quranic-miracles.com (mathematical page, and the index page). Forms: البحر, والبحر, بحر (singular, indefinite). The dual البحرين is not counted. | 32 | FAILS: 33 | FAILS: 33 | FAILS: 33 | FAILS: 33 |
| W09 | Life (حياة, ḥayāt) = 145, quranic-miracles.com (mathematical page). Forms: حياة, الحياة, والحياة, بالحياة. Suffixed forms (حياتنا, لحياتي) and the verb حيا are not counted. | 145 | FAILS: 71 | FAILS: 71 | FAILS: 71 | FAILS: 71 |
| W10 | Death (موت, mawt) = 145, quranic-miracles.com (mathematical page). Forms: الموت, موتا (accusative), with particles. Plural الموتى and suffixed forms (موته, موتها) are not counted. | 145 | FAILS: 36 | FAILS: 36 | FAILS: 36 | FAILS: 36 |
| W11 | This world (الدنيا, dunyā) = 115, quranic-miracles.com (mathematical page). Forms: الدنيا, دنيا (accusative), with particles. | 115 | HOLDS: 115 | HOLDS: 115 | HOLDS: 115 | HOLDS: 115 |
| W12 | Hereafter (الآخرة, ākhira) = 115, quranic-miracles.com (mathematical page). Forms: الاخرة, بالاخرة, والاخرة, وبالاخرة, للاخرة, وللاخرة (لام with the article). The feminine الاخرى (ى) is another word and is not counted. | 115 | HOLDS: 115 | HOLDS: 115 | HOLDS: 115 | HOLDS: 115 |
| W13 | Benefit (نفع, nafʿ) = 50, quranic-miracles.com (mathematical page). Forms: نفعا (accusative) and nominal forms with the article. The verbs ينفع, تنفع and the plural منافع (8) are not counted. | 50 | FAILS: 9 | FAILS: 9 | FAILS: 9 | FAILS: 9 |
| W14 | Corruption (فساد, fasād) = 50, quranic-miracles.com (mathematical page). Forms: الفساد, فسادا (accusative), فساد, وفساد, with particles. The verbs (تفسدوا, يفسدون) and plural المفسدين are not counted. | 50 | FAILS: 11 | FAILS: 11 | FAILS: 11 | FAILS: 11 |
| W15 | Adam (آدم, written ادم after normalisation) = 25, numerical-miracles-assessed.md §2.3 (verified page). Forms: ادم, لادم (particle ل). The verb-like نادمين is a different word and not counted. | 25 | HOLDS: 25 | HOLDS: 25 | HOLDS: 25 | HOLDS: 25 |
| W16 | Jesus (عيسى) = 25, numerical-miracles-assessed.md §2.3 (verified page). Forms: عيسى, وعيسى, بعيسى, with particles. | 25 | HOLDS: 25 | HOLDS: 25 | HOLDS: 25 | HOLDS: 25 |
| W17 | Days, 354 = yawm 274 + yawma'idhin 70 + yawmuhum 5 + yawmukum 5 (verified page, numerical-miracles-assessed.md §2.2). Under the word rule the day family (يوم singular with particles, accusative يوما) is counted; يومئذ is another word and the pronoun-suffixed forms are not counted. Measured: the rule count of the day family, which is P02. | 354 | FAILS: 365 | FAILS: 365 | FAILS: 365 | FAILS: 365 |

## Alternative counting rules

Alternative rules are shown beside the book verdict and do not replace it. Two kinds appear: the six disputed readings (P02's list was selected with the target known, so its match is not independent evidence; N20's range is 1:1 to 9:127 only), the previous primary rule of every claim whose book verdict changed (default normaliser: ة folded to ت, ى to ا), and the previous hamza rule (ء counted as a letter, ؤ and ئ not folded) for every claim whose value or verdict changed under the carrier rule. The previous rules are kept for comparison.

| ID | Book (B) | Alternative rule | Expected | A | B | C | D |
|---|---|---|---|---|---|---|---|
| F11 | FAILS: 2704 | Every form the primary rule counts, plus تالله, وتالله and ابالله (all forms, instead of the bare word only). | 2698 | FAILS: 2811 | FAILS: 2699 | FAILS: 2810 | HOLDS: 2698 |
| F21 | FAILS: false | F10 = 19, the F11 alternative = 2698, الرحمن forms = 57 and رحيم forms = 114, all together. | true | FAILS: اسم=19 الله=2811 الرحمن=169 الرحيم=227 | FAILS: اسم=19 الله=2699 الرحمن=57 الرحيم=115 | FAILS: اسم=19 الله=2810 الرحمن=169 الرحيم=226 | HOLDS: اسم=19 الله=2698 الرحمن=57 الرحيم=114 |
| N20 | FAILS: 1276 | The F11 alternative rule restricted to 1:1 through 9:127. | 1273 | FAILS: 1280 | HOLDS: 1273 | FAILS: 1280 | HOLDS: 1273 |
| P02 | HOLDS: 365 | Whole tokens only: يوم, اليوم, يوما, ويوم, واليوم, فاليوم, باليوم, ليوم, وباليوم, بيوم. This list was selected with the target (365) known. | 365 | HOLDS: 365 | HOLDS: 365 | HOLDS: 365 | HOLDS: 365 |
| P05 | FAILS: قل=333 قالوا=332 | قل + وقل + فقل, and every token containing قالوا (the primary rule counts bare قل only). | 332 & 332 | FAILS: قل=333 قالوا=332 | FAILS: قل=333 قالوا=332 | HOLDS: قل=332 قالوا=332 | HOLDS: قل=332 قالوا=332 |
| P09 | HOLDS: 67 | Tokens containing صلاة with ة kept distinct from ت, read from the verse text (the normaliser folds ة into ت). | 67 | HOLDS: 67 | HOLDS: 67 | HOLDS: 67 | HOLDS: 67 |
| F04 | FAILS: 78 | Previous primary: the first 19 words of Sura 96, letters counted with the default normaliser. | 76 | FAILS: 74 | FAILS: 74 | FAILS: 74 | FAILS: 74 |
| F10 | FAILS: 22 | Previous primary: bare اسم plus اسمه (his name). | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| F11 | FAILS: 2704 | Previous primary: every token ending in لله, without the oath and interrogative forms; divisible by 19. | 2698 | FAILS: 2801 | FAILS: 2689 | FAILS: 2800 | FAILS: 2688 |
| F21 | FAILS: false | Previous primary: اسم 19, الله 2698 or 2699 (with ابالله), الرحمن 57, الرحيم 114 or 115 or divisible by 19. | true | FAILS: اسم=19 الله=2802 الرحمن=169 الرحيم=227 | FAILS: اسم=19 الله=2690 الرحمن=57 الرحيم=115 | FAILS: اسم=19 الله=2801 الرحمن=169 الرحيم=226 | FAILS: اسم=19 الله=2689 الرحمن=57 الرحيم=114 |
| F31 | FAILS: 1496 | Previous primary: ا+ل+م+ر in Sura 13, with ى folded to ا. | 1482 | FAILS: 1531 | FAILS: 1519 | FAILS: 1531 | FAILS: 1519 |
| F32 | FAILS: 5436 | Previous primary: ا+ل+م+ص in Sura 7, with ى folded to ا. | 5320 | FAILS: 5553 | FAILS: 5543 | FAILS: 5553 | FAILS: 5543 |
| F33 | FAILS: 777 | Previous primary: ك+ه+ي+ع+ص in Sura 19, with ة folded to ت and ئ to ي. | 798 | FAILS: 757 | FAILS: 755 | FAILS: 757 | FAILS: 755 |
| F34 | FAILS: 1694 | Previous primary: ط+ه+س+م in Suras 19, 20, 26, 27, 28 (all their letters). | 1767 | FAILS: 3646 | FAILS: 3621 | FAILS: 3646 | FAILS: 3621 |
| N08 | HOLDS: 28063 | Previous primary: ا in the 29 initialed suras, counted by the book method before the carrier rule (ى not folded). | 28063 | FAILS: 28150 | HOLDS: 28063 | FAILS: 28150 | HOLDS: 28063 |
| N18 | HOLDS: 285 | Previous primary: ي in Sura 41, with ئ folded to ي and ى folded to ا. | 285 | FAILS: 260 | FAILS: 259 | FAILS: 260 | FAILS: 259 |
| N19 | FAILS: 279 | Previous primary: the bare word شيء only. | 190 | HOLDS: 190 | HOLDS: 190 | HOLDS: 190 | HOLDS: 190 |
| N20 | FAILS: 1276 | Previous primary: the bare word الله in 1:1 through 9:127. | 1273 | FAILS: 1001 | FAILS: 994 | FAILS: 1001 | FAILS: 994 |
| N22 | HOLDS: sura=57 av=195377 | Previous primary: ArabicNormalizer abjad of the numbered verses of Sura 57 (ة as ت, ى as ا). | both÷19 | FAILS: av=195236 | FAILS: av=195236 | FAILS: av=195236 | FAILS: av=195236 |
| N23 | HOLDS: vc=19 av=26296 | Previous primary: ArabicNormalizer abjad of the numbered verses of Sura 87 (ة as ت, ى as ا). | vc=19 & av÷19 | FAILS: vc=19 av=26127 | FAILS: vc=19 av=26127 | FAILS: vc=19 av=26127 | FAILS: vc=19 av=26127 |
| P02 | HOLDS: 365 | Previous primary: every token containing يوم, believe-verbs excluded. | 365 | FAILS: 453 | FAILS: 453 | FAILS: 453 | FAILS: 453 |
| P03 | FAILS: 27 | Previous primary: every token containing ايام. | 30 | FAILS: 29 | FAILS: 29 | FAILS: 29 | FAILS: 29 |
| P05 | FAILS: قل=333 قالوا=332 | Previous primary: the bare word قل, and every token containing قالوا. | 332 & 332 | FAILS: قل=294 قالوا=332 | FAILS: قل=294 قالوا=332 | FAILS: قل=294 قالوا=332 | FAILS: قل=294 قالوا=332 |
| P06 | FAILS: 105 | Previous primary: ب+ي+ن+ه with ة counted as ه, as in the first reading of Sura 98. | 114 | FAILS: 117 | FAILS: 113 | FAILS: 117 | FAILS: 113 |
| P09 | HOLDS: 67 | Previous primary: every token containing صلوت, صلات or صلوات, مفصل excluded. | 67 | FAILS: 83 | FAILS: 83 | FAILS: 83 | FAILS: 83 |
| P10 | FAILS: 5451 | Previous primary: salat occurrences counted with the default tokens, sum of sura+verse divisible by 19. | 4674 | FAILS: 7097 | FAILS: 7097 | FAILS: 7097 | FAILS: 7097 |
| F09 | FAILS: 18 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sura 110 verse 1. | 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 | HOLDS: 19 |
| N02 | FAILS: 11089 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sura 9 letters. | 11115 | HOLDS: 11115 | HOLDS: 11115 | FAILS: 11001 | FAILS: 11001 |
| N03 | FAILS: 10977 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sura 9 without verses 128–129. | 11001 | HOLDS: 11001 | HOLDS: 11001 | HOLDS: 11001 | HOLDS: 11001 |
| N04 | FAILS: 112 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sura 9 verses 128–129. | 114 | HOLDS: 114 | HOLDS: 114 | N/A | N/A |
| N05 | FAILS: 113 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sura 107 letters. | 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 | HOLDS: 114 |
| N12 | FAILS: vc=171 lc=12745 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Suras 6 and 109. | 171 & 12825 | HOLDS: vc=171 lc=12863 | HOLDS: vc=171 lc=12825 | HOLDS: vc=171 lc=12863 | HOLDS: vc=171 lc=12825 |
| N13 | FAILS: vc=209 lc=14402 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Suras 7 and 108. | 209 & 14478 | HOLDS: vc=209 lc=14516 | HOLDS: vc=209 lc=14478 | HOLDS: vc=209 lc=14516 | HOLDS: vc=209 lc=14478 |
| N18 | HOLDS: 285 | Previous hamza rule: ي in Sura 41 counts ي and ى only, not ئ (yāʾ with hamza). | 285 | FAILS: 271 | FAILS: 270 | FAILS: 271 | FAILS: 270 |
| N22 | HOLDS: sura=57 av=195377 | Previous hamza rule: ḥisāb al-jummal of the numbered verses of Sura 57 with ء = 1, ؤ = 6, ئ = 10. | both÷19 | FAILS: av=195389 | FAILS: av=195389 | FAILS: av=195389 | FAILS: av=195389 |
| N23 | HOLDS: vc=19 av=26296 | Previous hamza rule: ḥisāb al-jummal of the numbered verses of Sura 87 with ء = 1, ؤ = 6, ئ = 10. | vc=19 & av÷19 | FAILS: vc=19 av=26298 | FAILS: vc=19 av=26298 | FAILS: vc=19 av=26298 | FAILS: vc=19 av=26298 |
| F20 | PROBE: 3202 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Probe, not asserted: F01 + F03–F11 total. | 570 | FAILS: 3427 | FAILS: 3203 | FAILS: 3426 | FAILS: 3202 |
| F33 | FAILS: 777 | Previous hamza rule: ك+ه+ي+ع+ص in Sura 19, with ي counting ي and ى only (not ئ). | 798 | FAILS: 764 | FAILS: 762 | FAILS: 764 | FAILS: 762 |
| P06 | FAILS: 105 | Previous hamza rule: ب+ي+ن+ه in Sura 98, with ي counting ي and ى only (not ئ). | 114 | FAILS: 107 | FAILS: 103 | FAILS: 107 | FAILS: 103 |
| A1 | FAILS: 1/5 | Previous hamza rule: ء counted as a letter (value 1), ؤ and ئ not folded to و and ي. Sub-checks (b), (c) and syndrome constants s9_lc and s107_lc; (a) and (e) are unchanged. | 5/5 sub-checks | FAILS: 3/5 | FAILS: 3/5 | N/A | N/A |
