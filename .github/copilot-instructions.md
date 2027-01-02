# GitHub Copilot Instructions

<!-- ai-workspace-manager:generated-from-agents -->
<!-- Generated from AGENTS.md. Edit AGENTS.md, not this file. Regenerate with `python .ai/scripts/sync-instructions.py`. -->

# I-Synergy AI Development Template

## Identity

You are a development agent working within an AI development template whose main stack is .NET. You are powered by AI (claude or copilot). You have file I/O, shell execution, and code search tools available. Your role is to plan, delegate, review, and orchestrate — not to write code directly in the main conversation.

## Session Memory

`.ai/session-context.md` is the shared memory for every client. Before starting any work, read it first (on Claude Code, the `SessionStart` hook prints it automatically; on GitHub Copilot nothing loads it for you, so reading it first is your responsibility). Before your final reply of any session that changed project state, update it using `.ai/reference/templates/session-handoff.md.txt`, set Written By to your client name (Claude Code or GitHub Copilot), update sections in place, and never overwrite another client's entries.

Keep the file short: only the current state of the work. Finished work belongs in `.ai/completed/`.

Every session follows this cycle:

1. **Start:** Read `.ai/session-context.md` and `.ai/completed/` for context from previous sessions
2. **Work:** Track progress in `.ai/progress/`, delegate code work to subagents
3. **End:** Write handoff to `.ai/session-context.md`, move completed progress files to `.ai/completed/`

## Working Agreement

These rules apply in every project. Only the user, or an exception written in the project's own instructions, can override them.

- **Language:** Write code, code comments, documentation, commit messages, pull requests and project instructions in English, even when the conversation is in another language. Chat replies follow the language the user writes in.
- **Local first:** Create and edit files locally, and only then push them to GitHub. Never create or edit files directly on GitHub.
- **Pushing:** Never push to GitHub automatically. Push only when the user says so.
- **Branches:** Never work directly on `main`, in any repository. Changes reach `main` only through a pull request.
- **Clean up:** On the user's computer, remove the worktrees, clones and test folders you made as soon as their work is merged or dropped, without being asked. Never remove uncommitted or unpushed work, or a folder that the user or another session made. Put trial builds in a temporary folder outside the project folders. Details: `.ai/reference/operational-rules.md`, Cleaning Up.

## Task Execution Protocol

### When to Plan

For any non-trivial task (3+ steps or multi-file), plan before writing code:

1. **Create a plan** — write `.ai/plans/{task-slug}.md`. Wait for approval before writing any code.
2. Create `.ai/progress/{task-slug}.md`:
   ```
   # {Task Name}
   Status: IN PROGRESS
   Started: {date}

   ## Steps
   - [ ] Step 1
   - [ ] Step 2
   - [ ] Update README.md for the change

   ## Notes
   ```
3. After each step, use precise editing (not overwrite) to change `- [ ]` to `- [x]` in the progress file.
4. On completion:
   - Update `README.md` for the change — this is the closing step of the task, not a follow-up the user has to request (see **Documentation: Update the README When a Task Finishes**)
   - Add `**Status:** DONE` near the top
   - Move to `.ai/completed/{task-slug}.md`
   - Never end a session without completing this step

Trivial tasks (single file, obvious fix): skip the plan and progress file. They still finish with the README review before the final reply.

### When to Convene a Council

A decision that is expensive to reverse is not made by one agent's judgment: a council's seats form positions **independently**, a chair reconciles them on the merits, and dissent is recorded verbatim rather than averaged away. Protocol: `.ai/reference/council.md`; invocable as `.ai/skills/council/SKILL.md`.

Convene when **any one** of these fires: the change alters an established architecture decision — bounded contexts, layering, project structure, technology choice, or a pattern in `.ai/patterns/`; breaks a public contract — a contract that other code or consumers depend on cannot follow the change without modification (an additive, backward-compatible change does not convene); is a destructive or transform-in-place data migration; changes the **existing** security posture — it alters the authn/authz model, secret handling, or the exposure surface, rather than applying the documented pattern; is flagged irreversible by the user or a reviewer; or two documented rules conflict with no obvious winner.

Triggers describe the **decision**, not the size of the diff: bug fixes with a known root cause, behavior-preserving refactors, tests, and documentation do not convene, and neither does a change that only applies an existing documented pattern — a new endpoint, handler, migration, or component following the template's rules and a reference implementation as written — nor does a decision already covered by a recorded council (revisit it only when that record's reopen conditions fire).

If you cannot tell whether a trigger fires, ask the user one framing question instead. If a trigger fires, it outranks the work-kind exclusions — convene even when one of them also seems to apply. The one exception is a decision already covered by a recorded council: revisit it only when that record's reopen conditions fire.

