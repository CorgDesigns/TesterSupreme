# Investigation 003 — Original Head Design Requirements

**Status:** Initial design brief; requirements and technical recommendations are proposed for human review.  
**Scope:** An original head only. The neck is considered as a future connection interface; no neck, torso, body, face geometry, shape keys, rigging, or Blender scene is created by this document.  
**Authorization:** The Investigation 003 request authorizes these planning documents. It does not approve a reference, aesthetic choice, topology, asset-use right, or modeling action.

## 1. Goal and evidence basis

AHC’s user-stated long-term goal is a semi-realistic anime-inspired humanoid system with feminine, masculine, and androgynous presentations, customizable proportions, shared topology across compatible variations, and future facial expression, rigging, skinning, animation, and clothing support.

This document translates those goals into provisional head-design requirements. It does not report observations of a new mesh: no Investigation 003 geometry exists, no reference images were used, and no Blender file was opened. Statements below are either user-stated goals or design proposals. Any technical acceptance threshold remains open until agreed in H001.

## 2. Provisional requirements

| ID | Requirement class | Proposed requirement | Acceptance status |
|---|---|---|---|
| HR-001 | User-stated scope | Develop the head first; do not expand this milestone into full-body modeling. | Scope stated; no geometry action approved. |
| HR-002 | User-stated source boundary | Construct original geometry. Use only project-created references or references whose permissions explicitly cover the intended AI-assisted workflow and later uses. | Source-use gate must pass before each reference is used. |
| HR-003 | User-stated style goal | Aim for a semi-realistic anime-inspired head. | Style references, balance of anime exaggeration and anatomical detail, and approval criteria remain open. |
| HR-004 | User-stated variation goal | Plan feminine, masculine, and androgynous/intermediate face presentations without fixing initial reference proportions as permanent. | Target range and representative reference set remain open. |
| HR-005 | User-stated topology goal | Keep compatible head variations on consistent topology and vertex correspondence where that is feasible and approved. | The set of compatible variations and how incompatibilities are handled remain open; no topology is selected. |
| HR-006 | User-stated future capability | Plan facial regions to support expressive eyes, eyelids, mouth, and jaw movement in a later approved phase. | Expression list, control architecture, and acceptance criteria remain open. |
| HR-007 | User-stated future capability | Preserve later options for rigging, skinning, animation, clothing, and export. | Target rig, clothing coverage, and export requirements are not yet specified or tested. |
| HR-008 | Proposed technical constraint | Coordinate changes across neighboring face regions and evaluate combinations, not only isolated feature changes. | Provisional; validate against approved morph targets later. |
| HR-009 | Proposed governance constraint | Keep non-human features, such as pointed ears, as future extensions; do not increase the initial head scope to implement them. | Agrees with the stated initial scope; no non-human geometry is planned. |

## 3. Regional design brief

These are design questions and topology intentions, not construction instructions or approved artistic decisions.

### Cranium and skull

Plan front, side, back, top, and three-quarter silhouette requirements. Establish the desired forehead, crown, rear skull, width, height, depth, and volume distribution from authorized original references. Keep proportion variation available for the approved presentation range. Decide during H001 which forms should be global head controls and which should be local feature controls.

### Eyes and eyelids

Plan an eye-region topology that can accommodate the approved eye size, spacing, angle, shape, and eyebrow range. The eventual surface flow should provide a defined eyelid margin and surrounding loops able to support opening and closure without an abrupt collapse. The eye-region plan must include upper and lower lids, blink closure, and neighboring brow/cheek transitions. No eye geometry, eyelid geometry, or eye shape key is created now.

### Nose

Specify the intended stylization range from subtle nose forms to more visibly modeled bridge, tip, and nostril forms. Keep nose width and length changes coordinated with eye spacing, cheek volume, and mouth placement. Decide later whether nostril and tip forms need localized topology based on approved targets and visible deformation tests. No nose geometry is created now.

### Mouth and lips

Plan a mouth opening, corners, and upper/lower lip surfaces if the approved style and expression goal require them. The flow should account for mouth opening, smile/frown, lip thickness, width variation, and jaw movement without treating an animated mouth as a painted line. Define how lip, cheek, and jaw changes interact before topology is finalized. No mouth geometry or expression shape key is created now.

