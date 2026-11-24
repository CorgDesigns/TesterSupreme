# AHC — Investigation 002 Candidate B Consolidated Review

**Status:** Documentation-only synthesis of existing evidence. Candidate B remains provisional; no master mesh is approved.  
**Candidate:** B, object Retopo_-_Base, mesh datablock Retopo_-_Base. Manual screenshots and notes attribute M001–M009 to Master_Mesh_Evaluator_Testing.blend, collection Female_Base_Meshes_B. This identity is source-reported, not reverified by opening the file.  
**Decision:** Defer any topology revision and all Blender-file work. Source, author, license, and authority for internal derivative use remain unresolved under AHC-I001-F006.

## Sources

- [Investigation 001 — Female Candidate Mesh Evaluation](Investigation_001_Female_Meshes.md): measured structure F001–F006, from the original Master_Mesh_Evaluator.blend inspection.
- [Investigation 002 — Visual Topology](Investigation_002_Visual_Topology.md): visual findings M004–M009 and evidence registers.
- [Investigation 002 — Manual Findings](Investigation_002_Manual_Findings.md): preserved M001–M003.
- [Candidate B Issue Map](Candidate_B_Issue_Map_v001.md): authoritative registry for this consolidation's mapped items.

The M-series reports attribute their screenshots to the testing copy. Investigation 001's structural measurements were collected from the original evaluator. Do not transfer normalization, file state, or visual claims between those files without a verified comparison.

## Evidence synthesis

### 1. Measured structural facts

Investigation 001 reports that Retopo_-_Base is a single connected, edge-closed, quad-dominant mesh with 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 Blender-calculated loop triangles. Its faces are 2,928 quads, 12 triangles, and 2 n-gons. The audit found one vertex-edge component, zero boundary edges, zero wire edges, and zero edges used by more than two faces. It also reports a UVMap and no modifiers, shape keys, or vertex groups. These are measurements of the original evaluator's mesh datablock, not new measurements of the testing copy. See I001 F002 and the method/table in Sections 1 and 3.

The same report states that the B retopo objects have identity scale, rotation 90 degrees about X, and approximate world bounds 3.03 × 0.49–0.50 × 3.38 m in the original scene. The scene was Metric, scale 1.0, and no normalization was applied. These dimensions are scene-space facts, not validated target human proportions. See I001 F002 and Section 3.

Other comparison context relevant to the provisional lead: I001 reports Candidate A as fully triangulated with four boundary edges (F001), Candidate C as 51 separate mesh objects rather than one stored continuous mesh (F004), no candidate armature modifiers or deformation data (Sections 1 and 3), and incomplete visual coverage at that investigation stage (F005). These facts do not rank artistic quality.

### 2. Direct visual observations

M001 records a broad front-view body silhouette and testing-copy transform display. Its source image was unavailable for independent review during this documentation pass, so retain it as a provided manual-review note. The source note describes location/rotation zero, unit scale, and displayed dimensions about 3.03 × 0.492 × 3.38 m after the user-reported testing-copy normalization. Those values apply only to the testing copy and are not a target character scale or a remeasurement of the original.

M002 and M003 show a featureless visible head surface in front and right-side views and a qualitatively redirected edge arrangement near the lower jaw/neck transition. The front views support absence of recognizable facial features on the shown front surface; side views support absence of discernible side-profile nose, ear, lip, or mouth forms. Jaw-to-neck flow is a visual inspection concern only. Exact connectivity, hidden surfaces, valence, severity, and deformation are unverified. See the preserved manual findings and their evidence-access note.

M004–M009 extend the visual review to shoulders/chest/upper back, three-quarter shoulders and armpits, waist through upper thighs, lower legs, feet, and arms/hands. The visible forms include breast-shaped chest regions, broad upper-back polygons, changing edge direction at major transitions, a simplified undivided forefoot without visible individual toes, and separate fingers and angled thumbs. Static screenshots do not establish connectivity, symmetry, joint-loop quality, or morph performance. Same-direction shading pairs improve edge visibility but do not add independent view angles. See the corresponding M findings and evidence tables in Investigation 002.

### 3. User-reported process or file state

