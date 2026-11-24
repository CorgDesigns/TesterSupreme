# Investigation 003 — Original Mesh Development Governance

**Status:** Proposed governance for human review; not an approved design decision or asset-use license.  
**Authorization record:** The Investigation 003 request authorizes creation of this document and the two companion planning documents. It does not authorize geometry, Blender scene creation, reference use, or implementation of the Analyzer.  
**Scope:** Future original head work only, under separately approved actions. No full-body development is included.

## 1. Source independence and reference control

The Investigation 003 request excludes the third-party model described there as Free Standard with a NoAI designation from AHC’s AI-assisted master-mesh workflow. This document records that project boundary only; it does not perform or extend source-specific AI analysis.

Do not use that model’s geometry, topology data, screenshots, exports, or other protected content as input to AI-assisted modeling, analysis, reconstruction, or generation. Do not duplicate, trace, retopologize, or transform it into the AHC head. Preserve historical Investigation 001 and 002 records without adding new source-specific AI analysis to them.

Before a new reference is used, record:

- Reference name, creator, source locator, and acquisition date.
- Applicable license or written permission.
- Whether AI-assisted inspection/input and derivative work are permitted.
- Intended downstream uses, including export and distribution, and any restrictions.
- Review state: verified, unresolved, or excluded.

Use project-created references or references with terms verified as compatible with the intended workflow. If any permission is uncertain, exclude that reference until resolved. File presence, a model name, or a broad license label alone does not establish permission for every planned use. No reference is approved by this planning document.

## 2. Approval states and scope control

Use these distinct states:

- **Proposed:** suggested design, workflow, change, or validation step.
- **Authorized:** exact action and target named by a user instruction.
- **In progress:** only the authorized action is being performed.
- **Accepted:** human review accepts the identified result and records the evidence.
- **Rejected / rolled back:** result is not accepted; return to the last accepted state through an authorized versioned operation.
- **Blocked / not run:** required source, permission, capability, evidence, or approval is unavailable.

Approval is bounded to named files, objects, actions, and validation. Approval to create planning documents does not approve any modeling step. Approval to make one mesh change does not authorize the next change, milestone, shape key, rigging, or full-body work.

The proposed roadmap is H001–H008. H001 is a recommended planning step, not an automatic execution order. The user must authorize H001 work and each subsequent small modeling action separately.

## 3. Protected baseline and three-mesh workflow

After an original head baseline exists and the user explicitly authorizes preparation, use the following proposed roles and names:

| Role | Proposed object | Rule |
|---|---|---|
| SOURCE | AHC_HEAD_SOURCE_LOCKED | Accepted, untouched source baseline. Never use it as a modeling target. |
| MARKED | AHC_HEAD_MARKED_ISSUES_v001 | Independent diagnostic duplicate. Add only authorized annotations or overlays; preserve source geometry and mesh attributes. |
| REVISION | AHC_HEAD_REVISION_v001 | Fresh independent duplicate of SOURCE, not MARKED. Use only for separately approved changes. |

Do not create these objects during planning. Hidden collections and selection restrictions are workflow safeguards, not true immutability. Protect the accepted source by separate file/version management and explicit validation. Do not save into or overwrite an original evaluation file.

Record exact project path, Blender version, object name, mesh datablock, collection, transforms, coordinate space, and relevant source-state metadata before future authorized operations. Record a checksum where useful and permitted. Verify protected source files before and after operations; distinguish an unchanged file hash from a geometry-level equivalence claim.

## 4. Issue and evidence records

Assign each material concern a stable, non-reused issue ID before creating a marker. The exact Investigation 003 issue-ID convention remains open for H001; do not repurpose Investigation 002 IDs.

For each material finding, use the compact AHC evidence-review fields:

- Finding or issue ID.
- Candidate/source file and exact object/mesh identity when available.
- Anatomical region.
- Measurement or observation method and view/state.
- Supporting evidence locator.
- Direct observation or measured result.
- Interpretation, classified as hypothesis when untested.
- Confidence and reason.
- Limitations, alternative explanations, or contradictory evidence.
- Smallest recommended verification step, marked pending approval.
- Current decision/approval state and outcome.

