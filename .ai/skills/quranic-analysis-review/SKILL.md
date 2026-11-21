---
name: quranic-analysis-review
description: Reviews Quranic mathematical/linguistic analysis code for mathematical soundness (modular arithmetic, GF(19) coding theory, statistics, combinatorics) and Arabic linguistic correctness (normalization, abjad, Uthmanic orthography, morphology, Quranic editions). Trigger when the user wants a mathematical or Arabic-language review of analysis code, says "review the math", "check the Arabic", "validate the analysis", or wants a domain-expert review of Quranic computation.
---

# Quranic Analysis Review Skill

Review Quranic numerical analysis code from three perspectives simultaneously: software engineering, mathematical soundness, and Arabic linguistic correctness.

## Domain Knowledge

### The Code-19 Hypothesis

Rashad Khalifa claimed that the Quran's text exhibits numerical patterns based on the number 19. The analysis code tests these claims computationally. The reviewer must understand both the mathematical framework and the linguistic context to evaluate correctness.

### Mathematical Framework

The analysis operates in these mathematical domains:

**Modular Arithmetic (mod 19):**
- The fundamental operation: `value % 19`. For a claim to "pass", the remainder must be 0.
- Properties: if a ≡ 0 (mod 19) and b ≡ 0 (mod 19), then a+b, a-b, a×b are also ≡ 0 (mod 19). This means many "discoveries" are mathematical consequences of simpler base facts, not independent patterns.
- Converse: a+b ≡ 0 (mod 19) does NOT imply a ≡ 0 AND b ≡ 0. The code must be checked for this logical error.
- The probability of random divisibility by 19 is 1/19 ≈ 5.26%. Any analysis reporting "hits" must compare against this baseline.

**GF(19) — Finite Field Arithmetic:**
- GF(19) is the Galois field of order 19. Elements are integers 0-18 with arithmetic modulo 19.
- Every non-zero element has a multiplicative inverse: a × a^(-1) ≡ 1 (mod 19).
- The Extended Euclidean Algorithm correctly computes modular inverses: gcd(a, 19) = 1 for all a ∈ [1,18], so inverses always exist.
- A linear code over GF(19) with parity-check matrix H: a vector v is a valid codeword iff Hv ≡ 0 (mod 19).
- Gaussian elimination over GF(19) must perform all arithmetic modulo 19, including scaling factors as modular inverses.
- Rank computation: the rank of H over GF(19) tells how many linearly independent constraints exist. Constraints may be redundant (linearly dependent).

**Statistical Tests:**
- **Null hypothesis**: Under random chance, 1/19 of all measurements should be divisible by 19. The expected count for N independent measurements is N/19.
- **Chi-squared test**: Tests whether the distribution of mod-19 residues is uniform. For 18 degrees of freedom (19 categories - 1), the expected value under uniform distribution is total/19 per bin. The test statistic Σ(O-E)²/E follows χ²(18).
- **Binomial test**: For word frequencies, test whether the count of words with frequency divisible by 19 significantly exceeds the 1/19 expectation. Uses the binomial distribution B(n, p=1/19).
- **Multiple comparisons**: When testing 222K+ letter combinations, at α=1/19 expect ~11,700 false positives. Bonferroni correction or FDR control is essential — uncorrected results are indistinguishable from noise.
- **Null model validation**: The expected count of "hits" is (number of non-zero measurements) / 19, NOT (total measurements) / 19. Measurements where the value is 0 must be excluded because 0 ≡ 0 (mod 19) is a degenerate case — a letter that never appears in a sura has count 0, which is trivially divisible by 19 but tells us nothing about pattern.

**Combinatorial Search:**
- Prefix-sum arrays are the optimal approach for O(1) range-sum queries over O(n²) ranges.
- Exhaustive k-combination enumeration grows as C(n,k). C(29,4) = 23,751 — manageable. C(29,5) = 118,755 — still manageable but beware.
- Symmetry: sura pairs (n, 115-n) use the fact that 1+114=115. If the pairing assumption changes, the code must adapt.

**BigInteger Claims (C1, C2, C3):**
- These concatenate sura number, verse numbers, letter counts, or abjad values into a decimal string, then parse as BigInteger.
- Concatenation is unambiguous when no values have leading zeros (guaranteed for all int.ToString() calls).
- BigInteger.Parse is O(n²) in string length. For 2,860+ digit strings, this is expensive but correct.
- Modular reduction: BigInteger % 19 is well-defined and correct.

### Arabic Linguistic Framework

**Arabic Script and Normalization:**

The Quran was revealed in Arabic and written in the Uthmanic script (rasm al-mushaf). Any computational analysis must handle:

