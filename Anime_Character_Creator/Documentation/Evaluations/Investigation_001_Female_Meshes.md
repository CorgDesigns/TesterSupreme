# AHC Investigation 001 — Female Candidate Mesh Evaluation

**Date:** 2026-11-19  
**Status:** Structural audit completed; detailed visual review and provenance remain incomplete.  
**Decision state:** No candidate is selected or approved. Candidate B, Retopo_-_Base, is a provisional lead for further evaluation only.

## 1. Investigation summary

The authorized comparison file was open at:

`C:\Users\carlo\OneDrive\Documents\Demo Games\S&Box_Development\Anime_Character_Creator\Master_Mesh_Evaluator.blend`

Blender MCP responded to read-only requests and reported Blender 5.3.0. The file was saved and clean at the start and end of inspection. The comparison covered the requested collections and exact candidate objects. No geometry, modifier, material, scene, or file data was intentionally changed or saved. The original active object, empty selection, and viewport settings were restored after a temporary focus call selected a candidate.

The measured structural evidence favors Retopo_-_Base as the least complex single-surface topology to examine next: it is a single connected, edge-closed, quad-dominant mesh with a UVMap and 2,939 vertices. This does not establish good facial or joint edge flow, usable deformation, or permission to use the source. Its provenance and detailed anatomy remain unknown. Candidate C is a 51-object assembly rather than one continuous mesh. Candidate A is fully triangulated and has a small four-edge boundary loop. None has shape keys or vertex groups.

Only an overview screenshot was usable. The available screenshot path did not provide reliable fresh close-ups after viewport focus calls; detailed views of face, joints, hands, and feet are therefore marked unverified. No candidate has been ranked by numerical score.

## 2. Scope, instructions, and preservation

- Project root verified as `C:\Users\carlo\OneDrive\Documents\Demo Games\S&Box_Development\Anime_Character_Creator`; Git root is the parent `S&Box_Development` repository.
- Applicable AHC and parent AGENTS.md instructions were reviewed. No conflict with the authorized read-only investigation and this report was found. Existing sibling-project modifications and untracked work were preserved.
- The four AHC skill names appeared in this session’s available skill catalog, and their local SKILL.md files were read: ahc-blender-mesh-audit, ahc-humanoid-topology-review, ahc-evidence-review, and ahc-learning-and-governance. A separate fresh-session discovery check was not performed here.
- Active file identity was confirmed through Blender MCP. The .blend reported is_saved=true and is_dirty=false both before and after inspection. The .blend1 backup was not opened.
- No production mesh was edited, no .blend was saved, and no standalone screenshot or other output was created. Only this authorized report file and its parent directory were added.

## 3. Method and technical inventory

Measurements used Blender 5.3.0 read-only Python over original mesh datablocks. Vertices, edges, polygons, loops, polygon side counts, transforms, UV layers, shape keys, groups, materials, and modifiers were read directly. Blender’s calculated loop triangles were obtained with Mesh.calc_loop_triangles(). Vertex-edge components were counted by unioning edge endpoints; face components were counted across shared edges. Boundary, wire, and over-two-face edges were distinguished by polygon edge incidence. Candidate C bounds use object world matrices. Scene units are Metric, meters, scale 1.0.

All requested candidate objects have no modifiers, so there is no modifier-generated geometry to compare; the reported mesh counts are original data counts. No modifier was applied and no persistent evaluated mesh was created. The edge-incidence checks do not test self-intersections, coincident shells, or geometric intersections between objects. Numerical bilateral-symmetry and anatomical-region-density tests were not performed.

| Candidate / object | V | E | F | Blender loop triangles | Face types | Components and edge incidence |
|---|---:|---:|---:|---:|---|---|
| A — FemaleBaseMesh | 2,591 | 7,766 | 5,176 | 5,176 | 5,176 triangles | 1 vertex-edge and 1 face component; 4 boundary edges, 0 wire, 0 edges used by more than 2 faces |
| B — Retopo_-_Base | 2,939 | 5,879 | 2,942 | 5,874 | 2,928 quads, 12 triangles, 2 n-gons | 1 component; 0 boundary, 0 wire, 0 over-two-face edges |
| B — Retopo_-_X2 | 11,760 | 23,516 | 11,758 | 23,516 | 11,758 quads | 1 component; 0 boundary, 0 wire, 0 over-two-face edges |
| B — Retopo_-_X4 | 47,034 | 94,064 | 47,032 | 94,064 | 47,032 quads | 1 component; 0 boundary, 0 wire, 0 over-two-face edges |
| B — Sculpt_w/_MakeHuman_Hands | 197,970 | 593,904 | 395,936 | 395,936 | 395,936 triangles | 1 component; 0 boundary, 0 wire, 0 over-two-face edges |
| C — 51 component meshes combined by summing objects | 69,334 | 138,464 | 69,232 | 138,464 | 69,232 quads | Each object is one component; all 138,464 edges are used by exactly 2 faces within their own mesh |

