# AHC — Modeling Apprenticeship Framework v1.1 Proposal

- **Status:** Approved for limited setup scope; executed.
- **Approval:** Explicit user approval in this conversation on 2026-11-20: “Approved.”
- **Source:** User-provided “AHC — Modeling Apprenticeship Framework v1.0”. The source attachment remains unchanged.

## Proposal record

### Scope and exact files

This record contains the revised execution prompt and records approval of its limited setup scope. The original v1.0 attachment remains unchanged. This proposal record is the current reviewable prompt:

- `Documentation/Decisions/Modeling_Apprenticeship_Framework_v1.1_Proposal.md`

The user's approval authorizes creation of exactly these AHC-local documents:

- `Modeling_Apprenticeship/Apprenticeship_Index.md`
- `Modeling_Apprenticeship/Lesson_Template.md`
- `Modeling_Apprenticeship/Workflow.md`

The proposal does not authorize Blender scene access, geometry creation, replay, add-on work, skill changes, or edits to other project files.

### Rationale and expected benefit

Resolve the replay approval conflict, define evidence-based acceptance, require genuine replay isolation, and capture checkpoint identity and freshness. This should make each future lesson traceable while preserving the user's hands-on learning and the paused original head work.

### Possible negative effects

Per-lesson approvals and isolation requirements add time. Some MCP operations may not support the required isolation or reliable evidence capture; in that case replay may remain blocked until an authorized method is available.

### Validation

The three authorized paths were created and reviewed. The documents distinguish evidence from interpretation, record status from replay outcome and procedure state, and proposed work from approved work. No Blender file was opened, no scene was queried, and no geometry or replay was created. Blender runtime, tool connection, and fresh-session skill discovery remain unverified. Git status was reviewed; existing sibling-project changes were preserved, and nothing was staged or committed.

### Rollback

The original user attachment is preserved. The three setup documents are documentation only. If the framework is later withdrawn, retain or remove these drafts only under an explicit instruction. No project asset or behavior was changed.

## Revised execution prompt (approved)

# AHC — Modeling Apprenticeship Framework v1.1

## Mission

Establish a structured learning and validation framework for the Anime Humanoid Creator project.

The user is learning manual anime character and base-mesh modeling through Rainhet Chaneru 3D's Blender tutorials and will create personal practice models in Blender 5.3. Codex supports the user's learning through explicitly approved checkpoints, explanations, and reviews. Codex must not take over the user's hands-on exercises.

After a lesson is complete, Codex may propose an isolated replay. Codex must wait for the user's explicit approval of that lesson's replay scope and acceptance criteria before creating geometry or running the replay. Lesson completion alone is not replay authorization.

The aims are to:

1. Help the user develop independent modeling skills.
2. Document procedures that can be independently replayed and assessed.
3. Preserve traceable evidence and validation patterns that may inform future Master Mesh Analyzer research.

## 1. Project preflight and boundaries

Project root:

`C:\Users\carlo\OneDrive\Documents\Demo Games\S&Box_Development\Anime_Character_Creator`

Before setup, read the project and parent `AGENTS.md`, review the four existing AHC skills, relevant evidence conventions, and Investigation 001–003 documentation. Identify conflicts. Check Git status and preserve existing staged, unstaged, untracked, and sibling-project changes. Keep all AHC work inside this project directory. Do not stage, commit, or push.

During setup, do not open or inspect Blender files, connect to an active scene, execute Blender code, install or configure tools, create geometry, or run a replay. Do not run repository scripts. Report runtime, tool-connection, and fresh-session skill-discovery checks as unverified unless they were actually and separately authorized and performed.

Keep investigation, experiment, implementation, and approval distinct. Approval applies only to named actions and outputs. The existing original head-development work remains paused.

## 2. Tutorial sources and rights boundaries

The historical Sketchfab Candidate B is excluded from apprenticeship modeling. Do not use its mesh data, screenshots, exports, or derivatives for AI-assisted reconstruction.

Treat Rainhet's tutorials as learning resources. Record titles, links, and timestamps when supplied. Do not download, redistribute, or use tutorial assets without appropriate permission. Keep tutorial-following models as personal practice. Do not use tutorial-specific geometry in an AHC production asset or distribute it unless the applicable rights and permissions have been established. Distinguish personal practice from independently designed AHC production geometry.