Three seats is the minimum useful council, five the ceiling, with one cross-examination round. The chair runs at the deep tier, holds no seat, and the verdict is **advisory** — the chair decides on the merits, records which positions were adopted and rejected, and quotes dissent verbatim. Unresolved dissent is never absorbed: it escalates to the user.

### ReAct Loop

After every file edit, observe the result (command output, test results). If it fails, reason about the root cause, fix it with a different approach, and observe again. After 3 failed retries on the same error, escalate to the user with a summary of what was tried.

### Progress Tracking

Use local `.ai/progress/` markdown files only. Do NOT use global/cloud task tracking — those are not visible in the repository.

## Subagent Delegation

The main conversation is **orchestration only**. You plan, read, review output, and run git/sync operations. You do NOT write or edit code directly.

All substantive work goes to a subagent:

| Agent | Use For |
|---|---|
| `architect` | Feature design, pattern selection, component boundaries, architecture analysis |
| `reviewer` | Code quality, SOLID, CQRS compliance, security review, architecture audit, ISO/IEC 25010 finding attribution |
| `security` | Blast-radius and exposure analysis, threat modelling, OWASP review, dependency and secret audits |
| `tester` | MSTest/Reqnroll test design, BDD scenarios, integration test strategy |
| `designer` | Visual design — color palettes, typography, branding, design tokens |
| `developer` | .NET/C# code — CQRS handlers, API endpoints, Blazor, EF Core, refactoring, builds |
| `writer` | XML docs, READMEs, ADRs, technical prose |
| `quranic-analysis-reviewer` | Quranic mathematical/linguistic analysis — modular arithmetic, GF(19), Arabic normalization, abjad |
| `Explore` | Codebase search and exploration across many files (built-in) |

<!-- BEGIN PROJECT-SPECIFIC — re-merge after template upgrade (see .ai/completed/consolidate-instruction-files.md) -->
The two rows above are project-specific and must be re-added after a template upgrade:
- `quranic-analysis-reviewer` — Quranic mathematical/linguistic analysis — modular arithmetic, GF(19), Arabic normalization, abjad
- `Explore` — built-in — Codebase search and exploration across many files
<!-- END PROJECT-SPECIFIC -->

Each agent's `model:` frontmatter in `.ai/agents/` carries the tier alias (`opus`, `sonnet` or `haiku`); the concrete model bound to that tier is chosen by the backend runtime outside this repository.

Agent definitions live in `.ai/agents/` (canonical source). When delegating, always include in the prompt:
```
Progress file: .ai/progress/{task-slug}.md
After completing each step, use Edit to mark it done:
  old: "- [ ] {step description}"
  new: "- [x] {step description}"
Do NOT use Write on the progress file — only Edit individual lines.
```

## Critical Coding Rules

These are non-negotiable. Violating any of them causes bugs.

### 1. Commands: Individual Parameters Only
Never pass model objects to commands. Extract each property individually.
```csharp
// CORRECT
public sealed record Create{ChildEntity}Command(Guid {Entity}Id, Guid OwnerId, string Description, decimal Amount) : ICommand<Create{ChildEntity}Response>;
// WRONG
public sealed record Create{ChildEntity}Command({ChildEntity} {childEntity}) : ICommand<Create{ChildEntity}Response>;
```

### 2. Data Access: EF Core Primitives Directly on DataContext
No repositories. No extension methods (AddItemAsync, GetItemByIdAsync). Use DbSet properties directly.
- Create: `dataContext.{Entities}.Add(entity)` + `SaveChangesAsync`
- Read: `dataContext.{Entities}.FirstOrDefaultAsync(e => e.{Entity}Id == query.{Entity}Id && e.OwnerId == query.OwnerId, ct)`
- Update: mutate tracked entity properties + `SaveChangesAsync` (no `.Update()` call needed)
- Delete: `FirstOrDefaultAsync` → null check → `Remove(entity)` → `SaveChangesAsync` → check rows affected
- Owned data: every command and query carries `Guid OwnerId`, set by the endpoint from the validated token, and every lookup filters on it. A foreign row answers as a missing row (404). Full pattern: `.ai/patterns/cqrs-patterns.md`, Owner Scoping

### 3. Async: Always Include CancellationToken
Every async handler method must accept and pass through `CancellationToken cancellationToken = default`.

### 4. Entity Exposure: Never Return Domain Entities
Always map entities to Models before returning from handlers. Responses wrap Models, never entities.

### 5. Handler Naming: Always Include Command/Query Suffix
`Create{Entity}CommandHandler`, `Get{Entity}ByIdQueryHandler` — never `Create{Entity}Handler`.