The combined C row is only an arithmetic inventory of separate objects; it is not one combined mesh. The individual mesh datablocks remain distinct.

### Other measured properties

- A has object/data name FemaleBaseMesh, identity scale, no parent, no modifiers, UV layers, shape keys, vertex groups, or material slots. Its world bounding-box dimensions are approximately 0.6613 × 0.2366 × 1.6529 m. Its four boundary edges form one small loop near object-space coordinates x≈0, y≈−0.0771, z≈1.048; the anatomical location and intent are unverified. A has maximum vertex valence 12; 244 vertices have valence 8 or higher. This is descriptive, not a quality score.
- B’s four objects have identity scale, the same object rotation of 90° about X, no parents or modifiers, and separate mesh datablocks. World bounding-box dimensions are approximately 3.03 × 0.49–0.50 × 3.38 m for each. Their displayed sizes are substantially larger than A and C; no normalization was applied, so raw scene dimensions should not be read as intended human proportions. Retopo_-_Base, X2, and X4 each have a UVMap whose data count matches mesh loops. The sculpt object has no UV layer. All four have no shape keys or vertex groups. The three retopo meshes have maximum valence 6 (four valence-6 vertices each); the sculpt mesh has maximum valence 11 and 12,440 vertices of valence 8 or higher.
- C contains 51 mesh objects and 51 unique mesh datablocks, parented in one hierarchy rooted at GEO-pelvis_female_primitive_stylized. The names comprise 22 left/right pairs and 7 centerline parts. Every component is quad-only, has a UVMap, and has no modifier, shape key, vertex group, or material slot. Five objects have at least one negative local scale. Combined world bounds are approximately 0.744 × 0.280 × 1.616 m. Negative scales and object parenting are transform facts; winding, surface-normal consistency, joint overlap, and intersections were not separately tested.
- No candidate object has an armature modifier. The data reviewed does not establish rigging readiness.
- No numerical symmetry test or regional density map was run. Candidate C’s left/right naming and placements indicate intended bilateral organization, not proven geometric symmetry.

### Candidate C exact object and datablock inventory

All rows are mesh objects in Female_Mesh_Base_Stylised. Names and parents were read from Blender’s collection hierarchy; the data column is the exact mesh datablock name.

