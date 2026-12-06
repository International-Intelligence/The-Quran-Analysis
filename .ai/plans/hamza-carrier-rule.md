# Hamza carrier rule

Approved by the user on 2026-12-05 ("Ja, verwerk de regel"). Extends `.ai/plans/book-counting-method.md`.

## Rule (book method, applies to every claim alike)

The hamza is a sound mark. The carrier counts, the hamza itself never.

| Form | Letter counts | ḥisāb al-jummal |
|---|---|---|
| أ إ آ ٱ | alif | 1 |
| ؤ | wāw | 6 |
| ئ | yāʾ (counted with ي and ى) | 10 |
| ء | not a letter | 0 |

Word identification (word rule, exact written forms) still reads words as written; only letter totals, letter counts
and letter values change.

Grounds: the sign was added later; early manuscripts did not write it as a separate sign (M. van Putten, "Hamzah in
the Quranic Consonantal Text", Orientalia 87, 2018, https://www.academia.edu/35556452).

## Changes

1. `BookRules`: apply the table. Remove the open ؤ/ئ/ء value sets and the Open status if nothing else can produce it.
2. Previous behaviour stays visible as an alternative reading for every claim whose verdict or value changes.
3. Report, tests, README follow; regenerate `claim-verdicts.md`.

## Expected (from a separate recount)

Book verdicts 43 hold, 52 fail, 0 open, 2 probe. Newly holding: N18 (285), N22 (195377), N23 (26296). Newly
failing: F09 (18), N02 (11089), N03 (10977), N04 (112), N05 (113), N12 (12745), N13 (14402).
