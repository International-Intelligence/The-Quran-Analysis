# Read the Quran text from the app repository

Requested by the user on 2026-12-05: do here what the book repository did (its commit 8cffa5b): keep no copy of the
Quran files; always read them from the app repository, so the latest version is used.

## Design (same convention as the book repository)

- Default folder: `../The Quran/resources/Quran/`, next to this repository's root.
- Environment variable `QURAN_SOURCE` overrides it (full path of that `resources/Quran` folder).
- One resolver in `TheQuran.Analysis.Core`, used by Report, Runner, Diagnostics and the tests; `method-check.py`
  follows the same rule. No fallback to a local copy. A missing file stops with a message naming the path, and
  telling the user to check out the app repository or set `QURAN_SOURCE`.
- Generated reports name the source as the app repository.
- Remove `resources/Quran/` here (`git rm`; byte-identical to the app's files on 2026-12-05, and in git history).
  `resources/Hamzah_in_the_Quranic_Consonantal_Text_O.pdf` stays untouched.
- Never write anything in the app repository.

## Done

Build clean, all tests pass reading from the app repository, `claim-verdicts.md` identical in its figures,
a wrong `QURAN_SOURCE` gives the clear error, README and `.ai/project/` notes updated.
