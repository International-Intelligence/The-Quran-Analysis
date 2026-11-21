# Validate all work so far

Status: DONE - all seven topics validated (reports in `book/research/validation/`), verdicts merged into `claims-register.md` (C-001..C-038) and the research notes corrected (2026-10-13).
Approved by the author's instruction on 2026-10-13 ("walk through everything made and written so far, and validate whether it is still correct, yes or no")
Created: 2026-10-13

## Goal
After switching all agents to Sonnet, independently re-verify the research and the project files created in this session: is each claim still correct (yes / partly / no / cannot be confirmed), based on primary sources actually opened.

## Method
- Seven independent Sonnet agents, one per topic, each writes `book/research/validation/<topic>.md` (no edits to the other files, so nothing collides). Fetched sources are saved in `book/research/data/` (Writing Rule 10) with a per-agent manifest `book/research/data/manifest-<topic>.md`.
- Each claim: the claim as written in the notes -> what the primary source says (short exact quote with location) -> verdict MATCH / PARTLY / MISMATCH / SOURCE NOT FOUND / NOT ACCESSIBLE -> proposed correction.
- The orchestrator then merges verdicts into `claims-register.md`, corrects the research notes, and reports to the author.

## Topics (progress files `.ai/progress/validate-<topic>.md`)
1. quran-text: Quran claims and quoted verses against the author's files
2. psychopathy: norms, conscience, psychopathy sources
3. narcissism: narcissism vs. psychopathy sources
4. favoured-boy: upbringing, son preference, gender and narcissism sources
5. fgm-culture: FGM/C, culture vs. religion, UNICEF and related reports
6. infant-morality: infant moral-sense research cited in the fitra notes
7. consistency: the project files themselves (ideas, bible, brief, outline, session context, AGENTS.md, agent definitions)

## Out of scope
The author's own statements (stellingen, observations) are not validated against sources; they are the author's. Only whether the files record them faithfully and consistently is checked (topic 7).
