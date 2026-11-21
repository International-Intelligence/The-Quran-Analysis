# Template Upgrade — Sync from I-Synergy/AI

**Status:** DONE
Started: 2026-10-06

## What Was Done

Applied the upstream template (`https://github.com/I-Synergy/AI`) to this project via
`.ai/scripts/upgrade-template.py`. Full upgrade — new files added, changed template-owned
files overwritten. No project-owned path was touched.

## Steps

- [x] Dry-run preview (`--dry-run --non-interactive`)
- [x] Confirm apply mode with user (full upgrade: add new + overwrite changed)
- [x] Run upgrade pass 1 — 62 added, 63 updated
- [x] Detected self-update did not take effect for the file walk (run 1 used the stale
      ownership list, so `AGENTS.md` and 6 `.ai/reference/*.md` files were missed)
- [x] Run upgrade pass 2 with the updated script on disk — 7 added, all previously-missed
      template-owned files landed
- [x] Verify with `python -m pytest .ai/tests` — 11 passed, 2 failed (see below)
- [x] Confirm junctions re-synced (`.claude|.github|.reasonix/{skills,agents}` → `.ai/`)

## Result

| Pass | Added | Updated |
|------|-------|---------|
| 1 | 62 | 63 |
| 2 | 7 | 0 |

New material includes `.ai/agents/security.md`, `.ai/skills/council/`, security /
performance / maui / winui / devops reference docs, 5 new reference templates,
`AGENTS.md`, `.ai/reference/{standards,council,quality-model,traceability,test-documentation,aot-and-trimming}.md`,
and 3 new validators.

`.claude/settings.json` merged: `SessionStart` session-memory hook, updated `Stop` build
hook, 3 new `additionalDirectories`.

## Follow-ups — RESOLVED 2026-10-06

Both red checks were resolved in a follow-up task
(`.ai/completed/template-upgrade-followups.md`), not by weakening any check.
`python -m pytest .ai/tests` now reports **13 passed, 0 failed**.

1. **`.github/copilot-instructions.md`** — the `## Session Memory` section was copied
   **verbatim** from `AGENTS.md` (user's explicit choice) so `validate-settings.py`
   TEST 4c passes. Note: marker 2 reads "In this template repository the file stays the
   unfilled placeholder", which is inaccurate here — `.ai/session-context.md` is a live
   file in this project. The wording was kept because the validator requires the exact
   string; revisit if the template ever makes the marker project-aware.
2. **`.ai/reference/standards.md` row 1 (`ISO/IEC/IEEE 29119-3:2021`)** — resolved by
   **producing a real artifact** rather than downgrading the manifest, because the
   manifest is template-owned and a hand-edited status reverts on the next upgrade run
   (manifest rule 3). Added `docs/slices/Ayah/Ayah.GetAyahById/test-plan.md`, a
   code-derived test plan for the real query slice. `validate-standards.py` now reports
   0 rows downgraded and 0 failures.

   Deliberately **not** created, because creating them would be false: a
   `docs/test-reports/{release}-test-completion-report.md` (version is `0.0.0` in
   `Directory.Build.props` — there has been no release) and any
   `docs/test-reports/incidents/TIR-*.md` (there are no incidents). The validator's
   `evidence_instances()` needs only one of the row's patterns to match, so the single
   genuine test plan holds the `Evidence` claim.
3. The upstream template **no longer ships `CLAUDE.md` / `REASONIX.md`** — it uses
   `AGENTS.md`. The legacy files remain in this project for the PowerShell profile
   swap; their dirty git state predates this task.

## Note on Script Behaviour

`upgrade-template.py` self-updates itself, but the running process keeps its original
`TEMPLATE_OWNED` list for that pass. A single run is therefore **not sufficient** after
a template ownership change — run it twice and confirm the second pass reports 0 added.

Did not touch: `.ai/project/`, `.ai/session-context.md`, `src/`, `tests/`,
`Directory.*.props`, `appsettings*.json` — all pre-existing working-tree changes.
