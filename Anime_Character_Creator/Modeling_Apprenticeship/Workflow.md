# Modeling Apprenticeship Workflow

This workflow governs documentation of user-led modeling lessons and any separately approved replay. It preserves the separation between observation, experiment, result, and approval described in the AHC project guidance.

## Scope and authority

- The user creates practice models through hands-on exercises. Codex observes or reviews only specifically approved checkpoints and supports the user's learning without taking over the exercise.
- This workflow does not authorize access to a Blender scene, a Blender file, screenshots, or checkpoint data. The user must name the material and permitted actions for each observation.
- Lesson completion does not authorize replay. Replay and each transfer test require separate, explicit approval naming scope, permitted starting assets, procedure package, and acceptance criteria.
- Approval covers only the named action and files. Do not modify the paused original head project, historical Candidate B material, prior investigation evidence, production assets, project settings, skills, or unrelated projects under this workflow.
- Keep decisions and issue history in their authoritative records. Lesson files may link to existing Finding or issue IDs; they do not create a second issue ledger.

## Source and evidence handling

Treat tutorial titles, links, and timestamps supplied by the user as learning-source references. Do not download or redistribute tutorial media or creator assets without appropriate permission. Keep tutorial-following models as practice. Production or distribution use requires established rights for any tutorial-specific content.

Classify evidence as **measured**, **directly observed**, **user-reported**, **inferred/hypothesis**, **externally sourced**, or **unverified**. Separate evidence from interpretation. Record methods, source identity, units or coordinate space where relevant, confidence and its reason, limitations, contradictory evidence, and any proposed verification. Mark proposed experiments as pending authorization.

Use the [AHC evidence-review guidance](../.agents/skills/ahc-evidence-review/SKILL.md) for material findings. Use a compact Finding ID record in its authoritative location and link to it from a lesson. Use `N/A — no existing issue` when there is no relevant issue or Finding ID; do not invent one.

## Observer mode

Observer mode is the default during a user's lesson. Before inspecting anything, confirm the exact authorized file/checkpoint and actions. Do not change the active scene's mode, selection, frame, visibility, modifiers, scene settings, data, or save state as a convenience.

Prefer a suitable read-only summary tool after verifying its semantics. A general Python execution endpoint has full scene access and is not inherently read-only. Use it only when the user explicitly authorizes the exact inspection method and scope; do not execute arbitrary repository scripts. If data is stale, inaccessible, or requires a mode change to read, stop and record the limitation.

For each approved checkpoint, record as applicable:

- Exact file/checkpoint identifier and source path; saved-state date/time; Blender version.
- Object type and exact object, mesh datablock, and collection names; transforms and shared-data context where relevant.
- Scene units, coordinate space, pose, method, and data state for measurements.
- Counts and their basis; connectivity method and treatment of isolated or wire-only components; modifier, symmetry, and relevant mesh-attribute state.
- For screenshots, capture date/time, view direction, projection, framing, shading, overlays, selection and hidden-element state, and source identity.
- Evidence freshness, method, exclusions, and limitations.

Investigation 002 recorded that MCP screenshot freshness could not be established in that session ([visual review](../Documentation/Evaluations/Investigation_002_Visual_Topology.md)). Treat screenshot freshness as unverified until checked for the current capture. Repeated images from the same view, or a shading change alone, do not establish independent visual coverage. Do not infer a modeling sequence from final geometry alone. The user's explanation is evidence of intent; reliable measured data is evidence of geometric state.

## Lesson record and error learning

Create a lesson record from [Lesson Template](Lesson_Template.md) only when an actual lesson has authorized checkpoints or user-provided information to record. The [index](Apprenticeship_Index.md) contains navigation and concise status only. Do not seed examples, fabricate results, or duplicate full evidence records.

Record meaningful mistakes with their visible symptom, associated operation or condition when known, the user's investigation, correction, verification state, evidence, and a future detection cue. Preserve the historical method. Record alternative procedures separately as recommendations.

Procedure states describe evidence for a particular procedure:

- **OBSERVED:** captured and documented from an approved lesson.
- **REPRODUCED:** independently recreated from the approved procedure, evaluated against prior criteria, and accepted by the user.
- **GENERALIZED:** applied and accepted in a related, meaningfully different task under agreed criteria.