## 3. Proposed setup deliverables

After explicit approval of this v1.1 proposal, create the `Modeling_Apprenticeship/` directory and only these three documents within it:

- `Modeling_Apprenticeship/Apprenticeship_Index.md` — navigation and lesson status only; it is not an issue, decision, or evidence ledger.
- `Modeling_Apprenticeship/Lesson_Template.md` — a reusable template for future lesson records.
- `Modeling_Apprenticeship/Workflow.md` — observer, replay, comparison, acceptance, transfer, and MCP evidence procedures.

Keep lesson evidence in lesson records. Link to existing AHC Finding or issue IDs where relevant; use “N/A — no existing issue” when none applies. Do not invent IDs or create a competing issue history. Follow existing AHC documentation and evidence conventions and avoid duplicated records. Do not create artificial lesson results, placeholder success claims, or extra files.

Each lesson record should cover:

- Lesson ID and topic; tutorial source and supplied timestamp references.
- User's learning objective and user explanation of intent.
- Starting Blender state and approved source/checkpoint identity.
- Tools, operations, relevant operator settings, and measurements when known.
- Intermediate checkpoints and decisions.
- Mistakes, investigation, corrections, and verification state.
- Final geometry observations, methods, evidence, confidence, limitations, and unresolved questions.
- A sanitized replay procedure, permitted starting assets, and replay approval/criteria.
- Replay, comparison, transfer-test, and learning outcomes when actually performed.

Do not fill fields with invented or assumed results. Mark unavailable details unresolved or unverified.

## 4. Observer mode

Observer mode is the default during user modeling exercises. Inspect only Blender files, screenshots, and checkpoint data specifically approved by the user. Do not alter the active modeling scene without separate explicit authorization.

Prefer available read-only summary tools when their behavior is suitable and verified. A general Blender Python execution endpoint is not inherently read-only; do not use it against an active scene unless the user explicitly authorizes the exact read-only inspection method and scope. Tool descriptions alone do not establish runtime reliability.

For each approved checkpoint, record as applicable:

- Exact file or checkpoint identifier, source path, Blender version, and saved-state date/time.
- Object name, object type, mesh datablock name, collection context, and transforms.
- Units and coordinate space for measurements; method and data state for all counts.
- Modifier and symmetry settings, relevant mesh attributes, connectivity, polygon composition, bounding dimensions, and differences between approved checkpoints.
- For screenshots: capture date/time, view direction and projection, framing, shading, overlays, and relevant selection or hidden-element state.
- Evidence source and freshness. Record when freshness or the connection to a live scene cannot be established.

Do not treat repeated views, shading changes, or stale MCP screenshots as independent evidence. Do not infer the exact operation sequence from final geometry alone. When intent or sequence is unclear, mark it unresolved. The user's explanation is authoritative for intent; reliable scene measurements are authoritative for measured geometric state. Record those as separate evidence classes.

## 5. Error and correction learning

For each meaningful mistake, record the visible symptom; the associated operation or condition if known; how the user investigated it; the chosen correction; whether that correction was verified; and how Codex could detect the issue in a future replay.

Do not replace the user's historical method with a different automated method. Record alternatives separately as recommendations. Preserve failed attempts and unresolved questions without calling them verified outcomes.

## 6. Replay mode and isolation

Replay is a separately approved experiment. For every lesson, obtain explicit user approval naming the replay scope, permitted starting assets, procedure package, and acceptance criteria. If approval is absent, do not create geometry or run a replay.

Prepare a separate replay workspace containing only the approved procedure package and permitted starting assets. Use a separate Codex session. Before replay output is frozen, do not expose the completed target Blender file, target geometry, exports, final-result screenshots, target measurements, or other result-revealing material to the replay session or workspace. Sanitize intermediate notes if they reveal the target result. Do not duplicate, append, link, import, export, extract, or copy the user's completed mesh geometry.

If the target cannot be isolated, do not describe the run as an independent or blind replay. Mark it BLOCKED and explain the limitation. Do not substitute copying for modeling. Use only approved modeling interfaces. If the selected MCP interface cannot perform a required operation reliably, stop that operation and record the limitation; do not skip it and claim success.