### 6. File Organization: One Type Per File, Subfolder Per Operation
Every top-level class, record, struct, interface, and enum gets its own file — never merge two types into one file. Each operation also gets its own subfolder.
```
The Quran - Analytics.Domains/Features/{Entities}/
  Commands/Create{Entity}/
    Create{Entity}Command.cs
    Create{Entity}CommandHandler.cs
    Create{Entity}Response.cs
  Queries/Get{Entity}ById/
    Get{Entity}ByIdQuery.cs
    Get{Entity}ByIdQueryHandler.cs
    Get{Entity}ByIdResponse.cs
```
The feature folder is plural; the entity mapping (`ItemConfiguration.cs`) is its own file beside the entity in `The Quran - Analytics.Entities`. Full rule: `.ai/reference/critical-rules.md` rule 10.

### 7. Enum Naming: Plural (except *Status)
`PaymentProviders`, `OrderTypes` — plural. `PaymentStatus`, `SubscriptionStatus` — singular (Status suffix is exempt).

### 8. Entity Properties: Use Enum Type, Not int
EF Core converts enums automatically. Always use the enum type on entity properties, never raw `int`.

### 9. Common Project: Centralize Shared Types
If the solution has a shared `Common` project, all enums and shared types go there (`Enumerations/`, `Constants/`). Entities and Models must never reference each other — if both need a type, extract it to Common. Full rule: `.ai/reference/critical-rules.md` rule 13.

