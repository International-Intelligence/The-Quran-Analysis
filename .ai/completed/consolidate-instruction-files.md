# Consolidate Instruction Files onto AGENTS.md

**Status:** DONE
Started: 2026-10-06
Completed: 2026-10-06

## Goal

Merge CLAUDE.md's unique content into AGENTS.md, then remove CLAUDE.md, REASONIX.md and
DEEPSEEK.md so AGENTS.md is the single canonical instruction file.

## Decisions (user)

1. **Merge scope:** CLAUDE.md's unique content **only**. REASONIX.md is deleted without
   merging; its unique sections (Template Tokens, Reference Architecture, README Maintenance,
   Key Reference Files inventory) are intentionally dropped.
2. **DEEPSEEK.md:** delete it too, and drop its sync hook from `.claude/settings.json`.
3. **Upgrade risk:** wrap the merged project-specific content in a clearly marked block and
   document the re-merge step, because AGENTS.md is template-owned and is overwritten on the
   next `upgrade-template.py` run.

## What "CLAUDE.md's unique content" is

Diffed `AGENTS.md` (canonical, template-owned) against `CLAUDE.md`:

- `quranic-analysis-reviewer` is missing from AGENTS.md's subagent table — the agent really
  exists at `.ai/agents/quranic-analysis-reviewer.md`. `Explore` is missing too.
- The DeepSeek model-tier mapping (`deepseek-v4-pro` ↔ sonnet, `deepseek-v4-flash` ↔ haiku).
- The **Post-Edit Hooks** section — four hooks: build (Stop), skill sync, agent sync, README
  sync. AGENTS.md's "After Every Code Change" only covers the build hook.
- Configuration deltas: `.claude/settings.json` holds the Claude Code config; no project config
  in global `~/.claude/`; rule 13's "(configured in `.claude/settings.json`)".
- CLAUDE.md's own "Reference" list is a **subset** of AGENTS.md's "Reference Appendix" — do not
  merge it.

Do NOT merge the "This DEEPSEEK.md replaces CLAUDE.md ... swapped by your PowerShell profile"
line — DEEPSEEK.md is being deleted.

## Steps

- [x] Merge CLAUDE.md's unique content into AGENTS.md inside a marked PROJECT-SPECIFIC block
- [x] Remove the DEEPSEEK.md sync hook from `.claude/settings.json`
- [x] Delete CLAUDE.md, REASONIX.md, DEEPSEEK.md from git
- [x] Record the re-merge step + profile follow-up in `.ai/completed/`
- [x] Verify `python -m pytest .ai/tests` is still green

## Outcome

- `python -m pytest .ai/tests -q` → **13 passed, 0 failed**.
- `.claude/settings.json` → valid JSON, the DEEPSEEK.md sync hook removed, 0 remaining
  mentions of DEEPSEEK.md in it.
- `git rm` staged the deletion of `CLAUDE.md`, `REASONIX.md`, `DEEPSEEK.md`.
- `AGENTS.md` now carries CLAUDE.md's unique content inside marked PROJECT-SPECIFIC blocks.

### Defect found and fixed during verification

The first merge attempt added two agent rows and a Post-Edit Hooks section, but
`validate-agents-md.py` TEST 6 then failed: its regex
`` `\.ai/skills/[^/\.]+(\.txt|\.cs|[^\.md])` `` matched across two separately-backticked
tokens — the run of non-`/`-non-`.` characters after a backticked `` `.ai/skills/` `` reached
the next backtick, which then acted as the closing delimiter and captured a stray space. Two
other defects were corrected at the same time: the `Explore` row had been copied verbatim from
CLAUDE.md and carried three cells into a two-column table, and one line used nested backticks.
The `sync-skills.py` / `sync-agents.py` script names are now written as prose in those bullets.
**If this text is ever re-merged, keep the sentence break after the backticked
`` `.ai/skills/` `` — otherwise the check fails again.**

## Re-merge procedure after a template upgrade

`AGENTS.md` is template-owned: `upgrade-template.py` overwrites it, dropping everything below.
After any template upgrade, check `AGENTS.md` for the two marker pairs and restore from this
record:

1. `grep -n 'PROJECT-SPECIFIC' AGENTS.md` — if the markers are absent, the merge was clobbered.
2. Re-add the two rows to the **Subagent Delegation** table
   (`| Agent | Use For |`, two columns — do not add a model column):
   - `` | `quranic-analysis-reviewer` | Quranic mathematical/linguistic analysis — modular arithmetic, GF(19), Arabic normalization, abjad | ``
   - `` | `Explore` | Codebase search and exploration across many files (built-in) | ``
3. Restore the `## Project-Specific Additions` section: the DeepSeek tier mapping, the four
   Post-Edit Hooks (build / skill / agent / README sync), and the Claude Code configuration notes.
   Mind the `` `.ai/skills/` `` backtick trap described above.
4. Re-add the inline `<!-- project-specific -->` marker on Critical Coding Rule 13.
5. Re-run `python -m pytest .ai/tests -q` — expect 13 passed.

## Follow-up for the user (outside the repository)

Deleting these files is only durable if the PowerShell profile **stops** the
CLAUDE.md ↔ DEEPSEEK.md swap it performed. `.gitignore` still carries the
`CLAUDE.md.deepseek-backup` entry that swap produced (line 400); that entry is now dead and can
be removed once the profile is updated. If the profile still swaps, it will recreate
`CLAUDE.md` (and thus re-introduce the divergence this task removed).

## Notes

- The template's **wired** validators already target `AGENTS.md`; `validate-claude-md.py` and
  `validate-reasonix.py` are unwired leftovers that will fail if ever run standalone. They are
  template-owned and will simply be restored on the next upgrade — do not delete them, note it.
- `.ai/tests/validate-upgrade-script.py` writes its own throwaway `CLAUDE.md` inside a tempdir
  ("CLAUDE.md is a legacy project file that may exist in older projects"), so removing the real
  one does not affect it.
- Historical references left as-is by design: `.ai/completed/verify-config-fixes.md`,
  `.ai/plans/*.md`, `documents/CONVERSION-SUMMARY.md` (project-owned history), and the
  template-owned docs `.ai/skills/README.md` + `.ai/skills/upgrade-template/SKILL.md`.
- `.gitignore:400` carries `CLAUDE.md.deepseek-backup` — the profile-swap artefact. Removing the
  three files is only durable if the user's PowerShell profile no longer performs the swap.
  **User action item**, recorded in the completion note.
- `AGENTS.md` and `.github/copilot-instructions.md` contain no self-references, and `README.md`
  has none either.