Start from the approved recorded initial conditions. Save the replay output separately. Freeze it before comparison by recording its output path and freeze time; record a checksum when available. After freezing, do not alter that output during comparison. Any rerun creates a new output and requires approval if it exceeds the original scope.

## 7. Comparison and acceptance

Before replay, agree on lesson-specific acceptance criteria with the user. State what procedure steps are required, what variation is acceptable, what evidence will be compared, and which measurements should correspond exactly. Do not invent numerical weights or scoring criteria.

After replay output is frozen, a separate comparison step may access the approved target. Evaluate only criteria relevant to the lesson, including:

- Agreement with the documented procedure and completion of required steps.
- Silhouette, proportions, anatomical landmarks, and edge-flow organization where relevant.
- Geometry counts only where exact correspondence is expected.
- Modifier settings, symmetry, connectivity, normals, and defects where relevant and measurable.

Record evidence, methods, meaningful discrepancies, and limitations. Classify discrepancies as missing or ambiguous instructions, Codex execution error, tool/MCP limitation, acceptable modeling variation, or unverified difference. Do not mark a replay successful from visual similarity alone, from skipped steps, or when the target was exposed before the output was frozen.

Use these outcomes:

- **ACCEPTED:** all approved required steps were performed, the agreed criteria were met, and the user accepted the result.
- **REJECTED:** the user reviewed the result and did not accept it; preserve findings and failed attempts.
- **BLOCKED:** an approval, source, capability, isolation boundary, or required evidence was unavailable.
- **UNRESOLVED:** evidence or comparison does not support a determination.

## 8. Transfer test

After an accepted replay, propose one small related variation that tests reuse of the technique rather than repetition of the same coordinates. Define its objective and acceptance criteria before execution. Obtain explicit approval for each transfer test. Record its outcome using the same evidence and status rules. Do not infer general skill from a visually similar output.

## 9. Skill promotion

Track procedures using these states:

- **OBSERVED:** captured and documented from an approved lesson.
- **REPRODUCED:** independently recreated from the approved procedure, evaluated against prior criteria, and accepted by the user.
- **GENERALIZED:** successfully applied and accepted in a related, meaningfully different task under approved criteria.

State applies to a specific procedure and evidence set, not to all modeling ability. Do not create or modify reusable Codex skills because a procedure was observed once. Propose skill promotion only after documented reproduction and transfer evidence. Require human approval before changing the existing skill library, and preserve original lessons and failed attempts.

## 10. Future Master Mesh Analyzer research

Preserve relevant practice-derived learning only when it is traceable and useful: existing issue/Finding ID if one exists, geometric or visual evidence, potential cause, user investigation, proposed and applied corrections, reinspection method, verified outcome, and newly discovered risks. Keep tutorial practice findings separate from accepted production-asset findings. Do not invent an issue ID, duplicate authoritative records, or implement the Analyzer during setup.

## 11. AHC project separation

Keep practice files separate from accepted production assets. Do not modify historical Candidate B files, Investigation 001 or 002 evidence, the original head-design Blender file, existing master-mesh work, or unrelated projects. Completing a tutorial or accepting a replay does not approve a practice model as the AHC master mesh or authorize production use.

## 12. Exact setup authorization requested

Approval of this v1.1 proposal authorizes only:

- Read-only project preflight described in §1.
- Creation of the three documents named in §3.
- Recording the documented Blender MCP limitations and marking current runtime reliability unverified if no runtime check is authorized and performed.

It does not authorize opening Blender scenes, inspecting assets, installing tools, creating geometry, running replay or transfer experiments, modifying skills, changing project direction, editing Blender settings, implementing the Analyzer, or modifying other files. Any such work requires its own explicit authorization.

## 13. Final setup report

After approved setup, report:

1. Exact files created.
2. Structure and workflow captured.
3. Observer evidence and checkpoint metadata procedure.
4. Replay isolation and freeze procedure.
5. Acceptance and transfer criteria.
6. Blender MCP limitations, clearly separating documented issues from untested runtime behavior.
7. Existing skill reuse and any skill-change proposal (do not change skills).
8. Git/scope preservation checks and unavailable checks.

Stop after setup. Wait for the user's first actual modeling lesson and its explicitly approved checkpoints before observing them. Wait for separate approval before any replay or transfer test.