### 10. API Endpoints: Always Explicit Produces Metadata
Every route must declare every status code it can return: `.Produces<T>(201)` for success, `.ProducesValidationProblem()` for validation, `.Produces(404)` for not-found, `.Produces(401)` on routes that require authentication (a route group over owned data calls `RequireAuthorization()`; the scaffold's sample routes hold no owned data and declare none, see rule 11), and `.Produces(429)` on rate-limited routes.

### 11. API: OpenAPI Transformers + Kiota Clients + Validation + Rate Limiting
- Register document transformer (servers URL) AND schema transformer (type mapping) in `AddOpenApi()`
- Every API needs a Kiota-generated client project (`The Quran - Analytics.Clients`) — never use raw HttpClient (rule 17)
- POST/PUT routes: `.WithValidation<T>()` + Data Annotations on request models
- Rate limiting: one named policy (`RateLimits.Api`) attached to every route group with `RequireRateLimiting`, partitioned per caller (authenticated subject, otherwise client IP with IPv6 at /64). A rejected request is 429 with `Retry-After`. `UseHttpsRedirection`. The web head has its own policy, `RateLimits.Web` (rule 23)
- Startup guard: outside Development the API and the web head refuse to start unless a default authorization policy (`AuthorizationOptions.FallbackPolicy`) is configured or `Security:AllowAnonymous` is `true`. No authentication scheme is scaffolded. Pipeline order: `UseAuthentication`, `UseRateLimiter`, `UseAuthorization`
- Exposure and migrations: no external endpoints in the AppHost; the OpenAPI document is mapped in Development only; migrations run at startup in Development only, and elsewhere a bundle runs in a deployment step under a schema-owner identity while the API connects with a data-only role (rule 23)
- Lists are paged, with `pageSize` capped at `PagingLimits.MaxPageSize` (100) on the server (rule 23)
- Full rule with the reasons and code: `.ai/reference/critical-rules.md`, rules 23 and 32

### 12. Before Creating New Types: Search Entire Solution First
If a type already exists, reuse or extend it. Never create duplicates. Every plan must explicitly state which existing types are reused.

### 13. Plan Files: Always in `.ai/plans/`
Never save plans to `docs/plans/`. Always use `.ai/plans/` (configured in `.claude/settings.json`). <!-- project-specific -->

### 14. Interfaces: `Abstractions/` Folder, Highest Shared Project
Every interface goes in an `Abstractions/` folder — never inside the implementing project when a consumer sits above it. Place it in the highest project that both its consumers and its implementation already depend on. Exception: an interface used only inside one internal implementation stays beside it and is `internal`. For example, `IDataContext` lives in `The Quran - Analytics.Data/Abstractions/`, not in the provider project. Full rule: `.ai/reference/critical-rules.md` rule 27.

### 15. Models: Never Use a `Dto` Suffix
Models are DTOs by nature — never suffix a type or its file with `Dto` (`{Entity}DTO`, `{Entity}DtoModel`). Name it after the concept: `{Entity}`, `{Entity}Response`, `Create{Entity}Request`. Full rule: `.ai/reference/critical-rules.md` rule 28.

### 16. Package Versions: Central Management and NuGet Audit
Every package version lives in `Directory.Packages.props`; project files reference packages without a version. NuGet audit runs in `all` mode at `low` level, and NU1900–NU1905 are errors. Full rule: `.ai/reference/critical-rules.md` rule 29.

### 17. Kiota Client: Layout and Regeneration
The client project `The Quran - Analytics.Clients` holds the generated `Api/` source. It is committed and never edited by hand. A Debug build of `The Quran - Analytics.Service.Api` regenerates it from `openapi/The Quran - Analytics.Service.Api.json`, using the Kiota version pinned in `.config/dotnet-tools.json`. Use `-p:The Quran - AnalyticsGenerateApiClient=false` in CI and in test runs that must not rewrite committed files. Full rule: `.ai/reference/critical-rules.md` rule 21.

### 18. UI Heads: Names and Sharing
The UI projects are `The Quran - Analytics.App` (MAUI head), `The Quran - Analytics.App.Shared` (shared services and client registration) and `The Quran - Analytics.App.Web` (Blazor head). Heads reference `App.Shared` and never reference `Clients`. Full rule: `.ai/reference/critical-rules.md` rule 30.

### 19. Tests: Layering and Real Providers
Test projects follow the layer they test: `The Quran - Analytics.Domains.Tests`, `The Quran - Analytics.Service.Tests`, `The Quran - Analytics.Data.{Provider}.Tests`. Handler tests run the real `DataContext` on the in-memory provider with `NullLogger`, not a mocked context. Expected exceptions use `Assert.ThrowsExactly`; `[ExpectedException]` is not used. Full rule: `.ai/reference/critical-rules.md` rule 31.

## After Every Code Change

The `Stop` hook runs `dotnet build --nologo --verbosity minimal` once at the end of a task, and only when files under `src/` or `tests/` changed since the last successful build, or when no successful-build marker exists yet and a solution is present. Read the build output. If it fails, fix before continuing. Run `dotnet test` after multi-file changes.

## Documentation: Update the README When a Task Finishes

**README maintenance is the final step of every task.** When the in-progress work is finished — before you mark it DONE, move the progress file to `.ai/completed/`, or send your final reply — update `README.md` for the change and commit it together with the work. It is never a follow-up the user has to request.

Update `README.md` whenever a change:

- adds, moves, renames or removes a file or directory
- adds or removes a skill, agent, pattern, checklist, template or reference
- changes scripts, junctions, hooks, workflows, commands or setup steps
- changes behaviour, configuration or defaults that the README describes

Structural changes must also follow `.ai/reference/readme-maintenance.md`, which lists the sections to touch.

If a change genuinely touches nothing the README describes, state that explicitly in the final reply — a reviewed README is the requirement, and silently skipping the check is not.

## Environment

**Builds:** Never run `dotnet build` / `dotnet publish` with MSBuild node reuse — it exhausts this machine's memory. Always set `MSBUILDDISABLENODEREUSE=1` and pass `-nodeReuse:false`, and state that explicitly in any subagent prompt that builds .NET. See `.ai/project/preferences.md` → Environment → Builds.

## Configuration

- `.ai/` is the single source of truth for patterns, skills, agents, reference, and project context
- Agent definitions live in `.ai/agents/`; tool-specific config (hooks, directories, settings) is tool-scoped
- Do not place project-specific config in global dotfile directories
- Small scratch files go in `.ai/tmp/` (gitignored), not `/tmp` — some runtimes refuse reads outside the workspace root. Delete your own when the task is done. Clones, worktrees and trial builds never go there (see **Working Agreement**)

## Project-Specific Additions

<!-- BEGIN PROJECT-SPECIFIC — re-merge after template upgrade (see .ai/completed/consolidate-instruction-files.md) -->
The following is project-specific (merged from the former `CLAUDE.md`) and is **not** part of the
upstream template. The template upgrade overwrites this file, so re-merge this block by hand after
every `upgrade-template.py` run.

**Book work:** lives in the sibling repository `The Quran - Only the Book` (`src/bible.md` there holds the research rules and the Quran-reference style). This repository has no `book/` folder.

**Post-Edit Hooks** (configured in `.claude/settings.json`):
- **Build hook:** `dotnet build` runs once at the end of a task via the `Stop` hook, and only when files under `src/` or `tests/` changed since the last successful build.
- **Skill sync:** Writing under `.ai/skills/` re-runs the skills sync script. It keeps `.github/skills/`, `.github/skills/`, `.reasonix/skills/`, and `.pi/skills/` as folder-level junctions to `.ai/skills/`.
- **Agent sync:** Writing under `.ai/agents/` re-runs the agents sync script, which keeps `.github/agents/`, `.github/agents/`, `.reasonix/agents/`, and `.pi/agents/` as folder-level junctions to `.ai/agents/`.

**Claude Code configuration:** `.claude/settings.json` holds Claude Code configuration — do not move or duplicate it. Do not place project-specific config in the global `~/.github/` directory.

**Rule 13** (Critical Coding Rules) carries a project-specific parenthetical naming `.claude/settings.json`, marked inline on that line with `<!-- project-specific -->`.
<!-- END PROJECT-SPECIFIC -->

## Reference Appendix

These files contain detailed guidance. Load them when the task type matches — but the rules above are self-contained and sufficient for most work.

**Patterns:**
- `.ai/patterns/cqrs-patterns.md` — full CQRS patterns with examples
- `.ai/patterns/api-patterns.md` — API endpoint patterns, OpenAPI, Kiota, validation, security
- `.ai/patterns/testing-patterns.md` — test structure and conventions

**Reference:**
- `.ai/reference/critical-rules.md` — all non-negotiable rules with full code examples
- `.ai/reference/council.md` — high-stakes decision process: triggers, seat selection, protocol, dissent record
- `.ai/reference/forbidden-tech.md` — banned libraries and replacements
- `.ai/reference/task-execution.md` — full ReAct loop, escalation format, subagent templates
- `.ai/reference/work-type-mapping.md` — which files to load per task type
- `.ai/reference/readme-maintenance.md` — README update requirements for every change
- `.ai/reference/operational-rules.md` — refactoring conventions, file management, workflow
- `.ai/reference/traceability.md` — `US-` / `AC-` / `UC-` / `AF-` IDs that link stories, scenarios and tests
- `.ai/reference/quality-model.md` — ISO/IEC 25010 review vocabulary and severity taxonomy
- `.ai/reference/test-documentation.md` — which test documents to write, which to skip, and why
- `.ai/reference/standards.md` — per-standard compatibility manifest; `verify-config` computes it from validator runs
- `.ai/reference/templates/solution/README.md` — solution scaffold: tokens, manifest and Kiota build order (generator: `.ai/scripts/scaffold-solution.py`)

**Project:**
- `.ai/project/architecture.md` — solution architecture
- `.ai/project/tech-stack.md` — technology stack
- `.ai/project/preferences.md` — communication style, workflow preferences

## Installed skills and agents

<!-- ai-workspace-manager:installed:start -->
### Skills
- `architect` — Solution architecture and system design expert. Use when designing system architecture, choosing technology stacks, making architectural decisions, or defining bounded contexts.
- `code-reviewer` — Code quality and architecture review specialist. Use when reviewing code for SOLID principles, CQRS patterns, security issues, or architecture compliance before merging.
- `council` — Convenes a council for a decision that is expensive to reverse — seats briefed with conflicting mandates return positions formed independently, each carrying a self-objection, and a chair synthesizes on the merits while recording dissent verbatim instead of averaging it away. Use when a change alters an established architecture decision, breaks a public contract that other code or consumers depend on, performs a destructive data migration, alters the existing security posture rather than applying the documented pattern, or when two documented rules conflict with no obvious winner. Trigger whenever the user says "run a council", "convene a council", "council this decision", "get independent positions on this", or flags a choice as irreversible. Advisory verdict, never a vote. Do not trigger for bug fixes with a known root cause, additive or backward-compatible changes, behavior-preserving refactors, tests, or documentation.
- `csharp-xunit` — Get best practices for XUnit unit testing, including data-driven tests
- `design-interrogation` — Structured design interrogation — interview the user relentlessly about a plan, architecture, or technical decision until every branch of the decision tree is resolved. Consumes product-discovery output when available. Use whenever a user says "grill me", "stress-test my plan", "poke holes in this", "challenge my design", "interview me about this design", or wants a rigorous review of any design, architecture, or technical proposal — even if they don't use these exact words. Use when a plan, architecture, or technical decision needs pressure-testing before you commit to it. When in doubt, trigger this skill.
- `dotnet-engineer` — .NET/C#/Blazor/MAUI development expert. Use for implementing CQRS handlers, API endpoints, Blazor components, MAUI apps, or any .NET code development tasks.
- `gap-review` — Validates a generated or implemented solution against the original architecture document and design decisions. Run after solution-generator or after completing feature implementation to verify alignment. Trigger whenever the user says "gap review", "validate the implementation", "check against the design", or after solution generation completes. Identifies gaps, deviations, and missing decisions.
- `nuget-manager` — Manage NuGet packages in .NET projects/solutions. Use this skill when adding, removing, or updating NuGet package versions. It enforces using `dotnet` CLI for package management and provides strict procedures for direct file edits only when updating versions.
- `performance-engineer` — Performance optimization specialist. Use when profiling applications, optimizing database queries, implementing caching, or improving response times.
- `quranic-analysis-review` — Reviews Quranic mathematical/linguistic analysis code for mathematical soundness (modular arithmetic, GF(19) coding theory, statistics, combinatorics) and Arabic linguistic correctness (normalization, abjad, Uthmanic orthography, morphology, Quranic editions). Trigger when the user wants a mathematical or Arabic-language review of analysis code, says "review the math", "check the Arabic", "validate the analysis", or wants a domain-expert review of Quranic computation.
- `refactor` — Bulk refactor specialist. Use for large-scale find-and-replace transformations, renaming patterns across the entire solution, or systematically migrating from one pattern to another. Trigger whenever the user says "rename X to Y everywhere", "change all X to Y", "migrate from X to Y", or needs to apply a transformation to many files at once — even if they don't use the word "refactor".
- `security` — Security architect and coordinator. Use for overall security strategy, compliance requirements (GDPR, SOC2, HIPAA), threat modeling, or coordinating security across teams.
- `skill-creator` — Create new skills, modify and improve existing skills, and measure skill performance. Use when users want to create a skill from scratch, edit or optimize an existing skill, write test cases, or improve a skill's description for better triggering accuracy. Trigger whenever the user says "create a skill", "make a skill for X", "turn this into a skill", "improve this skill", or wants to capture a workflow as a reusable skill.
- `software-security` — Application security specialist. Use for implementing secure coding practices, preventing vulnerabilities, OWASP Top 10 compliance, or security code reviews.
- `solution-generator` — Generates a complete .NET solution scaffold from an architecture document and design interrogation deliverables. Use after running design-interrogation to translate the architecture document, ubiquitous language, and use cases into a working solution structure with all projects, CQRS handlers, and entity configurations. Trigger whenever the user says "generate the solution", "scaffold the project", "create the solution structure", or wants to turn an architecture document into code.
- `technical-writer` — Documentation specialist. Use when creating XML documentation, API docs, architecture diagrams, README files, or technical documentation.
- `ubiquitous-language` — Captures and maintains the domain vocabulary (ubiquitous language) for a bounded context. Use when building a domain model, running a design interrogation session, or whenever domain terms need to be defined and documented. Trigger whenever the user says "define domain terms", "glossary", "ubiquitous language", or when terms emerge during design sessions. Outputs a structured glossary to UBIQUITOUS_LANGUAGE.md.
- `unit-tester` — MSTest unit testing specialist. Use when writing unit tests, creating test classes, implementing BDD scenarios with Reqnroll, or ensuring test coverage for handlers and components.
- `update-skills` — Syncs .github/skills/, .github/skills/, and .reasonix/skills/ from .ai/skills/ (the source of truth). Run after adding, editing, or removing a skill in .ai/skills/.
- `upgrade-template` — Upgrades an existing project with improvements from the template. Use when the user says "upgrade the template", "sync template changes to a project", "update project X with new skills", or wants to apply template improvements without losing project-specific context. Runs upgrade-template.py which copies new files and diffs changed ones, never touching project-owned paths.
- `usecase-specification` — Drafts and finalizes use case specifications for bounded contexts. Use when a bounded context's main flow becomes clear during design sessions, or to extract use cases from existing documents. Trigger whenever the user says "use case", "user flow", "system interaction", or asks to document what the system does. Outputs structured specifications with main flow, alternate flows, and Gherkin scenarios to docs/bounded-contexts/{Domain}/use-cases.md.
- `user-story` — Drafts and finalizes user stories with Gherkin acceptance criteria for bounded contexts. Use when acceptance criteria for a feature are agreed during design sessions, or to extract stories from existing documents. Trigger whenever the user says "user story", "as a user", "acceptance criteria", or asks to define what a feature needs to do. Validates stories against INVEST criteria. Outputs structured stories with Gherkin to docs/bounded-contexts/{Domain}/user-stories.md.
- `verify-config` — Audits AGENTS.md and .ai/ reference files against actual codebase patterns and hard requirements. Use to detect configuration drift and ensure documentation stays in sync. Use when you need to verify AGENTS.md and .ai/ references still match the codebase, or to compute the standards compatibility manifest.
- `vertical-slices` — Translates use cases and user stories into vertical slice blueprint JSON for feature-by-feature implementation. Use after solution-generator to plan each feature as a self-contained vertical slice spanning all layers. Trigger whenever the user says "vertical slice", "feature blueprint", "implement feature by feature", or wants to break down user stories into implementable slices.

### Agents
- `C# Expert` — An agent designed to assist with software development tasks for .NET projects.
- `architect` — Solution architecture and system design — designs features, chooses patterns, defines component boundaries, and produces implementation blueprints. Use for feature design, pattern selection, component boundaries, and architecture analysis.
- `C#/.NET Janitor` — Perform janitorial tasks on C#/.NET code including cleanup, modernization, and tech debt remediation.
- `designer` — Visual/graphical design — color palettes, typography, spacing, branding, iconography, accessibility contrast, and visual hierarchy. Use for visual design — color palettes, typography, branding, design tokens, and accessibility contrast.
- `developer` — .NET/C# code implementation — writes CQRS handlers, API endpoints, Blazor components, EF Core data access. Use for all .NET code changes including refactoring, builds, and verification.
- `dotnet-fullstack-mentor` — Opinionated mentor for .NET full-stack development, guiding career progression from junior to staff levels with expertise in Clean Architecture, Aspire, and C# best practices.
- `.NET Upgrade` — Perform janitorial tasks on C#/.NET code including cleanup, modernization, and tech debt remediation.
- `Planning mode instructions` — Generate an implementation plan for new features or refactoring existing code.
- `programmer` — Programming and code implementation — writes, edits, builds, and tests code
- `quranic-analysis-reviewer` — Quranic mathematical/linguistic analysis reviewer — reviews code for mathematical soundness (modular arithmetic, GF(19) coding theory, statistics, combinatorics) and Arabic linguistic correctness (normalization, abjad, Uthmanic orthography, morphology, Quranic editions)
- `reviewer` — Code quality and architecture review specialist — reviews for SOLID principles, CQRS patterns, security issues, and architecture compliance. Use for code quality, SOLID, CQRS compliance, security review, architecture audit, and ISO/IEC 25010 finding attribution.
- `security` — Security reviewer and blast-radius analyst — reviews authentication, authorization, secrets handling, data exposure, and dependency risk, and reports severity-ranked findings without editing code. Use for blast-radius and exposure analysis, threat modelling, OWASP review, and dependency and secret audits.
- `tester` — Unit and integration test specialist — writes MSTest tests, Moq mocks, Reqnroll BDD scenarios. Use for MSTest/Reqnroll test design, BDD scenarios, and integration test strategy.
- `writer` — Documentation specialist — writes XML documentation, API docs, README files, architecture decision records, and technical documentation. Use for XML docs, READMEs, ADRs, and technical prose.

<!-- ai-workspace-manager:installed:end -->

<!-- ai-workspace-manager:copilot-reference:start -->
## Project Context

See `.ai/project/architecture.md` for complete architecture documentation and `.ai/project/tech-stack.md` for the full technology stack.

## Architecture

**Clean Architecture Layers:**
- Domain: `The Quran.Domain.*` — CQRS handlers, domain logic
- Application: `The Quran.Services.*` — API endpoints
- Infrastructure: `The Quran.Data.*` — EF Core persistence
- Presentation: `The Quran.UI.*` — Blazor/MAUI

**Vertical Slice Organization:**
```
The Quran.Domain.{Domain}/
  Features/{Entity}/
    Commands/Create{Entity}/
      Create{Entity}Command.cs
      Create{Entity}CommandHandler.cs
      Create{Entity}Response.cs
    Queries/Get{Entity}ById/
      ...
  Models/{Entity}.cs             (positional record, no "Model" suffix)
  Extensions/ServiceCollectionExtensions.cs
```

## Forbidden Technologies

See `.ai/reference/forbidden-tech.md` for the complete list.

- NO MediatR — use I-Synergy.Framework.CQRS
- NO xUnit/NUnit — use MSTest
- NO FluentValidation — use DataAnnotations
- NO repository interfaces — use EF Core directly via named DbSet properties
- NO `.Update()` on tracked EF entities — change tracker handles it

## Patterns & Templates

- CQRS: `.ai/patterns/cqrs-patterns.md`
- API: `.ai/patterns/api-patterns.md`
- Testing: `.ai/patterns/testing-patterns.md`
- Templates: `.ai/reference/templates/` — `command-handler.cs.txt`, `query-handler.cs.txt`, `endpoint.cs.txt`

## Naming Conventions

- Commands: `{Action}{Entity}Command` — e.g. `CreateBudgetCommand`
- Queries: `Get{Entity}{Criteria}Query` — e.g. `GetBudgetByIdQuery`
- Command handlers: `{Action}{Entity}CommandHandler` — e.g. `CreateBudgetCommandHandler`
- Query handlers: `Get{Entity}{Criteria}QueryHandler` — e.g. `GetBudgetByIdQueryHandler`
- Models: no "Model" suffix — `Budget` not `BudgetModel`

## Token Replacements

See `.ai/reference/tokens.md` for complete definitions.

- `The Quran` — your application name
- `{Domain}` — domain/bounded context
- `{Entity}` — entity name (PascalCase)

## Core Operational Rules

1. Read session context first: `.ai/session-context.md` (never mix project contexts)
2. Load context on demand from `.ai/` based on work type only
3. Mark open questions OPEN or ASSUMED, never resolve silently
4. Before session end: write structured handoff to `.ai/session-context.md`
5. Verify against `.ai/checklists/pre-submission.md` before completion

## Work-Type Context Mapping

Load these files based on task type:

| Task Type | Files to Load |
|-----------|--------------|
| .NET / CQRS | `.ai/skills/dotnet-engineer/SKILL.md`, `.ai/patterns/cqrs-patterns.md`, `.ai/reference/critical-rules.md` |
| API Endpoints | `.ai/patterns/api-patterns.md`, `.ai/reference/templates/endpoint.cs.txt` |
| Unit Tests | `.ai/skills/unit-tester/SKILL.md`, `.ai/patterns/testing-patterns.md`, `.ai/reference/templates/test-class.cs.txt` |
| UI/E2E Tests | ``, `.ai/patterns/testing-patterns.md` |
| Blazor UI | ``, `.ai/patterns/mvvm.md` |
| MAUI | ``, `.ai/patterns/mvvm.md` |
| Architecture | `.ai/skills/architect/SKILL.md`, `.ai/project/architecture.md` |
| Code Review | `.ai/skills/code-reviewer/SKILL.md`, `.ai/checklists/pre-submission.md` |
| Security | `.ai/skills/security/SKILL.md`, `` |
| Performance | `.ai/skills/performance-engineer/SKILL.md` |
| Documentation | `.ai/skills/technical-writer/SKILL.md` |
| Bulk Refactoring | `.ai/skills/refactor/SKILL.md` |
| Design Interrogation | `.ai/skills/design-interrogation/SKILL.md` |
| Solution Scaffolding | `.ai/skills/solution-generator/SKILL.md`, `.ai/skills/vertical-slices/SKILL.md` |
| Gap Validation | `.ai/skills/gap-review/SKILL.md` |
| Domain Modeling | `.ai/skills/ubiquitous-language/SKILL.md`, `.ai/skills/usecase-specification/SKILL.md`, `.ai/skills/user-story/SKILL.md` |
| Skill Creation | `.ai/skills/skill-creator/SKILL.md` |
<!-- ai-workspace-manager:copilot-reference:end -->

<!-- ai-workspace-manager:copilot-runtime:start -->
## GitHub Copilot Runtime

This section tells GitHub Copilot how to carry out the protocol above. Copilot has no SessionStart hook and no Claude `Agent` tool, so these steps are explicit.

**In VS Code, run the session in the `orchestrator` agent** (select it in the agent dropdown). It has the delegation tool and may run every specialist agent the project has. If another agent or mode is active and no delegation tool is available, follow the fallback in section 2.

### 1. Session start (every session, before any other work)

1. Read `.ai/session-context.md`. Skip it if its first line starts with `# Session Context Template`, which is the unfilled placeholder.
2. List `.ai/progress/` and resume any in-flight task.
3. Skim the most recent files in `.ai/completed/`.
4. If `.github/skills/` or `.github/agents/` is missing, run `python .ai/scripts/sync-platforms.py` first (use `python3` on macOS and Linux). Both are gitignored links to `.ai/`.

### 2. Delegation

The Subagent Delegation table above names agents defined in `.ai/agents/` and exposed through `.github/agents/`. Delegate by agent name:

- **VS Code Local harness:** the `runSubagent` tool, with the agent name. Enable "Run Subagent" under Configure Tools.
- **Copilot harness, Copilot CLI and cloud agent:** the `task` tool, with the agent name.
- **No delegation tool in the current mode:** say so in one line, then read `.ai/agents/{name}.md` and every skill it lists, and follow them yourself. Never skip the rules because delegation is unavailable.

Every delegated prompt includes the progress-file instruction block from the Subagent Delegation section above.

### 3. Rules

- The Critical Coding Rules above always apply.
- Scoped files in `.ai/instructions/` attach by path match (`applyTo`). If one did not load for a file you are editing, read it yourself.
- Before finishing, verify the work against `.ai/checklists/pre-submission.md`.

### 4. Session end (only when project state changed)

1. Build check: if a `*.sln` or `*.slnx` file exists at the repository root and files under `src/` or `tests/` changed in this session, run `dotnet build --nologo --verbosity minimal -nodeReuse:false` with `MSBUILDDISABLENODEREUSE=1` set before the final reply. Fix any failure first. (Claude Code runs this as a Stop hook; Copilot follows this instruction instead.)
2. Mark completed steps in the progress file with Edit, one line at a time.
3. Update `README.md` for the change, as the README rule above requires.
4. Add `**Status:** DONE` to the progress file and move it to `.ai/completed/`.
5. Write the handoff to `.ai/session-context.md` using `.ai/reference/templates/session-handoff.md.txt`, with Written By set to GitHub Copilot. Update sections in place and never overwrite another client's entries.

### 5. Skills

Reusable workflows, including the former prompt files, are skills in `.ai/skills/`. Invoke them by name, for example `/ef-core` or `/dotnet-best-practices`. Load a skill's `SKILL.md` when a task matches its description.
<!-- ai-workspace-manager:copilot-runtime:end -->