### Cheeks, jaw, and chin

Plan cheekbone and cheek-fullness changes alongside jaw width/angle and chin length/shape. Check that proposed controls do not cause unplanned gaps or volume loss around the mouth and lower eyelids. Define which combinations must share a common topology before any final loop layout is approved.

### Ears

Plan a standard humanoid ear foundation and its size, position, and angle variation. Treat pointed or elf-ear forms as a possible future extension; identify whether the standard ear layout leaves room for that extension without implementing it now.

### Head-to-neck interface

Define a future connection contract for boundary location, loop compatibility, head turns/bends, neck circumference, and neck-length changes. The first head milestone does not include neck or torso geometry. Interface dimensions, ring counts, and body dependencies remain open until a compatible body plan exists.

## 4. Proposed morph categories

| Category | Examples from the user’s goals | Constraints to resolve |
|---|---|---|
| Global head proportions | Head width, height/depth, forehead, cranium, jaw/chin proportions | Define the compatible presentation set and preserve silhouette targets. |
| Individual facial features | Eye size/spacing/angle, brow, nose width/length, cheek fullness, mouth width, lip thickness, ear size/position | Coordinate adjacent features; define whether controls are independent or paired. |
| Expression and movement | Blink, eye closure, brow movement, mouth opening, smile/frown, jaw movement | Choose a later deformation system and specify poses/ranges; static topology alone does not validate behavior. |
| Combined interactions | Larger eyes with narrower spacing; wider jaw with smaller mouth; smaller chin with fuller cheeks | Test approved combinations after individual targets; detect collisions, pinching, gaps, and silhouette drift. |
| Fantasy extensions | Pointed ears and other non-human humanoid options | Separate later scope and source/reference review; not part of the standard head milestone. |

These examples are future verification cases, not commands to create controls. No numerical morph range, polygon budget, or fixed facial proportion is proposed.

## 5. Open decisions for H001

The user and assistant should settle these before H002:

1. What original project reference material is available, and what permissions apply to AI-assisted use, derivative work, export, and intended distribution?
2. Which views and presentation range define the approved style? What degree of anime exaggeration is intended?
3. What head proportions and facial features must vary, and which variants are required to remain topology-compatible?
4. Which expressions and movements are required first, and what visible/technical evidence will count as acceptable?
5. What is the target orientation, scale convention, and future head-to-neck connection expectation?
6. Which regions should be symmetric in the base and which may intentionally vary?
7. What Blender file location and versioning rule should be approved before any working scene is created?

Until resolved, these decisions remain open; no reference is selected and no design is final.

## 6. Provisional acceptance framework

Before a milestone is accepted, agree on criteria that can be judged from identified views and authorized checks. Candidate criteria may include:

- The front, side, back, top, and three-quarter silhouettes match the approved design brief.
- Each supported face presentation stays within agreed visual targets.
- Eye opening/closure and mouth/jaw poses meet agreed non-collapse and silhouette criteria in later authorized deformation tests.
- Shared topology and vertex correspondence are preserved only for the agreed compatible set.
- The head boundary is suitable for a later approved neck connection.
- Structural checks distinguish objective geometry errors from style choices and hypotheses.

No thresholds or results are defined here. A static screenshot cannot establish morph, rigging, or animation compatibility.

## 7. Critical review and risks

Shared topology across every possible face variation may constrain the design; H001 must identify the compatible set instead of assuming all variations can share every feature or control. Eye, nose, mouth, and jaw topology are coupled, so modeling them as unrelated isolated islands may create later transition problems. Conversely, adding dense topology before style, references, and expression requirements are clear would add complexity without an acceptance target. An elf-ear requirement could expand scope prematurely. Future rigging, skinning, clothing, and export needs may also change the interface constraints.

The safest first step is H001: approve the original references, visual direction, variation set, expression list, and criteria before creating a blockout.

## Related documents

- [Head Development Roadmap](../Plans/Investigation_003_Head_Roadmap.md)
- [Original Mesh Development Governance](../Decisions/Investigation_003_Original_Mesh_Governance.md)