The M001–M003 supplement reports that, in the testing copy only, the user used Origin to Geometry, centered the object, and applied transforms. The manual record reports zero location/rotation, unit scale, and the dimensions above. This was not independently checked against the file during this pass.

M004–M009 source briefs attribute screenshots to the testing copy and Blender 5.3, but the report states that filepath, normalization, and runtime details are not visible or independently confirmed in the screenshots. These are attributed metadata, not fresh runtime findings.

### 4. Confirmed limitations relative to explicit requirements

No confirmed topology defect or mandatory reconstruction is established by the evidence set. The repository guidance describes a semi-realistic anime humanoid objective and a long-term feminine, masculine, and androgynous design goal, but it does not define measurable face, chest, toe, or joint requirements or acceptance criteria.

Accordingly, the featureless visible face and undivided visible forefoot are recorded as observations and potential capability gaps, not as red/confirmed limitations. M002's facial topology remains explicitly unapproved for AHC; that is a review disposition, not evidence that the whole body is unsuitable. M008 conditions toe reconstruction on an approved foot requirement.

### 5. Untested deformation or morph hypotheses

The manual findings propose inspection of potential stress around the jaw/neck, shoulders/armpits, lower-abdominal/groin convergence, knees/ankles, elbows/wrists, finger roots, and thumb root. They also identify possible interactions between body and digit proportions. These are hypotheses or verification needs, not observed failures. No deformation, rigging, shape-key, or morph test is recorded.

### 6. Desired customization capabilities not demonstrated

Potential future controls mentioned in the findings include expressive anime facial features, face proportions, chest/shoulder forms, waist/hip/abdomen/thigh proportions, leg proportions, ankle/foot forms, individual toes, arm proportions, hand proportions, finger spacing/length, and thumb size/position. These are candidate design capabilities, not approved requirements. No control or morph has been implemented or demonstrated.

### 7. Reusable candidate structures

The measured compact, connected, edge-closed B retopo surface remains a provisional structural lead for further evaluation (I001 F002). The visual findings also identify the simple head volume as a possible starting volume for planned facial retopology and the visible hands/digits as useful proportion references (M002, M009). These are limited research advantages, not a reuse or derivative-use authorization. Provenance must be resolved first.

### 8. Unresolved or apparently contradictory evidence

- Candidate source, author, license, and permission for internal derivative use are unresolved (I001 F006). A mesh's presence, name, or location does not establish permission.
- I001's dimensions and transforms describe the original evaluator; M001 describes a user-normalized testing copy. Similar approximate dimensions do not prove identical state or identity.
- M001's full-body screenshot was not available for independent review in this pass.
- M004's right-side view shows an open-looking region and a Hide Selected notice; M005 shows no similarly large gap. Temporarily hidden geometry is plausible, but neither evidence set verifies visibility state or connectivity. Do not call this a hole.
- Cyan/red edge overlays and M009's red proximal faces have unresolved meaning.
- Exact symmetry, regional connectivity, valence, self-intersections, anatomical loop placement, whole-body silhouette from multiple views, detailed knee loops, complete plantar topology, and deformation behavior remain unverified.

## Critical review

A separate critical pass was completed by the same agent that prepared this synthesis; it is not an independent review. The main overclaim risks are treating screenshot absence as proof of absent hidden geometry, treating view-level similarity as exact symmetry, inferring morph readiness from a static T-pose, and reading topology quality from counts. Intentional explanations remain plausible: a blank head may be a base volume, simplified toes may match an unconfirmed original use, and visible edge redirects may be intentional construction choices. The current record supports further evidence gathering, not repair.

## Revision recommendation

**DEFER.** No explicit acceptance criteria, agreed target morph, source-use authority, or verified localized mesh boundary supports a specific change. If a later proposal is made, state the requirement it serves, target an authorized disposable copy, define visual and technical validation, and account for neighboring-region, UV, morph, rigging, and clothing risks. No geometry change is authorized here.

## Milestone status

Documentation outputs were prepared from existing reports and user-supplied notes. The provenance gate remains unresolved, so Blender Stages B–F are **BLOCKED**. No Blender scene-facing tool was called and no .blend file was opened.
