# Bring 21 template files to the current release

**Date:** 2026-12-25
**By:** Claude Code

## What was done

Pull request 5 updated the template to 2026.11225.10224 but kept the project's version of 21 files. Comparing them with the
history of I-Synergy/AI showed that 19 were unchanged copies of older template versions (April to October 2026), with only the
name filled in. They got the new version. The other two hold changes of this project:

- `.ai/patterns/api-patterns.md`: `net11.0`, which the template has now too.
- `AGENTS.md`: merged from the version it really came from. Kept: the `quranic-analysis-reviewer` and `Explore` rows, no
  `ui-developer` and `ui-tester`, the conditional `Common` project in rule 9, the addition to rule 13, the section "Project-Specific
  Additions" and the list of installed skills. Left out: a sentence about `.ai/scripts/hooks/stop_build.py`, because the build hook
  here is written in `.claude/settings.json`.

`.github/copilot-instructions.md` was regenerated from `AGENTS.md`. No code changed.

## Checks

The template checks give the same result as before, and four of the five missing token definitions are solved. Failures that
were already there: `hugo` has no `SKILL.md`, `{ApplicationName}` is not defined, the Copilot file comparison, one long block in
`AGENTS.md`, and the standards manifest.