Do not infer broader modeling ability from one result. Skill promotion is a separate proposal and requires human approval before editing the skill library.

## Replay approval and isolation

1. After a lesson is complete, propose a replay only if useful. State its scope, permitted starting assets, sanitized procedure package, required steps, acceptable variation, comparison evidence, and acceptance criteria.
2. Wait for explicit user approval of that lesson's replay. Without approval, do not create geometry, call a mutating interface, or run the replay.
3. Prepare a separate replay workspace and Codex session. Include only the approved procedure and permitted starting assets. Remove target-revealing details from intermediate notes.
4. Keep the completed target file, target geometry, target measurements, final-result screenshots, and exports out of the replay session and workspace until the replay output is frozen. Do not duplicate, append, link, import, export, extract, or copy the target mesh.
5. Reconstruct the model from the approved initial conditions using the learned procedure and permitted interfaces. Do not substitute copying for modeling.
6. Save to a separate output. Record its path and freeze time; record a checksum when available. Do not alter the frozen output during comparison.
7. If target isolation cannot be maintained, a required operation cannot be performed reliably, or evidence is unavailable, stop and mark the replay `BLOCKED` or `UNRESOLVED` with the reason. Do not claim independent replay success.

If a rerun exceeds the approved scope, obtain new approval. A replay output is an experimental artifact, not an accepted AHC production asset.

## Comparison and acceptance

Agree lesson-specific criteria before replay. State which steps must be followed, which measurements are expected to match, which alternatives are valid, and how the evidence will be compared. Do not invent scoring weights. Exact vertex identity or counts are required only when the lesson calls for exact correspondence.

After output freeze, a separate comparison may inspect the approved target. Evaluate relevant items such as:

- Required procedure steps and agreement with documented settings.
- Silhouette, proportions, landmarks, and edge-flow organization.
- Geometry counts when exact correspondence is expected.
- Modifier settings, symmetry, connectivity, normals, and defects when relevant and measurable.

Record each meaningful discrepancy as missing/ambiguous instruction, Codex execution error, tool/MCP limitation, acceptable modeling variation, or unverified difference. A visual match by itself is not acceptance.

Use these replay outcomes:

- **ACCEPTED:** required approved steps were performed, criteria were met, and the user accepted the result.
- **REJECTED:** the user reviewed and declined the result; preserve the evidence and failed attempt.
- **BLOCKED:** required approval, source, capability, isolation, or evidence was unavailable.
- **UNRESOLVED:** available evidence does not support a determination.

Keep lesson record status, replay outcome, and procedure state separate in the index and lesson record.

## Transfer tests

After an accepted replay, propose a small related variation to test whether the procedure transfers beyond the original coordinates. Define objective and criteria first, then obtain explicit approval before execution. Use the same isolation, evidence, and outcome rules. A successful transfer supports `GENERALIZED` for that procedure only.

## Skill routing

- Use [ahc-blender-mesh-audit](../.agents/skills/ahc-blender-mesh-audit/SKILL.md) for authorized, read-only structural measurements and datablock inventories.
- Use [ahc-humanoid-topology-review](../.agents/skills/ahc-humanoid-topology-review/SKILL.md) for authorized visual anatomy, stylization, edge-flow, and possible morph constraints.
- Use [ahc-evidence-review](../.agents/skills/ahc-evidence-review/SKILL.md) to check material findings and recommendations before publication.
- Use [ahc-learning-and-governance](../.agents/skills/ahc-learning-and-governance/SKILL.md) for approval boundaries, provenance, and decision recording.

Do not change or add skills under this workflow. Any later skill proposal requires a separate recorded proposal and explicit approval.

## MCP and setup limits

Tool descriptions do not establish a live Blender connection or safe read-only behavior. During this documentation setup no Blender file was opened, no scene was queried, and no runtime or tool-connection check was performed. Those checks remain **UNVERIFIED**.

Investigation 002 documents a prior session where screenshot freshness could not be established. Treat that as a recorded historical limitation; current behavior has not been tested. In future authorized work, report limitations actually encountered and distinguish them from untested capabilities. Do not claim MCP support, reliability, or failure without corresponding evidence.
