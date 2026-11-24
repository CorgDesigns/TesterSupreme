# Setup 001 Proposal — AHC Research and Evidence Skills

- Date: 2026-11-19
- Status: Approved for the limited Setup 001 scope
- Approval: Explicit user authorization in this conversation: “Approved, used the newly updated prompt.”
- Supporting issue IDs: Not applicable. This is a new AHC project setup; no AHC issue history exists.

## Scope

Create four AHC-local, instruction-only skills under `.agents/skills/` and create or minimally update the AHC root `AGENTS.md`:

- `ahc-blender-mesh-audit` — collect reproducible, read-only mesh and datablock measurements during a later authorized investigation.
- `ahc-humanoid-topology-review` — assess visible humanoid topology, anatomy, stylization, and possible morph constraints while separating observation from hypothesis.
- `ahc-evidence-review` — validate evidence-backed findings, confidence, limitations, and recommendations using a compact finding record.
- `ahc-learning-and-governance` — preserve authorized decisions and research context without creating a competing history system or expanding scope.

If AHC has no existing decision-record process, this file is the one bootstrap proposal authorized by Setup 001. Do not create additional ledgers or modify the parent repository’s proposal records or schemas.

## Expected benefit

Establish consistent, reusable boundaries for future AHC mesh audits and topology reviews, while keeping measurements, visual observations, hypotheses, and approved decisions distinct.

## Negative-effect analysis

Four skills can create routing overlap; their scopes and handoffs must remain distinct. The parent repository ignores `.agents/`, so these local skills may not appear in Git status or be portable to another checkout. Do not change `.gitignore` under this proposal. Runtime discovery in an AHC-root Codex session must be verified separately.

## Validation approach

Review each skill’s `SKILL.md` structure and frontmatter, check scope handoffs, and walk through documented hypothetical scenarios. Do not load a Blender file or invoke Blender MCP against the active scene. Report Blender runtime and fresh-session skill discovery as unverified if they cannot be checked through the authorized methods.

## Authorization boundary

This approval covers only this proposal record, the four specified skill files, and the AHC root `AGENTS.md`. It does not authorize Investigation 001, opening or modifying Blender assets, topology decisions, add-on implementation, dependencies, configuration changes, executable scripts, additional skills, or changes in the parent repository or sibling projects. Any scope expansion requires approval.

## Rollback and remaining gap

If the skill framework is later withdrawn, remove or supersede the four skill definitions and AHC-local guidance through a separately approved change; preserve this proposal as the record of the original authorization. Fresh-session skill discovery remains to be verified.