| Object | Mesh datablock | Parent |
|---|---|---|
| GEO-arm_lower_female_primitive_stylized.L | GEO-arm_lower_female_primitive.001 | GEO-arm_upper_female_primitive_stylized.L |
| GEO-arm_lower_female_primitive_stylized.R | GEO-arm_lower_female_primitive.002 | GEO-arm_upper_female_primitive_stylized.R |
| GEO-arm_upper_female_primitive_stylized.L | GEO-arm_upper_female_primitive.001 | GEO-shoulder_female_primitive_stylized.L |
| GEO-arm_upper_female_primitive_stylized.R | GEO-arm_upper_female_primitive.002 | GEO-shoulder_female_primitive_stylized.R |
| GEO-belly_female_primitive_stylized | GEO-belly_female_primitive.001 | GEO-pelvis_female_primitive_stylized |
| GEO-breast_female_primitive_stylized.L | GEO-breast_female_primitive.001 | GEO-chest_female_primitive_stylized |
| GEO-breast_female_primitive_stylized.R | GEO-breast_female_primitive.002 | GEO-chest_female_primitive_stylized |
| GEO-chest_female_primitive_stylized | GEO-chest_female_primitive.001 | GEO-belly_female_primitive_stylized |
| GEO-ear_female_primitive_stylized.L | GEO-ear_female_primitive.001 | GEO-head_female_primitive_stylized |
| GEO-ear_female_primitive_stylized.R | GEO-ear_female_primitive.002 | GEO-head_female_primitive_stylized |
| GEO-eye_female_primitive_stylized.L | GEO-eye_female_primitive.001 | GEO-head_female_primitive_stylized |
| GEO-eye_female_primitive_stylized.R | GEO-eye_female_primitive.002 | GEO-head_female_primitive_stylized |
| GEO-eyelid_lower_female_primitive_stylized.L | GEO-eyelid_lower_female_primitive.001 | GEO-eye_female_primitive_stylized.L |
| GEO-eyelid_lower_female_primitive_stylized.R | GEO-eyelid_lower_female_primitive.002 | GEO-eye_female_primitive_stylized.R |
| GEO-eyelid_upper_female_primitive_stylized.L | GEO-eyelid_upper_female_primitive.001 | GEO-eye_female_primitive_stylized.L |
| GEO-eyelid_upper_female_primitive_stylized.R | GEO-eyelid_upper_female_primitive.002 | GEO-eye_female_primitive_stylized.R |
| GEO-finger_index_female_primitive_stylized.L | GEO-finger_index_female_primitive.001 | GEO-hand_female_primitive_stylized.L |
| GEO-finger_index_female_primitive_stylized.R | GEO-finger_index_female_primitive.002 | GEO-hand_female_primitive_stylized.R |
| GEO-finger_middle_female_primitive_stylized.L | GEO-finger_middle_female_primitive.001 | GEO-hand_female_primitive_stylized.L |
| GEO-finger_middle_female_primitive_stylized.R | GEO-finger_middle_female_primitive.002 | GEO-hand_female_primitive_stylized.R |
| GEO-finger_pinky_female_primitive_stylized.L | GEO-finger_pinky_female_primitive.001 | GEO-hand_female_primitive_stylized.L |
| GEO-finger_pinky_female_primitive_stylized.R | GEO-finger_pinky_female_primitive.002 | GEO-hand_female_primitive_stylized.R |
| GEO-finger_ring_female_primitive_stylized.L | GEO-finger_ring_female_primitive.001 | GEO-hand_female_primitive_stylized.L |
| GEO-finger_ring_female_primitive_stylized.R | GEO-finger_ring_female_primitive.002 | GEO-hand_female_primitive_stylized.R |
| GEO-foot_female_primitive_stylized.L | GEO-foot_female_primitive.001 | GEO-leg_lower_female_primitive_stylized.L |
| GEO-foot_female_primitive_stylized.R | GEO-foot_female_primitive.002 | GEO-leg_lower_female_primitive_stylized.R |
| GEO-hand_female_primitive_stylized.L | GEO-hand_female_primitive.001 | GEO-arm_lower_female_primitive_stylized.L |
| GEO-hand_female_primitive_stylized.R | GEO-hand_female_primitive.002 | GEO-arm_lower_female_primitive_stylized.R |
| GEO-head_female_primitive_stylized | GEO-head_female_primitive.001 | GEO-neck_female_primitive_stylized |
| GEO-leg_lower_female_primitive_stylized.L | GEO-leg_lower_female_primitive.001 | GEO-leg_upper_female_primitive_stylized.L |
| GEO-leg_lower_female_primitive_stylized.R | GEO-leg_lower_female_primitive.002 | GEO-leg_upper_female_primitive_stylized.R |
| GEO-leg_upper_female_primitive_stylized.L | GEO-leg_upper_female_primitive.001 | GEO-pelvis_female_primitive_stylized |
| GEO-leg_upper_female_primitive_stylized.R | GEO-leg_upper_female_primitive.002 | GEO-pelvis_female_primitive_stylized |
| GEO-neck_female_primitive_stylized | GEO-neck_female_primitive.001 | GEO-chest_female_primitive_stylized |
| GEO-nose_bridge_female_primitive_stylized | GEO-nose_bridge_female_primitive.001 | GEO-head_female_primitive_stylized |
| GEO-nose_female_primitive_stylized | GEO-nose_female_primitive.001 | GEO-head_female_primitive_stylized |
| GEO-pelvis_female_primitive_stylized | GEO-pelvis_female_primitive.001 | None |
| GEO-shoulder_female_primitive_stylized.L | GEO-shoulder_female_primitive.001 | GEO-chest_female_primitive_stylized |
| GEO-shoulder_female_primitive_stylized.R | GEO-shoulder_female_primitive.002 | GEO-chest_female_primitive_stylized |
| GEO-thumb_female_primitive_stylized.L | GEO-thumb_female_primitive.001 | GEO-hand_female_primitive_stylized.L |
| GEO-thumb_female_primitive_stylized.R | GEO-thumb_female_primitive.002 | GEO-hand_female_primitive_stylized.R |
| GEO-toe_big_female_primitive_stylized.L | GEO-toe_big_female_primitive.001 | GEO-foot_female_primitive_stylized.L |
| GEO-toe_big_female_primitive_stylized.R | GEO-toe_big_female_primitive.002 | GEO-foot_female_primitive_stylized.R |
| GEO-toe_index_female_primitive_stylized.L | GEO-toe_index_female_primitive.001 | GEO-foot_female_primitive_stylized.L |
| GEO-toe_index_female_primitive_stylized.R | GEO-toe_index_female_primitive.002 | GEO-foot_female_primitive_stylized.R |
| GEO-toe_middle_female_primitive_stylized.L | GEO-toe_middle_female_primitive.001 | GEO-foot_female_primitive_stylized.L |
| GEO-toe_middle_female_primitive_stylized.R | GEO-toe_middle_female_primitive.002 | GEO-foot_female_primitive_stylized.R |
| GEO-toe_pinky_female_primitive_stylized.L | GEO-toe_pinky_female_primitive.001 | GEO-foot_female_primitive_stylized.L |
| GEO-toe_pinky_female_primitive_stylized.R | GEO-toe_pinky_female_primitive.002 | GEO-foot_female_primitive_stylized.R |
| GEO-toe_ring_female_primitive_stylized.L | GEO-toe_ring_female_primitive.001 | GEO-foot_female_primitive_stylized.L |
| GEO-toe_ring_female_primitive_stylized.R | GEO-toe_ring_female_primitive.002 | GEO-foot_female_primitive_stylized.R |