1. **Diacritics (tashkeel)**: Fatha (َ), damma (ُ), kasra (ِ), sukun (ْ), shadda (ّ), tanwin (ً ٌ ٍ). These are pronunciation guides, not part of the base letter count. Stripping them for letter-count analysis is linguistically correct — the rasm is the consonantal skeleton.

2. **Alef Variants (ألف)**: The code must unify these forms:
   - Bare alef (ا) — U+0627
   - Alef with hamza above (أ) — U+0623
   - Alef with hamza below (إ) — U+0625
   - Alef with madda (آ) — U+0622
   - Alef wasla (ٱ) — U+0671
   - Dagger alef (U+0670) — a short vertical stroke, counted differently in different systems
   - The AlefMap in the code should be verified against standard Arabic orthography references.

3. **Hamza (همزة)**: A distinct letter in Arabic but sometimes seated on alef, waw, or ya. The normalization choice (merge with carrier vs. keep separate) affects letter counts. Hamza-on-the-line (ء — U+0621) is its own character.

4. **Ta Marbuta (ة — U+0629)**: Mapped to teh (ت — U+062A) in normalization. This is standard for abjad computation but changes letter-frequency statistics. Must be consistent across the corpus.

5. **Alef Maksura (ى — U+0649)**: In Quranic orthography (but not modern Arabic), ى at word-end is an alef, not a ya. The normalization must treat Quranic alef maksura as alef. GET THIS WRONG AND ALL SURA-1 LETTER COUNTS ARE OFF.

6. **Uthmanic Special Characters**:
   - Small waw (ۥ — U+06E5): a miniature waw above a word indicating a long vowel. Some editions count it as waw, others do not.
   - Small yeh (ۦ — U+06E6): miniature yeh, same ambiguity.
   - The abjad table should map these explicitly.

**Abjad (Gematrical) System:**

The Arabic abjad system assigns numerical values to letters. The standard order is:

| Value | Letter | Value | Letter | Value | Letter | Value | Letter |
|-------|--------|-------|--------|-------|--------|-------|--------|
| 1 | ا (alef) | 9 | ط (ta) | 60 | س (seen) | 400 | ت (teh) |
| 2 | ب (ba) | 10 | ى/ي (ya) | 70 | ع (ayn) | 500 | ث (tha) |
| 3 | ج (jeem) | 20 | ك (kaf) | 80 | ف (fa) | 600 | خ (kha) |
| 4 | د (dal) | 30 | ل (lam) | 90 | ص (sad) | 700 | ذ (thal) |
| 5 | ه (ha) | 40 | م (meem) | 100 | ق (qaf) | 800 | ض (dad) |
| 6 | و (waw) | 50 | ن (noon) | 200 | ر (ra) | 900 | ظ (za) |
| 7 | ز (zay) | | | 300 | ش (sheen) | 1000 | غ (ghayn) |

Checklist for abjad review:
- [ ] Eastern (mashriqi) vs. Western (maghribi) ordering — which does the code use?
- [ ] Ya (ي) vs. alef maksura (ى) in abjad — same value (10) but different letters
- [ ] Ta marbuta (ة) abjad value — typically 400 (same as ت) but some systems exclude it
- [ ] Hamza abjad value — some systems give it 1 (same as alef), others exclude it
- [ ] Uthmanic small waw/yeh values — must match the base letter

**Quranic Text Editions:**

Different editions produce different letter counts:

1. **Hafs an Asim (حفص عن عاصم)** — the most common edition worldwide (~95% of printed Qurans). The code's "default" text should be Hafs unless documented otherwise.
2. **Warsh an Nafi (ورش عن نافع)** — predominant in Northwest Africa. Different verse numbering in some suras.
3. **Khalifa's "GOD" edition** — Rashad Khalifa's own edition with modifications (removal of 9:128-129, spelling changes). His Code-19 claims are based on THIS edition, not standard Hafs.
4. **Simple Clean text** — the `quran_simple.txt` from the Tanzil project. Minimal diacritics, standard orthography.

Critical verification: Running Code-19 analysis on a Hafs text and comparing results against Khalifa's claims is comparing apples to oranges. The `datasetSensitive` flag in `FactResult` must be correctly set for each fact.

**Special Quranic Features:**

1. **Bismillah (بسم الله الرحمن الرحيم)** — 19 letters in Arabic. This is the root axiom of many Code-19 claims. Count:
   - ب س م ا ل ل ه ا ل ر ح م ن ا ل ر ح ي م = 19 letters
   - The normalization must correctly count this as exactly 19. If it doesn't, every downstream claim that derives from it is compromised.

