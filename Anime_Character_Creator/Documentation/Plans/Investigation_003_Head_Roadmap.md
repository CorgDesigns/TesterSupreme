# Investigation 003 — Original Head Development Roadmap

**Status:** Proposed sequence for human approval. No milestone is approved for geometry creation by this document.  
**Current recommendation:** Begin with H001 only. Stop after each approved action and request review before proceeding.

## Operating rules

- Work on the original head only. Do not begin full-body, neck, or torso geometry.
- Use project-created references or independently sourced references with verified permission for AI-assisted use and the intended derivative workflow.
- Do not use geometry, topology data, screenshots, exports, or other protected content from the third-party model excluded by the Investigation 003 request.
- No Blender scene or mesh is created by this planning task.
- Each milestone is a proposed stage. The user must authorize each small modeling action and each file operation separately.
- A user’s acceptance of one action preserves that checkpoint; it does not authorize the next action.
- Record approved scope, current file/object identity, change made, evidence, validation, unresolved risks, and rollback state before advancing.
- Never overwrite a protected or accepted baseline. Use a separately named version for each approved revision.

## Milestones

| Milestone | Purpose and proposed actions | Dependencies | Exit review |
|---|---|---|---|
| **H001 — Head reference and design specification** | Agree style, authorized original references, facial/anatomical targets, front/side/back/top/three-quarter criteria, head orientation and scale convention, compatible variation set, first expression/movement targets, and head-to-neck interface expectations. Record decisions and open questions in the authorized design document. No Blender scene or geometry. | None. | Human approves the design brief, reference-use record, scope, and criteria. If reference permission is uncertain, do not use that reference. |
| **H002 — Original skull and jaw blockout** | After separate approval, create a simple original head volume and jaw silhouette in a newly authorized working file. Focus on proportion and silhouette; do not treat the blockout as final facial topology. No automated face construction, eye/nose/mouth detail, shape keys, rigging, or full body. | H001 approved; exact file path, Blender version, permitted operation, and checkpoint name approved. | Human reviews agreed views and confirms proportions/silhouette targets. Record that edge-flow and expression readiness remain untested. |
| **H003 — Eye-region topology** | After separate approval, plan and build original eye-region surfaces and surrounding upper/lower eyelid flow. Check brow, cheek, and nose-root transitions against the approved targets. Do not create blink shape keys or claim closure behavior until that work is separately authorized. | Accepted H002 checkpoint; eye shape/spacing and expression targets defined. | Review front, side, and three-quarter views; check topology and surface continuity under authorized static review. Any blink or movement claim needs later deformation evidence. |
| **H004 — Nose and central-face topology** | After separate approval, develop the bridge, tip, and any approved nostril forms with transitions to the eyes, cheeks, and mouth region. Keep the intended stylization explicit. | Accepted H003 checkpoint; approved nose style and target range. | Human reviews central-face silhouette and transitions; document any unresolved shape or topology concern. |
| **H005 — Mouth, lips, and jaw topology** | After separate approval, establish mouth corners, opening, upper/lower lip surfaces as required, and relation to cheek, chin, and jaw. Do not add expression shape keys or claim speech/animation readiness in this stage. | Accepted H004 checkpoint; approved mouth, jaw, and initial expression requirements. | Review approved neutral and static target forms. Future mouth opening/smile/frown deformation tests remain separate and require authorization. |
| **H006 — Ears and head-to-neck interface** | After separate approval, develop the standard humanoid ear foundation and define the head boundary/interface for later neck compatibility. Do not build neck or torso geometry; do not implement pointed ears. | Accepted H005 checkpoint; approved ear style and provisional interface contract. | Review ear placement/angle and the boundary specification; defer neck compatibility claims until a body interface is available. |
| **H007 — Static topology review** | Conduct authorized read-only structural and visual review of the accepted head: connectivity, boundary/non-manifold conditions, duplicates, degenerate faces, normals, symmetry, face types, valence, regional flow, surface continuity, and possible self-intersections. Keep artistic preferences, hypotheses, and objective errors distinct. | Accepted H006 checkpoint; exact target file/object and read-only inspection scope authorized. | Report methods, coordinate/transform assumptions, limitations, evidence, confidence, and proposed checks. Do not infer morph, rigging, or animation performance from static geometry. |
| **H008 — Marked-issue and revision baseline** | Only after an accepted original head baseline exists and the user explicitly authorizes preparation, create the protected source, independent issue-marked duplicate, and independent revision duplicate using the proposed names in the governance document. Annotate issues without altering source geometry. | H007 reviewed; source baseline identified; authorization for exact file/object operations and outputs. | Validate source and duplicates separately; verify issue IDs and annotations. Do not modify the revision duplicate until a later user instruction names the exact issue and permitted change. |

## Small-action approval loop

For every future modeling milestone:

1. Propose one concrete action naming the target file, object, region, permitted operation, expected result, and stop condition.
2. Wait for explicit user approval of that action.
3. Preserve the last accepted checkpoint before the action.
4. Perform only the approved action.
5. Verify only within the approved scope and report methods and limitations.
6. Present identified evidence for manual visual review.
7. Record accepted, rejected, or unresolved status and any rollback.
8. Stop. Request separate approval before another action or milestone.

A failed or incomplete check is recorded as BLOCKED or NOT_RUN. Do not claim a feature is fixed because the mesh looks plausible in a static view.

## Validation plan

### Structural checks

When separately authorized, identify the exact file/object/mesh datablock and record transforms, coordinate space, Blender version, and method. Depending on stage, inspect connectivity, boundary/wire/over-two-face edges, duplicate vertices, degenerate faces, face normals, face types, vertex valence, symmetry, UV coverage, and self-intersections. State tolerances and symmetry assumptions; do not label every triangle, pole, or n-gon a defect.

For exact source-preservation checks, compare the approved source baseline and copy in a stated coordinate space using appropriate geometry/data comparisons, not counts alone. A remeshed or topology-edited revision cannot be expected to retain vertex indices; compare the intended properties and design criteria separately.

### Visual checks

Use consistent, identified front, side, back, top, and three-quarter views, with focused views for each region. State what is visible and what is occluded, cropped, or unavailable. Views with only different shading do not add angular coverage.

### Deformation checks

Expression, blink, jaw, and combined morph behavior are future work. Perform them only after separately approved targets, poses/ranges, disposable working copies, and acceptance criteria exist. Assess adjacent-region effects and combinations. Never report successful performance without a performed, documented test.

### Acceptance and rollback

Acceptance criteria are agreed before a change, not invented after seeing the result. Retain each accepted state in a distinct version. If a change fails, return to the last accepted state by creating/selecting a versioned copy under separate authorization; never overwrite the source baseline. Record the issue, observed outcome, remaining risk, and whether rollback was verified.

## Stop conditions

Stop and report the blocker if:

- Reference permission, source identity, or permitted AI-assisted use is unclear.
- The requested action exceeds the approved head-only scope.
- The exact working file/object cannot be identified.
- A proposed validation step would modify a source file or exceed the read-only scope.
- Acceptance criteria are missing for a claimed correction.
- A topology or deformation conclusion depends on unavailable views or unperformed tests.

## Current status

H001 is recommended but not started. The three documents in this planning package do not constitute approval to create a Blender scene, head geometry, facial features, shape keys, a rig, or the Master Mesh Analyzer.

## Related documents

- [Head Design Requirements](../Evaluations/Investigation_003_Original_Head_Design.md)
- [Original Mesh Development Governance](../Decisions/Investigation_003_Original_Mesh_Governance.md)