## 4. Anatomical and topology review

The usable screenshot showed the comparison scene in one perspective wireframe overview. It supports only broad body-silhouette and presentation observations. A focus request changed live Blender view/selection state, but the returned image remained inconsistent with the live window JSON. The original view and selection were restored; no detailed screenshot is treated as evidence.

| Region | What was observable | Status and limitation |
|---|---|---|
| Head, face, eyes, mouth, jaw | Whole-head silhouettes in the overview; C contains separately named head, eyes, eyelids, nose, ears | Facial forms, loop direction, mouth/jaw topology, and anime-eye reconstruction are unverified |
| Neck and shoulders | Gross silhouette only | Neck/shoulder loop continuity and deformation structure are unverified |
| Chest, back, torso, waist, abdomen, pelvis | Front-facing broad silhouette only | Back, close wireframe, regional density, and torso flow are unverified |
| Arms, elbows, wrists, hands | B silhouettes show arms extended; C has separately named limb/hand parts | Elbow and wrist flow, finger topology, and pose suitability are unverified |
| Legs, knees, ankles, feet | Whole-limb silhouettes only | Joint loops, feet, toes, and back/side proportions are unverified |

No deformation, clothing, rigging, facial-expression, or feminine-to-masculine / androgynous shape experiment was performed. Static topology and silhouette cannot establish morph success.

## 5. Candidate comparison

| Candidate | Evidence-supported strengths | Main limitations for the AHC objective |
|---|---|---|
| A — FemaleBaseMesh | Compact, single connected mesh; low scene complexity | All faces are triangles; four-edge boundary loop; no UVs, shape keys, or groups; boundary location and facial/joint flow need inspection |
| B — Retopo_-_Base | Quad-dominant, single connected, edge-closed mesh; UVMap; lowest resolution among B’s retopo meshes | 12 triangles and 2 n-gons; no deformation data; detailed edge flow and provenance unknown |
| B — Retopo_-_X2 | Single connected, all-quad, edge-closed mesh; UVMap | Four times the Base face count approximately; no proof that added density improves deformation or facial suitability; no shape keys/groups |
| B — Retopo_-_X4 | Single connected, all-quad, edge-closed mesh; UVMap | Four times X2’s face count; greater inspection and editing cost; no demonstrated benefit for the target use |
| B — Sculpt_w/_MakeHuman_Hands | Single connected, edge-closed surface at high density; visible sculpt-stage candidate in the comparison set | All triangles, 197,970 vertices, no UVs or deformation data; name alone does not establish MakeHuman origin or license |
| C — stylized assembly | Explicit stylized body and facial parts; consistent quad components and UVMap per component; useful anatomical/style reference candidate | 51 separately meshed closed parts, not one continuous master surface; joins/intersections and deformation behavior untested; no shape keys/groups |