Classify content as measured, directly observed, user-reported, inferred/hypothesis, externally sourced, or unverified. Keep design requirements distinct from evidence and aesthetic preference. A static screenshot cannot establish connectivity, deformation, rigging, or morph compatibility. Do not mark a region fixed without the applicable verification.

Use annotations or non-mesh overlays for diagnostic labels where possible. Do not use UV seams or source-mesh attributes as generic issue labels. Every future marker must identify its issue, explanation, confidence, and next action. Multiple independent issues may share a region; preserve each ID separately. Element indices are temporary locators and do not remain stable through topology changes.

## 5. Proposed validation standard

When a user later authorizes a specific read-only or validation task, state the file, object, data state, Blender version, coordinate space, method, tolerance, exclusions, and result.

Relevant checks may include:

- Connectivity and connected components, including treatment of isolated vertices and wire-only components.
- Boundary, wire, and over-two-face edges reported separately.
- Duplicate vertices and degenerate faces under a stated tolerance/method.
- Face-normal consistency and orientation, interpreted for the intended surface rather than as a generic pass/fail.
- Face types, valence, edge-loop organization, symmetry assumptions, and surface continuity.
- Self-intersections and regional overlap where the chosen method can actually detect them.
- Preservation of unchanged regions and comparison with an accepted baseline.
- UV, shape-key, rigging, skinning, clothing, and export checks only when relevant and separately authorized.

Do not automatically classify a triangle, pole, or n-gon as an error. Separate objective geometry errors, design limitations, untested deformation hypotheses, aesthetic differences, and unresolved inspection findings. Do not claim morph or animation performance without an authorized deformation test.

## 6. Revision, regression, and rollback

For each separately approved change:

1. Name the exact issue ID, target file/object, permitted operation, and acceptance criteria.
2. Preserve the last accepted source and create a recoverable versioned working copy.
3. Make one bounded change.
4. Compare the result with the accepted source and the stated target criteria.
5. Check neighboring regions and applicable UV, vertex-correspondence, morph, rigging, clothing, or export risks only within the authorization.
6. Capture current identified views where visual review is needed.
7. Obtain human review and record accepted, rejected, blocked, or unresolved status.
8. Retain prior accepted states. Roll back through a new/selected versioned copy; never overwrite the protected source.

Acceptance criteria must be agreed before the change. If they cannot be stated, defer the change and gather the minimum missing requirement or evidence first.

## 7. Future Analyzer research

The manual process should create concise, traceable records that could later inform a separate Master Mesh Analyzer. The future tool must distinguish confirmed geometry errors from hypotheses, missing evidence, aesthetic differences, and desired capabilities. It must never claim a region is fixed without appropriate validation.

The Analyzer is not part of Investigation 003 planning deliverables and must not be implemented under this authorization.

## 8. Scope, benefit, risks, validation, and rollback of this proposal

- **Scope and exact files:** Create only Investigation_003_Original_Head_Design.md, Investigation_003_Head_Roadmap.md, and this governance document. No Blender assets, code, settings, skills, or prior investigation records are changed.
- **Rationale:** Establish a head-only, source-independent, approval-gated workflow before modeling begins.
- **Expected benefit:** Keep requirements, provenance, incremental actions, evidence, preservation, and future validation connected and reviewable.
- **Possible negative effects:** The governance may add process overhead or constrain choices before the style and compatible variation set are known. Therefore it remains proposed and should be adjusted through human review before H001.
- **Validation:** Check that each milestone has dependencies, a human review gate, evidence expectations, and a stop condition; confirm no proposed step is described as already approved or performed.
- **Rollback:** These are new documentation files. If rejected, retain them as historical drafts or remove them only under an explicit later instruction; no model baseline or project behavior is changed.
- **Approval state:** The request authorizes writing these documents. The governance content, design requirements, and roadmap remain proposed for human review; no modeling or reference-use approval is implied.

## Related documents

- [Head Design Requirements](../Evaluations/Investigation_003_Original_Head_Design.md)
- [Head Development Roadmap](../Plans/Investigation_003_Head_Roadmap.md)