2. **Muqatta'at (الحروف المقطعة)** — the "disconnected letters" opening 29 suras (e.g., الم, حم, طس, ق). These are the foundation of the letter-count analysis. The code's `InitialedSuras` array and `InitialPositions` set must be checked against the standard list:
   - الم: 2, 3, 29, 30, 31, 32
   - المص: 7
   - الر: 10, 11, 12, 14, 15
   - المر: 13
   - كهيعص: 19
   - طه: 20
   - طسم: 26, 28
   - طس: 27
   - يس: 36
   - ص: 38
   - حم: 40, 41, 42, 43, 44, 45, 46
   - حم عسق: 42 (the only sura with two sets)
   - ق: 50
   - ن: 68

3. **Special spellings in Quranic rasm**: The Uthmanic script has distinctive spellings that differ from modern Arabic. For example:
   - الصلوة (with waw) instead of الصلاة (with alef) — affects letter counts
   - Some words have extra alefs or missing alefs compared to modern spelling
   - The code's normalization must respect these or document that it doesn't

4. **Verse numbering differences**: The Hafs edition counts 6,236 verses (excluding Bismillahs as separate verses). Other counts: 6,204, 6,216, 6,219. The code must document which count it uses.

### Verification Methodology

When reviewing, check:

1. **Bismillah letter count**: Run `ArabicNormalizer` on "بسم الله الرحمن الرحيم" — must return exactly 19 letters.
2. **Sura count**: Must be 114 suras.
3. **Verse count**: Must match the expected total for the text edition used.
4. **Muqatta'at letter frequencies**: Spot-check suras like ق (Sura 50) and ص (Sura 38). The letter ق should appear more frequently in Sura 50 than in a random sura, etc.
5. **Edge cases**: Words with alef maksura, hamza-on-waw, small waw/yeh.
6. **Null model**: Non-zero check counts must exclude zero-count (letter, sura) pairs.
7. **Statistical independence**: The code should acknowledge when one "fact" is mathematically derivable from another.
8. **Edition sensitivity**: Claims that change across text editions must be flagged.

## Review Process

### Phase 1: Arabic Linguistic Audit

1. Verify the `ArabicNormalizer` letter mapping against standard Arabic orthography
2. Check alef unification — all alef variants correctly mapped
3. Verify alef maksura handling for Quranic script (ى → ا, not ى → ي)
4. Check ta marbuta mapping (ة → ت)
5. Verify hamza resolution (on alef, waw, ya, and standalone)
6. Audit the abjad value table against both Eastern and Western systems
7. Check Uthmanic special character handling (ۥ, ۦ, ۜ, ۛ, ۗ, ۖ)
8. Verify Bismillah letter count = exactly 19
9. Check muqatta'at letter sets and their assigned suras
10. Verify word tokenization correctly handles Arabic morphology (prefixes و, ف, ب, ل, etc.)

### Phase 2: Mathematical Audit

1. Verify all modular arithmetic uses correct modulus (19)
2. Check GF(19) operations:
   - Modular inverses via Extended Euclidean Algorithm
   - Gaussian elimination with all operations mod 19
   - Rank computation correctly identifies dependent constraints
3. Audit statistical tests:
   - Chi-squared: correct degrees of freedom (18), correct expected values
   - Binomial test: correct p=1/19, appropriate sample
   - Null model: NonZeroChecks uses actual non-zero counts, not total
   - Multiple comparison correction present where needed
4. Check BigInteger concatenation: no leading-zero ambiguity, correct ordering
5. Verify prefix-sum array construction and query correctness
6. Check for hidden mathematical dependencies between "facts" — facts derived from other facts are not independent evidence
7. Verify the avalanche analysis correctly measures constraint independence
8. Check that C1/C2/C3 construction is well-defined (no ambiguous digit grouping)

### Phase 3: Integrated Analysis

1. Cross-reference mathematical claims with linguistic reality — does the math measure what it claims to measure?
2. Identify claims that are artifacts of the normalization pipeline rather than properties of the text
3. Evaluate whether "discoveries" survive changes in Quran edition or normalization parameters
4. Assess the overall strength of the evidence — how many "facts" survive after removing dependencies, correcting the null model, and accounting for edition sensitivity?

## Report Structure

ALWAYS use this structure for reviews:

```
## Arabic Linguistic Review
### Normalization Pipeline
### Abjad System
### Quranic Orthography Handling
### Word Tokenization
### Edition Sensitivity
### Issues Found

## Mathematical Review
### Modular Arithmetic
### GF(19) Linear Code
### Statistical Tests & Null Model
### Combinatorial Search
### BigInteger Claims
### Issues Found

## Integrated Analysis
### Math-Linguistics Cross-Reference
### Artifacts vs. Genuine Patterns
### Evidence Strength Assessment

## Recommendations
### Critical (factual/logical errors)
### Important (methodological weaknesses)
### Minor (documentation, code clarity)
```