### Provisional lead

Retopo_-_Base is the provisional lead for a follow-up structural and visual evaluation because the measured surface is a compact, quad-dominant, connected and edge-closed single mesh. This is not approval to select it as the master mesh or to modify it. Its two n-gons and 12 triangles, missing deformation data, unverified facial/joint flow, scene-scale discrepancy, and unresolved provenance could outweigh the measured advantages.

Candidate C is the strongest current style-reference candidate based on its explicit stylized part organization and facial components, but not a one-topology foundation as stored. Candidate A is compact but fully triangulated and has an unexplained boundary loop. X2/X4 are useful density comparisons; their counts alone do not show a better topology. X4’s exact fourfold face-count increase over X2 is compatible with one quad-subdivision step, but does not prove how it was constructed. Base-to-X2 has a near-fourfold face-count change while converting mixed face types to all quads; retopology, reconstruction, or other construction cannot be distinguished from the present evidence. None of these meshes is directly vertex-count compatible with another for shared shape keys.

No qualitative result here proves feminine, masculine, androgynous, clothing, or animation suitability. No agreed scoring criteria exist, so no scores or weighted ranking were assigned.

## 6. Evidence register

### AHC-I001-F001 — Candidate A structure

- **Candidate and mesh identity:** A; object FemaleBaseMesh; mesh FemaleBaseMesh; source locator is the authorized Master_Mesh_Evaluator.blend file.
- **Anatomical region:** Whole mesh; boundary-loop location unknown.
- **Method:** Blender 5.3.0 original Mesh arrays; polygon edge incidence; edge-endpoint union-find; Blender calculated loop triangles; local coordinate inspection of boundary edges.
- **Supporting evidence — measured:** 2,591 V / 7,766 E / 5,176 F / 5,176 calculated loop triangles; all faces triangles; one connected component; four boundary edges forming one loop near (0, −0.0771, 1.048); no modifiers, UVs, shape keys, or groups.
- **Interpretation:** A is a compact single-surface candidate, but its triangulated structure and small open boundary require review before it is considered a deformation base.
- **Confidence and justification:** High for counts and edge incidence because directly measured from the original mesh; low for suitability because visual coverage is limited.
- **Limitations or contradictory evidence:** An intentional opening remains plausible. The boundary’s anatomical location, self-intersections, and facial/joint flow were not verified.
- **Recommended verification experiment:** Pending authorization, inspect the boundary loop and close wireframe views; test topology cleanup only on a disposable copy.

### AHC-I001-F002 — Candidate B retopo-named meshes

- **Candidate and mesh identity:** B; objects and datablocks Retopo_-_Base, Retopo_-_X2, and Retopo_-_X4; source locator is the authorized comparison file.
- **Anatomical region:** Whole meshes.
- **Method:** Original mesh counts, polygon side counts, edge incidence, connectivity, valence, transforms, UV loop coverage, and modifier inventory from Blender 5.3.0.
- **Supporting evidence — measured:** Base 2,939 V / 5,879 E / 2,942 F, including 2,928 quads, 12 triangles, 2 n-gons; X2 11,760 V / 23,516 E / 11,758 quads; X4 47,034 V / 94,064 E / 47,032 quads. Each is one component with no boundary or over-two-face edges; each has UVMap and no modifier, shape key, or group. X4 has exactly four times X2’s face count.
- **Interpretation:** The Base is the lowest-complexity quad-dominant surface among B’s retopo-named objects. X2/X4 form a density progression by counts; X4 may be one quad-subdivision level above X2, but the construction method is not established.
- **Confidence and justification:** High for measured structure and counts; medium for the provisional comparative lead; low for provenance and deformation suitability.
- **Limitations or contradictory evidence:** No close anatomical views, vertex mapping, surface-deviation test, or morph experiment. Similar names and count progression do not prove derivation or shared flow.
- **Recommended verification experiment:** Pending authorization, inspect front/side/back/three-quarter wireframes and compare X2/X4 edge correspondence and surface deviation on read-only copies.

### AHC-I001-F003 — Candidate B sculpt object

- **Candidate and mesh identity:** B; object and mesh Sculpt_w/_MakeHuman_Hands; source locator is the authorized comparison file.
- **Anatomical region:** Whole mesh; hand detail unverified.
- **Method:** Original mesh counts, polygon edge incidence, connected components, valence, UV, modifier, and custom source-property checks.
- **Supporting evidence — measured:** 197,970 V / 593,904 E / 395,936 triangular F and calculated triangles; one component; no boundary or over-two-face edges; no modifiers, UV layer, shape keys, groups, or source/license custom properties.
- **Interpretation:** This is a dense triangulated closed surface in the B group and may be useful as a sculpt/reference comparison, but the measurements do not show that it is a practical master topology.
- **Confidence and justification:** High for structure and counts; low for origin, license, and intended role.
- **Limitations or contradictory evidence:** “MakeHuman” is only part of the object name; no source record or license was established.
- **Recommended verification experiment:** Pending authorization, establish provenance and inspect the hands and body at close range before considering reuse.

### AHC-I001-F004 — Candidate C is a multi-object assembly

- **Candidate and mesh identity:** C; collection Female_Mesh_Base_Stylised; 51 exact GEO-* objects and 51 unique mesh datablocks; root GEO-pelvis_female_primitive_stylized.
- **Anatomical region:** Whole assembly and named body components.
- **Method:** Collection inventory, object/data identity, parent hierarchy, per-object connectivity, polygon edge incidence, face side counts, transforms, UV, modifiers, shape keys, and groups.
- **Supporting evidence — measured:** 69,334 V / 138,464 E / 69,232 F, all quads. Each of 51 meshes is individually one component and every edge is used by exactly two faces within that mesh. There are 22 left/right pairs and 7 centerline parts; each has UVMap, with no modifiers, shape keys, groups, or material slots.
- **Interpretation:** C is a hierarchically assembled stylized reference, not a single continuous master surface as stored.
- **Confidence and justification:** High for object/data structure; medium for its reference-versus-foundation role.
- **Limitations or contradictory evidence:** Edge-closed components may still intersect, overlap, or have coincident internal surfaces; those geometric relationships and deformations were not tested. Five objects have negative local scale.
- **Recommended verification experiment:** Pending authorization, inspect component joins and surface intersections in close views, then separately assess whether rebuilding the forms as one continuous surface is worthwhile.

### AHC-I001-F005 — Detailed regional review is incomplete

- **Candidate and mesh identity:** A FemaleBaseMesh; B Retopo_-_Base, Retopo_-_X2, Retopo_-_X4, Sculpt_w/_MakeHuman_Hands; C all 51 objects in Female_Mesh_Base_Stylised.
- **Anatomical region:** Face; neck/shoulders; torso; arms/hands; legs/feet.
- **Method:** One overview wireframe screenshot of the open scene; attempted object-focus screenshots compared against live window JSON.
- **Supporting evidence — directly observed:** Overall silhouettes are visible in the overview. Focus operations changed live view state, while returned screenshot imagery did not reliably reflect that state.
- **Interpretation:** Silhouette-level impressions are possible, but detailed edge-flow or anatomy findings cannot be supported. The table in Section 4 marks those regions unverified.
- **Confidence and justification:** High that close-up evidence is unavailable in this record; screenshot refresh behavior was inconsistent.
- **Limitations or contradictory evidence:** The overview cannot resolve facial loops, back views, joint flow, hands, feet, or component overlaps.
- **Recommended verification experiment:** Pending authorization, obtain fresh front, side, back, three-quarter, and close wireframe views using a verified screenshot workflow.

### AHC-I001-F006 — Provenance and reference material are unresolved

- **Candidate and mesh identity:** Candidates A, B, and C; corresponding objects and mesh datablocks listed above; source locator is Master_Mesh_Evaluator.blend.
- **Anatomical region:** N/A.
- **Method:** Candidate object/data custom properties, linked-library inventory, assigned candidate material image-node references, and image datablock names/paths.
- **Supporting evidence — measured:** No linked libraries or candidate source/license custom properties were found; no candidate material image nodes were found. The file contains body.png, face.png, and hair.png with relative paths into Downloads/Meshes_Bodys/Belle, outside AHC; these are not linked from candidate material image nodes.
- **Interpretation:** Candidate source, author, and license confidence remains low. The Belle images do not establish visual references or provenance for A/B/C.
- **Confidence and justification:** High for the inspected Blender datablock metadata; no external license/source investigation was authorized or performed.
- **Limitations or contradictory evidence:** Image file existence and contents were not checked; names and labels are not provenance evidence.
- **Recommended verification experiment:** Pending authorization, identify original downloads/source pages and license terms for each candidate and obtain approved art references.

### AHC-I001-F007 — Provisional follow-up lead

- **Candidate and mesh identity:** B; Retopo_-_Base / mesh Retopo_-_Base, compared with A FemaleBaseMesh, B X2/X4/sculpt, and C assembly.
- **Anatomical region:** Whole-mesh structural comparison.
- **Method:** Evidence review of F001–F006 against the project objective; qualitative comparison only, without numerical weights.
- **Supporting evidence — measured/inferred:** Retopo_-_Base is a one-component, edge-closed, quad-dominant mesh with 2,939 vertices and UVMap. A is fully triangulated with a four-edge boundary; X2/X4 are denser; B sculpt is high-density triangles; C has 51 separate mesh objects. Detailed anatomy and deformation evidence are unavailable.
- **Interpretation:** Retopo_-_Base is the provisional lead for further evaluation because its measured structure is the most manageable single-surface starting point among the inspected candidates.
- **Confidence and justification:** Medium; structural evidence is direct, but the recommendation is limited by missing visual, provenance, and deformation evidence.
- **Limitations or contradictory evidence:** Its 12 triangles and 2 n-gons may need review; unknown origin/license, absent deformation data, and unverified face/joint flow could disqualify it. Candidate C may better reflect intended stylization but is assembled from separate parts.
- **Recommended verification experiment:** Pending human authorization, verify provenance, inspect anatomical flow in detailed views, and run a controlled comparative deformation test on disposable copies. No test is approved by this report.

## 7. Technical risks and unresolved questions

1. Source, author, and license are unknown for all candidates; the MakeHuman phrase in one object name is not proof.
2. Detailed face, hand, foot, joint, back, and three-quarter topology was not verified.
3. No candidate has shape keys or vertex groups; no direct evidence of rigging or morph support exists.
4. Candidate A’s boundary loop may be intentional or defective; its location needs visual confirmation.
5. Candidate B variant derivation is uncertain. The X2-to-X4 counts fit quad subdivision arithmetic, but the mesh correspondence and geometric fidelity were not tested.
6. Candidate C’s separate shells may overlap at joints, but no intersection or self-intersection check was run.
7. Scene scale differs substantially between B and A/C; no normalization or anthropometric comparison was performed.
8. Clothing compatibility, UV quality, normals, animation, and performance remain untested.

## 8. Proposed controlled experiments

These proposals are not approved work:

1. Resolve asset provenance and license before relying on any mesh.
2. Capture verified anatomical close-ups for all candidates, including front/side/back/three-quarter views and wireframe views of face, shoulders, elbows, wrists, hips, knees, hands, and feet.
3. Locate and classify Candidate A’s four-edge boundary loop and inspect normal orientation and self-intersection for all candidate meshes.
4. Test whether X2 and X4 share a subdivision relationship using vertex/edge correspondence and geometric deviation measurements.
5. On authorized disposable copies, test a small agreed set of facial and body deformations across feminine, masculine, and androgynous targets; evaluate topology pinching and silhouette stability.
6. Inspect Candidate C’s part intersections and decide whether its value is limited to proportion/style reference or justifies a separate retopology study.

## 9. Lessons and human approval checkpoint

Mesh counts expose major structural differences but do not establish edge-flow quality, deformation performance, or source permission. Candidate C illustrates why object-level connectivity must not be confused with the assembly’s overall appearance. Scene units also show that visual proportion comparison needs controlled scale normalization in a later approved evaluation.

Human review is required before any follow-up experiment, candidate selection, mesh copy/edit, topology decision, or production-asset work. The only provisional conclusion is that Retopo_-_Base is the most practical next candidate to inspect structurally. This investigation creates no approved master-mesh decision.

**Completion:** Inventory and reproducible structural measurements are complete for all three groups. Visual anatomy coverage, construction relationships, source provenance, and deformation suitability are explicitly unresolved. Production Blender geometry was not modified or saved. Stop here; Investigation 002 or master-mesh work is not authorized by this report.
