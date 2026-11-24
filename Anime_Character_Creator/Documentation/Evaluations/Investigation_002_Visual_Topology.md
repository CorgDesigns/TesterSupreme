# AHC Investigation 002 — Visual Evidence and Topology Review

**Date:** 2026-11-19  
**Status:** MCP screenshot freshness could not be established. User-provided views support limited Candidate B head, upper-torso, shoulder/armpit, waist-to-upper-thigh, lower-leg, foot, arm, elbow, wrist, palm, and hand review. The feet show no visible individual toes; the hands show separate fingers and thumbs. The complete plantar surface, full-body silhouette, and all deformation remain unverified.  
**Decision state:** No master mesh is selected or approved. Per the user’s finding, Retopo_-_Base remains a provisional body candidate; its facial topology is not approved.

## 1. Summary and scope

This investigation tested whether Blender MCP could provide fresh viewport images. It could not: both MCP image endpoints returned a Layout image while Blender’s live window JSON reported the Modeling workspace and a different viewport configuration. The user supplied manual front and right-side head views, six front/right/back upper-torso views, six shoulder/armpit three-quarter views, ten waist-to-upper-thigh screenshots across five view directions, ten lower-leg screenshots across five view directions, ten foot screenshots across five view directions, and twenty arm/hand screenshots across orthographic and three-quarter views. Visible object names, view orientation, mesh, and wireframe support limited region-specific observations. Paired shading variants do not add viewing angles. A trustworthy full-body silhouette, complete plantar view, detailed knee and joint topology, and deformation evidence remain unavailable.

The authorized file was confirmed as:

C:/Users/carlo/OneDrive/Documents/Demo Games/S&Box_Development/Anime_Character_Creator/Master_Mesh_Evaluator.blend

Blender’s live MCP Python status query reported version 5.3.0. Candidate identities were confirmed with Blender’s collection and object summary tools. Investigation 001 was read and remains unchanged. Its measured findings are referenced below. The manual images add a user-provided frontal observation of Retopo_-_Base’s face and region-specific body observations in M004–M008; they do not verify full-body suitability or overturn its provisional body-candidate status.

Applicable project and parent instructions and all four AHC skill files were reviewed. Mesh audit skills were used only to confirm relevant object identity and runtime context; prior measurements were not repeated. The topology-review skill’s requirement not to infer unseen anatomy was followed. Evidence classes and limitations are recorded below. Governance remains unchanged: this report is not a selection or approval.

## 2. Screenshot reliability findings

The tests used supported Blender MCP tools and reversible workspace navigation. No geometry, scene settings, materials, visibility, or selection was intentionally changed. No explicit mode operation was issued; the live JSON reported Edit Mesh mode in the Modeling workspace and Object Mode again after returning to Layout.

| Check | Live Blender window JSON | Returned image | Result |
|---|---|---|---|
| Baseline | Layout workspace; active object Retopo_-_Base; Object Mode; no selected objects; 3D viewport is wireframe | Overview image shows Layout and Retopo_-_Base | Compatible at baseline, but freshness cannot be inferred from an unchanged view |
| Switch to Modeling | Modeling workspace; viewport area 1571 × 949; solid shading; active object reports Edit Mesh mode; no selected objects | Window image still shows Layout and Object Mode | Mismatch; image does not represent reported live workspace |
| Area capture in Modeling | Same Modeling state in live JSON | VIEW_3D area image still shows the old Layout wireframe overview and old UI context | Mismatch; area-specific capture is not reliable either |
| Return to Layout | Layout workspace; original view location; active Retopo_-_Base in Object Mode; no selected objects | Layout overview image | Original viewport and selection state restored |

The Modeling workspace was entered through the supported jump-to-tab tool and Layout was restored through the same tool. A 1.2-second wait did not resolve the mismatch. The cause is unknown; caching, delayed capture, or a cross-context capture issue cannot be distinguished from this evidence. No alternate capture workaround was implemented.

The live viewport state at the end matches the original Layout state reported at baseline: active Retopo_-_Base, Object Mode, empty selection, wireframe shading, and the original view location. However, Blender MCP changed its in-memory file status from is_dirty=false before workspace navigation to is_dirty=true afterward. The filepath remains the authorized comparison file and no save call was made. The reason for the dirty flag was not identified; no geometry edits were issued. The on-disk file size reported by MCP remains 19,726,299 bytes. Do not save this session as part of this investigation.

The MCP-returned images were not saved as evidence. The user-provided manual screenshots passed content checks for candidate/object identity, orthographic direction, mesh visibility, and wireframe readability; they were copied byte-for-byte into the authorized evidence folder. Source and copy SHA-256 hashes match.

## 3. Verified file and object identity

- Project root: C:/Users/carlo/OneDrive/Documents/Demo Games/S&Box_Development/Anime_Character_Creator.
- Active comparison file: Master_Mesh_Evaluator.blend at the path above; it is still associated with that saved path.
- Blender runtime: 5.3.0, returned by a read-only query of bpy.app.version_string through the live MCP session.
- Candidate A: collection Female_Base_Mesh_A; object and mesh FemaleBaseMesh.
- Candidate B: collection Female_Base_Meshes_B; objects Retopo_-_Base, Retopo_-_X2, Retopo_-_X4, and Sculpt_w/_MakeHuman_Hands. Retopo_-_Base is the active object in the restored Layout workspace.
- Candidate C: collection Female_Mesh_Base_Stylised; 51 mesh objects. Root object GEO-pelvis_female_primitive_stylized, mesh GEO-pelvis_female_primitive.001.
- The exact Candidate C object, mesh-datablock, and parent inventory is in Investigation 001. It was confirmed present and unchanged.

**Subsequent session-status check:** After the user supplied the two front images, a read-only MCP status query reported `Master_Mesh_Evaluator_Testing.blend` as the current filepath, with `is_saved=true` and `is_dirty=true`; the window JSON reported Layout and Retopo_-_Base in Edit Mesh mode. This differs from the authorized comparison filepath recorded above. The reason and timing of the session change are unknown. No save was issued, and this later check did not inspect scene geometry. Treat the original comparison-file identification and this later session snapshot as separate observations; do not infer that the supplied screenshots came from either file based on these queries.

The submitted manual findings document attributes the screenshots to `Master_Mesh_Evaluator_Testing.blend` and reports that the testing copy was normalized. This is user-provided provenance/context: the supplied close-up screenshots show the object and mesh-data name but not the `.blend` filepath or transform panel. Do not transfer the reported testing-copy transforms or dimensions to the original comparison asset.

## 4. Visual evidence and anatomical observations

The MCP screenshots remain unusable as current-view evidence. The manual images support direct observations of Candidate B’s front/right-side head, front/right-side/back upper torso, broad three-quarter shoulder/underarm surfaces, waist-to-upper-thigh region, lower legs, feet, and arms/hands in orthographic and three-quarter views. They do not establish the complete body silhouette, complete plantar topology, detailed knee/elbow/finger-joint loop construction, or deformation behavior. The M008 views show no distinct individual toes; the M009 views show separately modeled fingers and thumbs. The submitted manual findings document references a full-body baseline image, but that image was not attached in this review; claims relying on it remain unverified here.

| Candidate and region | Status | Reason |
|---|---|---|
| B Retopo_-_Base — overall silhouette | UNVERIFIED | No trustworthy candidate-isolated view |
| B — front-facing head surface and edge layout | DIRECTLY OBSERVED in user-supplied images 01 and 02 | Front Orthographic and object/data identity are visible; wireframe is readable |
| B — right-side head profile and edge layout | DIRECTLY OBSERVED in user-supplied images 03 and 04 | Right Orthographic and object/data identity are visible; wireframe is readable; both images show the same direction |
| B — eye, mouth, nose, jaw, ear feature loops and facial depth | PARTIALLY OBSERVED / otherwise UNVERIFIED | No visible front or side features; broader three-quarter views are not close enough to resolve fine facial topology |
| B — neck, shoulders, chest, upper torso, and upper back | PARTIALLY OBSERVED in AHC-I002-M004 | Front, right-side, and back orthographic views are available; the side view shows an open-looking area with a “Hide Selected” notice, so full continuity is unresolved |
| B — shoulder-to-arm and underarm surface from three-quarter angles | DIRECTLY OBSERVED in AHC-I002-M005 | Front-side and rear three-quarter screenshots show the surface; exact connectivity and deformation remain unverified |
| B — lower torso, waist, abdomen, pelvis, hips, gluteal region, groin, and upper thighs | DIRECTLY OBSERVED in AHC-I002-M006 within the supplied views | Front, right-side, back, and three-quarter views show these regions; exact topology properties and deformation remain unverified; lower legs are not covered |
| B — approximate bilateral layout of upper torso | VISUALLY OBSERVED / not measured | Front and back views look broadly similar left-to-right; exact vertex symmetry is unverified |
| B — lower thighs, knees, shins, calves, ankles, and ankle-to-foot transition | PARTIALLY OBSERVED in AHC-I002-M007 | Front, right-side, back, and oblique views show the lower legs; knee loops lack close-up coverage, and detailed foot topology and deformation remain unverified |
| B — heel, midfoot, instep, forefoot, and toe silhouette | DIRECTLY OBSERVED in AHC-I002-M008 | Front, side, back, underside-oblique, and front three-quarter views are available; no distinct toes are visible; complete plantar topology and deformation remain unverified |
| B — complete sole/plantar topology | PARTIALLY OBSERVED / otherwise UNVERIFIED in M008 | Only partial underside-oblique views; no complete bottom orthographic view or connectivity inspection |
| B — upper arms, elbows, forearms, wrists, palms, fingers, and thumbs | PARTIALLY OBSERVED in AHC-I002-M009 | Front/back/top and three-quarter views, plus isolated hand and arm views; local joint-loop correspondence, connectivity, symmetry, and deformation remain unverified |
| B — 12 triangles and 2 n-gons | UNVERIFIED visually | Their locations were not established by a fresh view; the counts remain those in Investigation 001 |
| A FemaleBaseMesh — face/body flow and four-edge boundary loop | UNVERIFIED | No trustworthy close view to locate the boundary or assess anatomical organization |
| C stylized assembly — proportions, component joins, joints, facial construction | UNVERIFIED visually | No fresh assembly or component close-up; its 51-object structure remains confirmed from Investigation 001 |
| B X2, X4, sculpt variant | UNVERIFIED comparatively | No trustworthy side-by-side or isolated view |

The front images show a blank, smooth head volume with a regular grid-like layout: broad horizontal loops cross the face and longitudinal columns run from crown toward jaw. No eye, nose, or mouth features or clearly localized loops around those features are visible from the front. The outline narrows toward the jaw and neck. This is a front-view observation only; symmetry was not measured.

The right-side images show a rounded cranial profile and a comparatively smooth, sloping front facial outline. No discernible nose, ear, lip form, or mouth opening is visible from this direction. The lower face rounds toward the chin; several edges change direction and converge across the lower side of the face and at the jaw-to-neck transition. This pattern merits closer review if the region is retained, but the screenshots do not establish defective poles, connectivity, or deformation behavior. The two right-side images are the same orthographic direction with different shading, so they are not independent angular confirmation.

The possibility that the simple head volume could serve as a retopology starting point, the concern that substantial facial reconstruction may be needed, and the need to scrutinize the jaw-to-neck flow are interpretations or hypotheses, not tested outcomes. No static view proves expression-morph performance. The submitted notes’ report of a normalized testing copy is not evidence about the untouched original’s transforms or dimensions.

The M004 upper-torso views show rows around the neck, edge paths widening from the neck toward the shoulders, and diagonal transitions at the shoulder roots and armpit regions. The front views show bilateral breast-shaped volumes with edge paths around and across them; the back view has comparatively broad polygon areas and diagonal paths toward the shoulder roots. The front and back structures appear broadly similar across the centerline, but symmetry has not been measured. Cyan and red edge overlays are visible; their mesh attributes or meaning are not established by the screenshots.

The right-side shoulder images show an open-looking area beside the upper arm and display a “Hide Selected” notice. The accompanying notes report temporarily hidden geometry. The screenshots therefore do not establish whether the apparent opening is an intrinsic boundary, hidden faces, or another viewport state. Do not classify it as missing geometry or confirmed discontinuity.

The M005 three-quarter views show the shoulder and underarm surfaces from front-side and rear angles without a similarly large visible opening. This makes temporary hiding a plausible explanation for the M004 appearance, but the views do not verify the testing copy’s visibility state or mesh connectivity. The M005 images also show diagonal transitions between the upper arm, shoulder, outer chest, and upper back; deformation and exact mirrored correspondence remain untested.

The M006 images add front, right-side, back, and three-quarter views of the waist, abdomen, pelvis, hips, gluteal region, groin, and upper thighs. These extend regional coverage but do not establish a complete body silhouette or lower-limb topology.

The M009 arm and hand views show longitudinal and cross-sectional edge arrangements along the upper arms and forearms, visible transitions around the elbows and wrists, palm regions, four separated fingers, and an angled thumb on each hand. These are static surface observations. Loop correspondence at intended joints, exact connectivity, numerical symmetry, and any arm or hand deformation remain unverified. The isolated-arm views include red-highlighted faces at the proximal end; their meaning and the isolation state are unresolved, so they are not classified as defects.

## 5. Candidate comparison and critical review

The structural results from Investigation 001 remain the basis for body-topology comparison: Retopo_-_Base is quad-dominant, connected, edge-closed, and has a UVMap; FemaleBaseMesh is triangulated and has a small four-edge boundary loop; Candidate C consists of 51 separate mesh objects. The head views show no visible modeled facial features or feature-specific loops on the displayed surfaces. The side view also shows locally redirected edge flow near the lower face and jaw-to-neck transition; whether that layout causes a problem is untested. The relatively simple volume may be convenient for controlled facial retopology, but that is a hypothesis.

The M004 torso images provide direct visual evidence of neck, shoulder-root, armpit, chest, and upper-back edge arrangements. They support the observation that the current chest surface is shaped around prominent breast forms. Whether this structure can support flattened, broad, muscular, androgynous, or combined chest/shoulder morphs is unknown. Potential deformation concentration near shoulder and armpit junctions, and limits on localized back-muscle shaping from broad polygons, remain hypotheses. No regional defect or need for reconstruction is established.

The M005 three-quarter views add front-side and rear context around the shoulder roots, upper-arm connections, underarm, and outer chest. The visible underarm surface makes the M004 opening less suggestive of a persistent gap, but hidden-geometry state was not checked. Edge-direction changes at the shoulder and underarm remain inspection priorities only; no pinching, compression, or other deformation outcome has been observed.

The M006 views show waist-to-hip contour changes and localized edge convergence near the lower abdomen and groin. These are review points for later controlled testing, not evidence of a defect or of successful morphing. The paired light/dark captures repeat five view directions; they improve edge visibility but do not provide ten independent angles.

The M007 views add lower-leg contours and visible edge rows from the cropped lower thighs through the ankles, with partial views of the feet. They do not resolve complete knee-loop construction or detailed foot topology. Knee flexion, ankle articulation, and leg-proportion morph compatibility remain untested.

The M008 views add closer front, side, back, and oblique views of the feet. They show a broad rounded forefoot with no visible individual toe separations, plus a recognizable heel and a side-profile arch-like contour. The sole is only partly visible from oblique angles, so complete plantar topology remains unverified. Toe reconstruction is a conditional design consideration, not an approved requirement or repair.

The M009 views add orthographic, three-quarter, and isolated views of the arms and hands. Separate fingers and thumbs are a useful visible starting feature compared with the undivided forefoot observed in M008. This difference describes visible modeling only; it does not establish that fingers articulate well or that toe reconstruction is required. Elbow, wrist, finger, and thumb movement, compound morphs, and exact mesh connectivity have not been tested.

This investigation narrows the provisional preference for Retopo_-_Base as follows:

- The user-provided front and right-side head views support the observation that facial features are absent on the displayed surfaces; significant reconstruction may be required for the intended anime face.
- The M004–M009 images show regional topology in orthographic and perspective views, but do not demonstrate deformation performance or the full body silhouette. M008 shows the heel, instep, and broad forefoot with no visible individual toes; M009 shows separate fingers and thumbs, without proving articulation. A complete bottom view of the sole, detailed knee-loop coverage, and MCP live-capture reliability remain outstanding.
- Candidate A’s boundary loop and Candidate C’s component construction also remain visually unresolved, so neither can be fairly rejected on anatomy.
- No candidate has verified source/license provenance or tested deformation support.

Per the user’s explicit decision, Retopo_-_Base remains a **provisional body candidate**. Its facial topology is not approved. The front views do not challenge its measured body-surface structure, but they do identify facial reconstruction as a likely requirement. No final master topology is recommended.

## 6. Evidence register

### AHC-I002-F001 — MCP screenshots do not track live workspace state

- **Candidate and mesh identity:** N/A; screenshot capture workflow for the authorized Master_Mesh_Evaluator.blend session.
- **Anatomical region:** N/A.
- **Measurement or observation method:** Compared get_screenshot_of_window_as_json with get_screenshot_of_window_as_image and get_screenshot_of_area_as_image after a supported switch from Layout to Modeling; waited 1.2 seconds before capture.
- **Supporting evidence — directly observed:** Live JSON reported Modeling, solid shading, a 1571 × 949 3D view, and Edit Mesh mode; both image endpoints returned the Layout wireframe overview with Object Mode.
- **Interpretation:** Images from these MCP endpoints are not reliable evidence of the current viewport in this session.
- **Confidence and justification:** High that the returned images mismatched live state; the outputs exposed different workspace and mode values.
- **Limitations or contradictory evidence:** Root cause is unknown. Baseline and restored Layout images visually matched Layout, but that does not establish freshness when no view change can be detected.
- **Recommended verification experiment:** Pending human review, capture manually in Blender with the checklist in Section 8; only reconsider MCP screenshots after a future controlled freshness check passes.

### AHC-I002-F002 — Runtime and candidate identities confirmed

- **Candidate and mesh identity:** A FemaleBaseMesh; B Retopo_-_Base, Retopo_-_X2, Retopo_-_X4, Sculpt_w/_MakeHuman_Hands; C GEO-pelvis_female_primitive_stylized and the 50 other objects inventoried in Investigation 001.
- **Anatomical region:** N/A.
- **Measurement or observation method:** Live read-only MCP runtime query, object detail summaries, collection hierarchy summary, and active-file path summary.
- **Supporting evidence — measured:** Blender 5.3.0; exact active file path recorded in Section 1; A and B object/data names match Investigation 001; C collection still contains 51 mesh objects rooted at GEO-pelvis_female_primitive_stylized.
- **Interpretation:** The intended evaluation file and comparison groups are present in the live session.
- **Confidence and justification:** High for runtime and object identities from live MCP responses.
- **Limitations or contradictory evidence:** Screenshot imagery failed freshness verification; no anatomical conclusions can be drawn from these identity checks.
- **Recommended verification experiment:** No repeat inventory needed; obtain verified manual screenshots before further topology interpretation.

### AHC-I002-F003 — Anatomical visual review coverage (updated)

- **Candidate and mesh identity:** A FemaleBaseMesh; B all four objects listed above; C Female_Mesh_Base_Stylised and its 51 objects.
- **Anatomical region:** Head, upper torso, waist-to-upper-thigh, lower legs, ankles, and visible foot surfaces; full-body and remaining limb regions are tracked as unverified.
- **Measurement or observation method:** Evidence-coverage review against requested regions, screenshot reliability result F001, and user-provided manual views documented in F005, F006, and M004–M008.
- **Supporting evidence — directly observed / unverified:** User-provided front and right-side head views, M004 front/right/back upper-torso views, M005 front-side/rear three-quarter shoulder views, M006 waist-to-upper-thigh views, M007 lower-leg views, and M008 foot views pass visible object, direction, mesh, and wireframe checks. No trustworthy full-body silhouette, complete bottom view of the soles, close knee-loop views, or close views of elbows, wrists, and hands are available in this review.
- **Interpretation:** Candidate B’s head, upper torso, shoulders, underarms, waist-to-upper-thigh region, lower legs, and visible foot surfaces have partial static visual coverage; body-wide suitability and deformation remain unverified. Candidate A and C anatomy also remain visually unresolved.
- **Confidence and justification:** High for the visible observations documented in F005, F006, and M004–M008; low for any whole-candidate suitability judgment because coverage is partial and static.
- **Limitations or contradictory evidence:** The MCP image endpoints remain stale in this session. Manual screenshots were not correlated with a live Blender query at capture time. M004 side images show an open-looking shoulder area and “Hide Selected” notice; M005 views show no comparably large opening, but do not establish restoration or connectivity.
- **Recommended verification experiment:** Pending human review, obtain the remaining full-body, complete sole, close knee, and arm-region views; any mesh-data or deformation check requires separate authorization.

### AHC-I002-F004 — Unsaved Blender status after reversible workspace check

- **Candidate and mesh identity:** N/A; active comparison file Master_Mesh_Evaluator.blend.
- **Anatomical region:** N/A.
- **Measurement or observation method:** Compared Blender MCP file status and window JSON before and after switching to Modeling and back to Layout.
- **Supporting evidence — measured:** Before switching, is_dirty=false. After return, Layout, active Retopo_-_Base, Object Mode, empty selection, original view location, and is_dirty=true. No save call was issued; reported on-disk size remained 19,726,299 bytes.
- **Interpretation:** The requested viewport and selection state was restored, but the session now has an unsaved dirty flag whose cause was not identified.
- **Confidence and justification:** High for the reported statuses and restored Layout values; uncertain about which in-memory state set the dirty flag.
- **Limitations or contradictory evidence:** File size alone does not prove byte-for-byte identity. No geometry edits or save operations were issued; the dirty status is an unresolved session-state side effect.
- **Recommended verification experiment:** Do not save. If clearing the unsaved state is desired, first confirm no other unsaved Blender changes exist, then use Blender’s Revert action manually.

### AHC-I002-F005 — Candidate B front facial topology

- **Candidate and mesh identity:** B; object Retopo_-_Base; mesh datablock Retopo_-_Base; collection Female_Base_Meshes_B; source asset attributed to Master_Mesh_Evaluator_Testing.blend in the submitted manual findings, not visible in the screenshots.
- **Anatomical region:** Front-facing head and face.
- **Measurement or observation method:** Direct visual review of two user-supplied screenshots, preserved as Evidence/Investigation_002/I002_B_RetopoBase_front_wire_01.png and Evidence/Investigation_002/I002_B_RetopoBase_front_wire_02.png. Both display Front Orthographic, Edit Mode, the exact object/data name, and the mesh statistics.
- **Supporting evidence — directly observed:** The visible front head has no modeled eyes, nose, or mouth. The wireframe is regular and grid-like, with broad horizontal loops across the face and longitudinal columns; no clearly localized loops for facial features are visible. The silhouette tapers toward the jaw/neck.
- **Interpretation — hypothesis:** Reaching the intended anime facial forms and expression controls may require substantial facial reconstruction. The simple head volume may be useful as a starting volume for a controlled facial retopology pass.
- **Confidence and justification:** High for absence of visible front facial features and the coarse front loop layout in these readable images. Low for overall facial suitability because three-quarter and back structure remain unavailable.
- **Limitations or contradictory evidence:** These two images show only the front. They cannot establish profile, ear construction, back-of-head flow, hidden feature loops, or expression-morph behavior. Capture-time freshness and the source filepath were not independently checked against the live Blender session.
- **Recommended verification experiment:** Pending authorization, inspect three-quarter and back wireframes, then propose a separate facial retopology and expression-morph experiment. No such experiment is approved here.

### AHC-I002-F006 — Candidate B right-side head and jaw-to-neck topology

- **Candidate and mesh identity:** B; object Retopo_-_Base; mesh datablock Retopo_-_Base; collection Female_Base_Meshes_B; source asset attributed to Master_Mesh_Evaluator_Testing.blend in the submitted manual findings, not visible in the screenshots.
- **Anatomical region:** Right-side skull profile, facial plane, chin, jaw, and head-to-neck transition.
- **Measurement or observation method:** Direct visual review of two user-supplied Right Orthographic Edit Mode screenshots, preserved as Evidence/Investigation_002/I002_B_RetopoBase_right_wire_01.png and I002_B_RetopoBase_right_wire_02.png. Both show the exact object/data name and mesh statistics.
- **Supporting evidence — directly observed:** The head has a rounded cranial profile and a relatively smooth, sloping front facial outline. No discernible protruding nose, external ear, lip form, or mouth opening is visible on the shown surface. The lower face tapers and rounds toward the chin. Several edges change direction and converge across the lower side of the face and near the jaw-to-neck transition.
- **Interpretation — hypothesis:** The side view reinforces the characterization of the head as an undetailed volume. The locally redirected edge layout near the jaw and neck deserves closer review if retained, but the images do not establish defective poles, connectivity, or deformation impact. Facial reconstruction may be required for the intended expressive anime face.
- **Confidence and justification:** High for the absence of discernible side-profile features in the displayed views; medium for the qualitative observation of edge redirection; low for severity and morph impact because no valence/connectivity or deformation checks were performed.
- **Limitations or contradictory evidence:** Both screenshots show the same Right Orthographic direction with different shading, not independent angles. They do not establish three-quarter depth, back-of-head flow, ear construction, hidden geometry, exact edge connectivity, or morph behavior. The source filepath and testing-copy normalization are user-reported, not shown in the screenshots.
- **Recommended verification experiment:** Pending authorization, review a three-quarter view and a localized jaw-to-neck wireframe; any mesh-data or deformation check requires separate authorization.

### AHC-I002-M004 — Shoulder, chest, and upper torso topology

**Revision note:** This is the consolidated six-view M004 record and supersedes the front-only draft described in the supplied task. No separate M004 draft was present in the AHC evaluation report; this report now contains one M004 entry.

- **Candidate and mesh identity:** B; object and mesh datablock `Retopo_-_Base`; collection `Female_Base_Meshes_B`; source attributed to `Master_Mesh_Evaluator_Testing.blend` by the submitted findings, not displayed in the screenshots.
- **Anatomical region:** Neck, shoulders, armpits, chest, upper back, and upper torso.
- **Measurement or observation method:** Direct visual review of six user-supplied Blender screenshots in Front, Right, and Back Orthographic views, with light/dark shading pairs. The UI identifies `Retopo_-_Base` and displays 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles. These are screenshot-displayed counts, not new measurements.
- **Supporting evidence:** Each accessible source screenshot was copied byte-for-byte to the evidence folder; E01–E06 map to the stable copies below.

| Evidence | Source screenshot supplied by user | Preserved evidence copy |
|---|---|---|
| E01 — Front, light | `Screenshot 2026-11-19 141055.png` | `I002_B_RetopoBase_front_upper_torso_01.png` |
| E02 — Front, dark | `Screenshot 2026-11-19 141110.png` | `I002_B_RetopoBase_front_upper_torso_02.png` |
| E03 — Right, light | `Screenshot 2026-11-19 141818.png` | `I002_B_RetopoBase_right_upper_torso_01.png` |
| E04 — Right, dark | `Screenshot 2026-11-19 141836.png` | `I002_B_RetopoBase_right_upper_torso_02.png` |
| E05 — Back, light | `Screenshot 2026-11-19 141907.png` | `I002_B_RetopoBase_back_upper_torso_01.png` |
| E06 — Back, dark | `Screenshot 2026-11-19 141921.png` | `I002_B_RetopoBase_back_upper_torso_02.png` |
- **Direct observations:** The arms extend roughly horizontally in a T-like pose. Front and back views show several edge rows around the neck, edge paths widening toward both shoulders, and diagonal changes in edge direction at the shoulder roots and armpits. The front view shows two prominent breast-shaped surface regions with surrounding and crossing edges; the right profile shows forward chest projection. The upper back uses comparatively broad polygon regions with edge paths extending toward the shoulders. The left and right arrangements look broadly similar in the front and back views. The right-side views show an open-looking region beside the upper arm and a visible “Hide Selected” notice; the supplied notes report temporarily hidden geometry.
- **Interpretation — hypotheses:** The visible chest surface is arranged around the current breast forms. Shoulder/armpit junctions may concentrate deformation during large arm or proportion changes, and broad back polygons may limit localized muscle shaping. Compatibility with flatter, broader, muscular, androgynous, or combined chest/shoulder morphs is unknown. None of these hypotheses establishes a defect or need for reconstruction.
- **Confidence and justification:** High for the visible regional edge arrangements and breast-shaped surface forms in the readable screenshots. Medium for approximate bilateral similarity based on front/back appearance only. Low or unverified for continuity in the right-side views, exact symmetry, topology quality under deformation, and all morphing claims.
- **Limitations or contradictory evidence:** The right-side images do not establish whether the apparent opening is hidden geometry or an intrinsic boundary; do not infer a hole or mesh defect. Cyan/red edge overlays have unknown meaning. The screenshot pairs repeat the same directions with different shading. No three-quarter view, vertex-valence calculation, geometric strain analysis, or deformation test was performed. The source file and normalized-copy status are attributed to the user-supplied notes rather than shown in the images. Blender 5.3 is stated in the notes but is not visible in these screenshots.
- **Recommended verification experiment:** Pending separate authorization, obtain unobstructed shoulder/underarm three-quarter views in the testing copy, then consider read-only topology inspection and controlled shoulder/chest morph tests on a disposable copy. No scene change, mesh-data inspection, or deformation test was performed or approved here.
- **Disposition:** Retain Candidate B for further evaluation as a provisional body candidate. No master topology is selected or approved, and no geometry modification is authorized.

### AHC-I002-M005 — Three-quarter shoulder and armpit topology review

- **Candidate and mesh identity:** B; object `Retopo_-_Base`; mesh datablock `Retopo_-_Base`; source attributed to `Master_Mesh_Evaluator_Testing.blend` by the supplied M005 notes, not shown in the images.
- **Anatomical region:** Shoulder roots, deltoid region, armpits, upper chest, upper back, and upper-arm connections.
- **Measurement or observation method:** Direct visual review of six accessible user-provided User Perspective screenshots, with approximate front-side, rear, and opposite front-side three-quarter views. No precise camera angles were supplied. The UI shows `Retopo_-_Base` and displays 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles; these are screenshot-displayed values, not new measurements.
- **Supporting evidence:** Six supplied E01–E06 views are mapped to their preserved copies below. The source SHA-256 hashes match the copies.

| Evidence | Supplied source screenshot | Preserved evidence copy |
|---|---|---|
| E01 — Front-side three-quarter, dark | `Screenshot 2026-11-19 142500.png` | `I002_B_RetopoBase_front_threequarter_sideA_dark.png` |
| E02 — Same side, light | `Screenshot 2026-11-19 142516.png` | `I002_B_RetopoBase_front_threequarter_sideA_light.png` |
| E03 — Rear three-quarter, light | `Screenshot 2026-11-19 142539.png` | `I002_B_RetopoBase_rear_threequarter_light.png` |
| E04 — Same rear angle, dark | `Screenshot 2026-11-19 142555.png` | `I002_B_RetopoBase_rear_threequarter_dark.png` |
| E05 — Opposite front-side three-quarter, dark | `Screenshot 2026-11-19 142629.png` | `I002_B_RetopoBase_front_threequarter_sideB_dark.png` |
| E06 — Same opposite side, light | `Screenshot 2026-11-19 142641.png` | `I002_B_RetopoBase_front_threequarter_sideB_light.png` |
- **Direct observations:** The upper arms extend roughly horizontally and show lengthwise edge rows that meet differently oriented diagonal topology near the shoulders. Front and rear three-quarter views show the underarm surface connecting visually into the torso, with no opening as large as the one in M004. The front-side views show breast-shaped surface regions extending toward the outer chest and shoulder roots; the rear views show broad upper-back polygons transitioning toward the shoulders. Opposing front-side views appear broadly similar. Cyan-highlighted edges are visible, but their meaning is not established.
- **Interpretation — hypotheses:** The absence of a comparable gap makes M004’s temporarily hidden-geometry explanation plausible, but does not verify that hidden faces were restored or establish mesh connectivity. Shoulder articulation, underarm compression, combined chest/shoulder morphs, and localized back-muscle shaping remain untested risks. No topology defect or need for reconstruction is demonstrated.
- **Confidence and justification:** High for the visible shoulder/arm edge organization and underarm surface appearance in these views; medium for broad left/right similarity; plausible but unverified for M004’s apparent opening being caused by hidden geometry. Deformation quality, exact symmetry, and morph compatibility remain unverified.
- **Limitations or contradictory evidence:** The screenshots show a static T-like pose. Repeated shading pairs show the same approximate angles and are not independent views. The exact source file and normalized-copy status are user-attributed, not displayed. No live mesh-data inspection, connectivity/valence check, or deformation experiment was performed. One additional attached screenshot, `Screenshot 2026-11-19 142456.png`, is outside the supplied E01–E06 list and is not used for this finding because its viewport labels are cropped.
- **Recommended verification experiment:** Pending separate authorization, obtain unobstructed close three-quarter views of the shoulder/underarm and inspect relevant topology read-only; later test arm positions and combined shoulder/chest morphs only on authorized disposable copies.
- **Disposition:** Continue evaluating Candidate B as a provisional body candidate. No master topology or geometry modification is approved.
- **Evidence-review note:** A separate critical review pass was completed by the same agent that prepared this report; it is not an independent review.

### AHC-I002-M006 — Waist, abdomen, pelvis, and upper-thigh topology

- **Candidate and mesh identity:** Candidate B; object `Retopo_-_Base`; mesh datablock `Retopo_-_Base`. The supplied M006 brief attributes the screenshots to `Master_Mesh_Evaluator_Testing.blend` and a normalized testing copy; neither the filepath nor normalization state is visible in the screenshots.
- **Anatomical region:** Waist, abdomen, pelvis/hips, gluteal region, groin, and upper thighs.
- **Measurement or observation method:** Direct visual review of ten user-supplied static Blender viewport screenshots across five view directions: front orthographic, right orthographic, back orthographic, front-side perspective, and rear-side perspective. The UI identifies `Retopo_-_Base` and displays 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles; these are screenshot-displayed counts, not new measurements. For this M006 review, no Blender scene was opened and no mesh data was queried.
- **Supporting evidence:** The ten screenshots were copied byte-for-byte to the existing Investigation 002 evidence folder. Source and copy SHA-256 values match. The M006 brief’s `image(...)` labels differ slightly in timestamp from the attached Windows screenshot filenames; the mapping below is matched by view, shading, and order, and both labels are retained for traceability.

| Evidence | M006 brief image label | Attached source screenshot | Preserved evidence copy |
|---|---|---|---|
| E01 — Front orthographic, light | `image(20261119-203358).png` | `Screenshot 2026-11-19 143355.png` | `I002_B_RetopoBase_waist_front_light.png` |
| E02 — Front orthographic, dark | `image(20261119-203415).png` | `Screenshot 2026-11-19 143410.png` | `I002_B_RetopoBase_waist_front_dark.png` |
| E03 — Right orthographic, light | `image(20261119-203436).png` | `Screenshot 2026-11-19 143434.png` | `I002_B_RetopoBase_waist_right_light.png` |
| E04 — Right orthographic, dark | `image(20261119-203447).png` | `Screenshot 2026-11-19 143445.png` | `I002_B_RetopoBase_waist_right_dark.png` |
| E05 — Back orthographic, dark | `image(20261119-203459).png` | `Screenshot 2026-11-19 143457.png` | `I002_B_RetopoBase_waist_back_dark.png` |
| E06 — Back orthographic, light | `image(20261119-203510).png` | `Screenshot 2026-11-19 143508.png` | `I002_B_RetopoBase_waist_back_light.png` |
| E07 — Front-side perspective, light | `image(20261119-203523).png` | `Screenshot 2026-11-19 143521.png` | `I002_B_RetopoBase_waist_frontside_light.png` |
| E08 — Front-side perspective, dark | `image(20261119-203536).png` | `Screenshot 2026-11-19 143533.png` | `I002_B_RetopoBase_waist_frontside_dark.png` |
| E09 — Rear-side perspective, dark | `image(20261119-203553).png` | `Screenshot 2026-11-19 143552.png` | `I002_B_RetopoBase_waist_rearside_dark.png` |
| E10 — Rear-side perspective, light | `image(20261119-203605).png` | `Screenshot 2026-11-19 143603.png` | `I002_B_RetopoBase_waist_rearside_light.png` |

- **Directly observed:** Front and back views show a visibly narrower waist transitioning to a wider pelvis/hip outline, with roughly transverse rows and vertical/diagonal edge paths across the displayed torso and upper thighs. The front lower abdomen has a small converging, chevron-like edge arrangement that fans toward the groin and inner-thigh junction. The right profile shows an inward waist contour followed by posterior pelvic/gluteal projection and a transition into the upper thigh. Three-quarter views show the front and rear surfaces and edge paths around the waist, hips, and upper thighs. Front and back outlines appear broadly similar across the centerline; this is visual only. Cyan-highlighted edges are visible in some views, but their attribute or meaning is unknown.
- **Interpretation — hypotheses:** The views show edge flow spanning the waist, abdomen, pelvis, groin, and upper thighs. Local convergence near the lower abdomen and groin merits review during any future proportion or leg-position work. The images do not establish a defect, exact connectivity, anatomy accuracy, or morph suitability. A visually continuous surface in these views is not proof of mesh connectivity.
- **Confidence and justification:** High for the visible contours and edge arrangements because the relevant regions are readable across front, side, back, and three-quarter views. Medium for approximate visual bilateral similarity. Exact symmetry, vertex correspondence, valence, manifoldness, self-intersection, and deformation behavior are unverified.
- **Limitations or contradictory evidence:** Light/dark pairs repeat the same five view directions and are not independent angular evidence. The screenshots are static and cropped to the waist-to-upper-thigh region; they do not show the complete body or lower limbs. The filename, Blender 5.3 version, and normalized status are attributed by the supplied M006 brief, not confirmed by visible screenshot content. Screenshot counts are not an audit. For this M006 review, no Blender scene or mesh data was inspected, and no deformation was performed. Highlighted edge meaning is unresolved.
- **Recommended verification experiment:** Pending separate authorization, perform a read-only topology and symmetry check around the lower-abdominal and groin convergence. If later approved, use an authorized disposable copy to test isolated and combined waist, hip, abdomen, and thigh changes, followed by representative hip/upper-leg movement. No such checks or experiments were performed here.
- **Disposition:** Continue evaluating Candidate B as a provisional body candidate. No master mesh, morph compatibility, or topology change is approved.
- **Evidence-review note:** The same agent authored and critically reviewed this entry; this is not an independent review.

### AHC-I002-M007 — Legs, knees, calves, and ankles topology

- **Candidate and mesh identity:** Candidate B; object `Retopo_-_Base`; mesh datablock `Retopo_-_Base`. The supplied M007 brief attributes the screenshots to `Master_Mesh_Evaluator_Testing.blend`; the filepath and runtime version are not visible in the screenshots.
- **Anatomical region:** Cropped lower thighs, knees, shins, calves, ankles, and visible ankle-to-foot transitions.
- **Measurement or observation method:** Direct visual review of ten user-supplied static Blender viewport screenshots across five view directions: front orthographic, right orthographic, back orthographic, and two opposing oblique perspective views. The UI identifies `Retopo_-_Base` and displays 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles; these are whole-object screenshot counts, not regional measurements. The screenshots show zero selected vertices, edges, and faces. No Blender scene or mesh data was queried for M007.
- **Supporting evidence:** The ten screenshots were copied byte-for-byte to the existing Investigation 002 evidence folder. Source and copy SHA-256 values match. The M007 brief’s `image(...)` labels differ slightly in timestamp from the attached Windows screenshot filenames; the mapping below follows the visible direction and shading, retaining both labels.

| Evidence | M007 brief image label | Attached source screenshot | Preserved evidence copy |
|---|---|---|---|
| E01 — Front orthographic, light | `image(20261119-203919).png` | `Screenshot 2026-11-19 143916.png` | `I002_B_RetopoBase_legs_front_light.png` |
| E02 — Front orthographic, dark | `image(20261119-203931).png` | `Screenshot 2026-11-19 143929.png` | `I002_B_RetopoBase_legs_front_dark.png` |
| E03 — Right orthographic, dark | `image(20261119-203944).png` | `Screenshot 2026-11-19 143942.png` | `I002_B_RetopoBase_legs_right_dark.png` |
| E04 — Right orthographic, light | `image(20261119-203955).png` | `Screenshot 2026-11-19 143955.png` | `I002_B_RetopoBase_legs_right_light.png` |
| E05 — Back orthographic, light | `image(20261119-204018).png` | `Screenshot 2026-11-19 144016.png` | `I002_B_RetopoBase_legs_back_light.png` |
| E06 — Back orthographic, dark | `image(20261119-204030).png` | `Screenshot 2026-11-19 144029.png` | `I002_B_RetopoBase_legs_back_dark.png` |
| E07 — Oblique perspective, light | `image(20261119-204051).png` | `Screenshot 2026-11-19 144048.png` | `I002_B_RetopoBase_legs_oblique_light.png` |
| E08 — Oblique perspective, dark | `image(20261119-204115).png` | `Screenshot 2026-11-19 144113.png` | `I002_B_RetopoBase_legs_oblique_dark.png` |
| E09 — Opposite oblique perspective, dark | `image(20261119-204134).png` | `Screenshot 2026-11-19 144132.png` | `I002_B_RetopoBase_legs_opposite_oblique_dark.png` |
| E10 — Opposite oblique perspective, light | `image(20261119-204145).png` | `Screenshot 2026-11-19 144143.png` | `I002_B_RetopoBase_legs_opposite_oblique_light.png` |

- **Directly observed:** Front and back views show lower-leg edge rows running lengthwise and across the visible calves and shins. The calf outlines are fuller than the lower legs near the ankles, where the silhouette narrows. Edge direction and spacing visibly change near the knee and ankle transitions. The right-side views show a knee-region profile change, posterior calf volume, and the ankle/heel/foot outline. Opposing oblique views show both lower legs and partial feet from additional angles; the visible surface appears to continue from ankle onto the foot, but mesh connectivity is not established. Front and back views look broadly similar across the legs; this is visual only.
- **Interpretation — hypotheses:** The visible row and contour changes indicate region-specific layout around the knee, calf, and ankle rather than a uniform shaft. These junctions merit later review for proportion changes and articulation. The screenshots do not demonstrate knee flexion, ankle motion, calf morph compatibility, or suitability for rigging. No structural defect or need for reconstruction is established.
- **Confidence and justification:** High for the visible lower-leg silhouettes and edge-row arrangements in the readable views. Medium for approximate bilateral similarity. Complete knee-loop construction, vertex correspondence, topology properties, and all deformation claims remain unverified because the screenshots are static and the knee is not shown close enough.
- **Limitations or contradictory evidence:** Light/dark pairs repeat five view directions and are not independent angular evidence. The upper thighs are cropped in most views, and the knee region lacks sufficient close-up detail to establish a complete joint-loop system. Feet appear only partially and are reserved for a separate review. Screenshot statistics are whole-object values, not measurements of the legs. Blender 5.3 and the source filepath are attributed by the M007 brief, not confirmed in the screenshots. No mesh data, deformation, or rigging was inspected or performed.
- **Recommended verification experiment:** Pending separate authorization, capture close front, side, and rear knee views and perform a read-only edge/valence review. If later approved, use a disposable copy to test controlled knee flexion, ankle rotation, and isolated then combined calf/lower-leg proportion changes. Review detailed foot topology separately. No such inspection or experiment was performed here.
- **Disposition:** Continue evaluating Candidate B as a provisional body candidate. No master mesh, rigging, shape keys, deformation capability, or topology change is approved.
- **Evidence-review note:** The same agent authored and critically reviewed this entry; this is not an independent review.

### AHC-I002-M008 — Feet, heels, forefoot, and toe topology

- **Candidate and mesh identity:** Candidate B; object `Retopo_-_Base`; mesh datablock `Retopo_-_Base`. The supplied M008 brief attributes the views to `Master_Mesh_Evaluator_Testing.blend` and its normalized testing copy; neither the filepath nor normalization state is visible in the screenshots.
- **Anatomical region:** Ankles, heels, arches, midfoot, instep, forefoot, toe region, and visible lower-foot surfaces.
- **Measurement or observation method:** Direct visual review of ten user-supplied static Blender viewport screenshots across five view directions: front orthographic, right orthographic, back orthographic, oblique heel/underside, and front three-quarter. The UI identifies `Retopo_-_Base` and displays 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles; these are whole-object screenshot counts, not regional measurements. The screenshots display zero selected vertices, edges, and faces. No Blender scene or mesh data was queried for M008.
- **Supporting evidence:** The ten screenshots were copied byte-for-byte into the existing Investigation 002 evidence folder. Source and copy SHA-256 values match. The M008 brief’s `image(...)` timestamps differ from the attached Windows filenames; the mapping below follows view, shading, and sequence. E10’s label and attachment filename differ by about 15 seconds, so their correspondence is based on the matching view/shading position in the supplied sequence.

| Evidence | M008 brief image label | Attached source screenshot | Preserved evidence copy |
|---|---|---|---|
| E01 — Front orthographic, light | `image(20261119-204428).png` | `Screenshot 2026-11-19 144425.png` | `I002_B_RetopoBase_feet_front_light.png` |
| E02 — Front orthographic, dark | `image(20261119-204440).png` | `Screenshot 2026-11-19 144437.png` | `I002_B_RetopoBase_feet_front_dark.png` |
| E03 — Right orthographic, dark | `image(20261119-204455).png` | `Screenshot 2026-11-19 144451.png` | `I002_B_RetopoBase_feet_right_dark.png` |
| E04 — Right orthographic, light | `image(20261119-204508).png` | `Screenshot 2026-11-19 144506.png` | `I002_B_RetopoBase_feet_right_light.png` |
| E05 — Back orthographic, light | `image(20261119-204522).png` | `Screenshot 2026-11-19 144519.png` | `I002_B_RetopoBase_feet_back_light.png` |
| E06 — Back orthographic, dark | `image(20261119-204536).png` | `Screenshot 2026-11-19 144534.png` | `I002_B_RetopoBase_feet_back_dark.png` |
| E07 — Oblique heel/underside, dark | `image(20261119-204606).png` | `Screenshot 2026-11-19 144602.png` | `I002_B_RetopoBase_feet_heel_underside_dark.png` |
| E08 — Oblique heel/underside, light | `image(20261119-204620).png` | `Screenshot 2026-11-19 144618.png` | `I002_B_RetopoBase_feet_heel_underside_light.png` |
| E09 — Front three-quarter, light | `image(20261119-204643).png` | `Screenshot 2026-11-19 144640.png` | `I002_B_RetopoBase_feet_front_threequarter_light.png` |
| E10 — Front three-quarter, dark | `image(20261119-204710).png` | `Screenshot 2026-11-19 144655.png` | `I002_B_RetopoBase_feet_front_threequarter_dark.png` |

- **Directly observed:** The feet narrow at the ankles and broaden toward the midfoot and forefoot. Side views show a rounded posterior heel and a changing underside contour with an arch-like profile. Back views show rounded heel volumes. Front and front three-quarter views show a broad, rounded forefoot without visible individual toe separations, toe tips, or spaces between toes. Edge directions change between ankle, heel, midfoot, and forefoot. The surface appears to continue across these regions in the views, but actual mesh connectivity is not proven. The paired feet look broadly similar; this is visual only.
- **Interpretation — hypotheses:** The current visible forefoot is a simplified, undivided shape. It does not directly show individual toe forms for customization. If individually adjustable toes or detailed barefoot presentation are required, a future topology or geometry strategy may be needed; that requirement and method have not been approved. Ankle articulation, arch/sole morphs, heel changes, footwear fit, and topology compatibility remain untested.
- **Confidence and justification:** High that no individual toes are visibly separated in the supplied front and front three-quarter views, and high for the broad heel/forefoot silhouettes shown. Medium for the arch-like contour and approximate bilateral similarity, based on limited side/back views. Complete plantar topology, connectivity, exact symmetry, and all deformation claims remain unverified.
- **Limitations or contradictory evidence:** Light/dark pairs repeat five view directions and do not provide ten independent angles. The underside appears only in oblique heel/underside views; no complete bottom orthographic view is supplied. The exact source file, normalized state, and Blender 5.3 version are attributed by the M008 brief, not confirmed by the screenshots. Whole-object counts are not foot measurements. Zero selected elements describe only screenshot selection state. No mesh data, deformation, rigging, or footwear fit was inspected or tested.
- **Recommended verification experiment:** Pending separate authorization, obtain a complete bottom orthographic view and conduct read-only connectivity and local topology inspection of the ankle, heel, and plantar regions. First define whether individually modeled or adjustable toes are an approved master-mesh requirement. If later authorized, compare geometry strategies and test foot/ankle proportions on a disposable copy. No such inspection or experiment was performed here.
- **Disposition:** Continue evaluating Candidate B as a provisional body candidate. Record the absence of visible individual toes as a current modeling limitation; treat reconstruction as conditional on approved foot requirements. No master mesh, topology modification, shape keys, rigging, or deformation capability is approved.
- **Evidence-review note:** The same agent authored and critically reviewed this entry; this is not an independent review.

### AHC-I002-M009 — Arms, elbows, wrists, hands, and finger topology

- **Candidate and mesh identity:** Candidate B; object `Retopo_-_Base`; mesh datablock `Retopo_-_Base`. The M009 brief attributes the views to `Master_Mesh_Evaluator_Testing.blend`; the filepath, normalization state, and Blender version are not independently confirmed by the screenshots.
- **Anatomical region:** Upper arms, elbows, forearms, wrists, palms, finger roots/webbing, fingers, thumbs, and transitions between these regions.
- **Measurement or observation method:** Direct visual review of 20 static user-supplied Blender viewport screenshots, including front, back, and top orthographic views; four opposing three-quarter views; isolated arm/hand views; and a close top view of the hand/finger roots. Visible UI identifies `Retopo_-_Base` and shows 2,939 vertices, 5,879 edges, 2,942 faces, and 5,874 triangles. These are whole-object counts, not regional measurements. No Blender scene, mesh datablock, or topology was queried for M009, and no deformation test was performed.
- **Supporting evidence:** The 20 screenshots named by the M009 brief were copied byte-for-byte into the existing Investigation 002 evidence folder. SHA-256 values for all source/copy pairs match. The brief's `image(...)` labels and attached Windows filenames differ by small timestamp offsets; the mapping below follows the screenshot sequence and visible view/shading. Four additional screenshots attached in the user message (`145133`, `145146`, `145157`, `145217`) are outside the brief's 20-image manifest and are not registered as M009 evidence.

| Evidence | M009 brief image label and view | Attached source screenshot | Preserved evidence copy |
|---|---|---|---|
| E01 — Front orthographic, wider arms | `image(20261119-205256).png` | `Screenshot 2026-11-19 145255.png` | `I002_B_RetopoBase_arms_front_wide.png` |
| E02 — Right-side view with overlap | `image(20261119-205306).png` | `Screenshot 2026-11-19 145305.png` | `I002_B_RetopoBase_arms_right_side_overlap.png` |
| E03 — Back orthographic | `image(20261119-205316).png` | `Screenshot 2026-11-19 145315.png` | `I002_B_RetopoBase_arms_back.png` |
| E04 — Top orthographic, wireframe appearance | `image(20261119-205330).png` | `Screenshot 2026-11-19 145330.png` | `I002_B_RetopoBase_arms_top_wire.png` |
| E05 — Top orthographic, solid shading | `image(20261119-205357).png` | `Screenshot 2026-11-19 145339.png` | `I002_B_RetopoBase_arms_top_solid.png` |
| E06 — Front orthographic, solid shading | `image(20261119-205418).png` | `Screenshot 2026-11-19 145416.png` | `I002_B_RetopoBase_arms_front_solid.png` |
| E07 — Side view with overlap | `image(20261119-205428).png` | `Screenshot 2026-11-19 145427.png` | `I002_B_RetopoBase_arms_right_side_overlap_solid.png` |
| E08 — Back orthographic, solid shading | `image(20261119-205442).png` | `Screenshot 2026-11-19 145439.png` | `I002_B_RetopoBase_arms_back_solid.png` |
| E09 — Front three-quarter | `image(20261119-205459).png` | `Screenshot 2026-11-19 145458.png` | `I002_B_RetopoBase_arms_front_threequarter.png` |
| E10 — Rear three-quarter | `image(20261119-205508).png` | `Screenshot 2026-11-19 145508.png` | `I002_B_RetopoBase_arms_rear_threequarter.png` |
| E11 — Opposing rear three-quarter | `image(20261119-205520).png` | `Screenshot 2026-11-19 145519.png` | `I002_B_RetopoBase_arms_opposing_rear_threequarter.png` |
| E12 — Opposing front three-quarter | `image(20261119-205535).png` | `Screenshot 2026-11-19 145534.png` | `I002_B_RetopoBase_arms_opposing_front_threequarter.png` |
| E13 — Isolated arm/hand, light shading | `image(20261119-205620).png` | `Screenshot 2026-11-19 145618.png` | `I002_B_RetopoBase_arm_hand_isolated_light.png` |
| E14 — Isolated arm/hand, dark shading | `image(20261119-205629).png` | `Screenshot 2026-11-19 145628.png` | `I002_B_RetopoBase_arm_hand_isolated_dark.png` |
| E15 — Isolated side-like arm, red proximal region | `image(20261119-205651).png` | `Screenshot 2026-11-19 145649.png` | `I002_B_RetopoBase_arm_isolated_side_red_proximal.png` |
| E16 — Similar isolated arm, light shading | `image(20261119-205715).png` | `Screenshot 2026-11-19 145713.png` | `I002_B_RetopoBase_arm_isolated_side_light.png` |
| E17 — Front orthographic, isolated arm | `image(20261119-205745).png` | `Screenshot 2026-11-19 145744.png` | `I002_B_RetopoBase_arm_isolated_front.png` |
| E18 — Top orthographic, isolated arm/hand | `image(20261119-205756).png` | `Screenshot 2026-11-19 145754.png` | `I002_B_RetopoBase_arm_hand_isolated_top.png` |
| E19 — Back orthographic, isolated arm | `image(20261119-205808).png` | `Screenshot 2026-11-19 145807.png` | `I002_B_RetopoBase_arm_isolated_back.png` |
| E20 — Top orthographic, hand/finger roots close-up | `image(20261119-205830).png` | `Screenshot 2026-11-19 145829.png` | `I002_B_RetopoBase_hand_finger_roots_top_close.png` |

- **Supporting evidence — direct visual observations:** The arms extend in a near-horizontal T-like pose. Several longitudinal edge paths and cross-sectional rows are visible along the upper arms and tapering forearms. The elbow areas show changes in surface profile, edge direction, and spacing; static straight-arm views do not show flexion behavior or establish complete front/back loop correspondence. The forearms narrow toward the wrists, where the surface redirects into wider palm regions. The palms contain longitudinal and diagonal paths and more local junctions near the finger roots. Each hand visibly has four distinguishable fingers and an angled thumb. Cross-sectional rows run along finger and thumb shafts; their tips appear simplified and rounded or somewhat flattened. The digits are shown in an open, somewhat spread position. The left and right arrangements look broadly similar in the views, but this is visual similarity only. Fine nails, creases, tendons, and detailed knuckle contours are not clearly resolved.
- **Interpretation:** The images support recognizable arm, wrist, palm, separate-digit, and thumb forms as useful references for further proportion research. Candidate proportion controls could include arm length/width, upper-arm muscularity, forearm thickness/taper, wrist circumference, palm dimensions, finger length/thickness/spacing, and thumb size/position; no such control has been demonstrated or approved. Separate visible digits do not prove independent articulation, suitable joint loops, topology quality, or successful morphing.
- **Strengths — visible structure only:** M009-S01: separately distinguishable fingers provide a starting point for digit customization research. M009-S02: the angled thumb and visible palm attachment provide a starting point for thumb proportion and movement research. M009-S03: longitudinal and cross-sectional arm arrangements provide a visible basis for proportion studies. M009-S04: the surface presents recognizable arm-to-wrist-to-palm-to-digit transitions. Confidence is high that these forms are visible; all deformation and exact-connectivity claims remain unverified.
- **Potential risks — hypotheses only:** M009-R01: elbow flexion may cause compression, stretching, pinching, or volume loss. M009-R02: broad or simplified upper-arm areas may limit large muscularity changes. M009-R03: forearm twist may distort the surface. M009-R04: wrist articulation may concentrate deformation at the narrow transition. M009-R05: finger bending may pinch or collapse around joints. M009-R06: changes to digit length, thickness, or spacing may affect finger roots and webbing. M009-R07: thumb opposition may concentrate deformation at its angled root. M009-R08: individually plausible arm and hand morphs may interact poorly, including broad palm + short fingers, narrow palm + thick fingers, long fingers + increased splay, large thumb + narrow palm, or muscular forearm + slender hands. These remain untested risks, not observed failures. M009-R09 records the confirmed evidence ambiguity around red-highlighted faces in isolated views; it confirms no geometry defect.
- **Isolated-arm display ambiguity:** Red-highlighted surfaces appear at the proximal end of isolated-arm views. The isolation method and cause of the red appearance were not established. Possible viewport or display explanations remain unverified. Do not classify the area as defective, open, capped, disconnected, or incorrectly oriented without a separate authorized check.
- **Confidence and justification:** High for the visible arm contours, taper, palms, four distinguishable fingers, and angled thumbs because these appear in multiple orthographic, three-quarter, and isolated views. Medium for approximate left/right visual similarity. Unverified for exact mirrored positions or digit correspondence, connectivity/boundary state, vertex valence, anatomical loop placement, all articulation/morph behavior, and the meaning of the red-highlighted region.
- **Limitations or contradictory evidence:** Some contextual and isolated views overlap the arm and torso or crop the joint regions; the exact isolation method is unknown. The repeated light/dark views increase edge visibility but are not additional viewing directions. Object statistics are whole-mesh counts. The source file, normalized state, and Blender version are attributed by the brief rather than independently verified from every screenshot. The four out-of-manifest screenshots noted above were not included in the evidence table. No scene or mesh inspection, rigging, morphing, or deformation experiment was performed.
- **Recommended verification experiment:** Pending separate authorization, first identify the isolated-arm display state and read-only inspect the proximal boundary/connectivity. Then inspect local topology, valence, and bilateral correspondence at elbows, wrists, finger joints, finger roots/webbing, and thumb attachments. Define intended proportions and poses before controlled experiments. If later authorized, use disposable copies to test elbow flexion, forearm pronation/supination, wrist articulation, individual finger bending/splaying, thumb opposition/grasping, and selected compound morph combinations. None of these checks or experiments was performed here.
- **Disposition:** Retain Candidate B for further evaluation and preserve its visible hand geometry as a candidate reference. No master mesh, topology modification, shape keys, rigging, reconstruction, or deformation capability is approved. No confirmed structural defect or mandatory reconstruction is established by M009.
- **Evidence-review note:** The same agent authored and critically reviewed this entry; this is not an independent review.

## 7. Provisional interpretation and next steps

The MCP screenshot capture limitation remains unresolved, but the supplied manual views now permit partial review of Candidate B’s head, upper torso, shoulder/underarm surfaces, waist-to-upper-thigh region, lower legs, feet, arms, elbows, wrists, and hands. Investigation 001’s measured facts remain valid as reported. Retopo_-_Base stays a provisional body candidate; the visible featureless head raises a reconstruction risk, and its facial topology remains unapproved. The jaw-to-neck, shoulder/armpit, lower-abdominal/groin, knee, ankle, elbow, wrist, finger-root, and thumb-root edge layouts are review points, not confirmed defects. No experiment, reconstruction, or asset modification is authorized.

The broad three-quarter views in M005 reduce the shoulder-view gap, M006 adds waist-to-upper-thigh views, M007 adds lower-leg views, M008 adds focused views of the feet, and M009 adds arm and hand views. Remaining visual gaps include a trustworthy full-body silhouette, close knee views, a complete bottom view of the sole, and closer unobstructed elbow, wrist, finger-joint, and thumb-root views. A later authorized review can compare A and C visually and inspect the B variants selectively. Any mesh query or deformation test remains subject to its own authorization and scope.

## 8. Manual Blender screenshot checklist

Use Blender’s own viewport and a manual operating-system screenshot tool. Do not rely on the MCP image endpoints that failed this check. Do not save the .blend.

1. Confirm Blender 5.3.0 and the exact open file, Master_Mesh_Evaluator.blend. Keep a record of the current collection visibility so it can be restored.
2. In the Outliner, expand the intended candidate collection and select the exact object. Confirm the object name and mesh-data name in the Outliner/Object Data properties. Keep the Outliner and viewport header visible in the screenshot.
3. Isolate the candidate for clarity by using collection visibility controls only if necessary; restore every changed eye icon afterward. Do not change materials, geometry, modifiers, pose, or scene settings.
4. Candidate B head front/right-side and upper-torso orthographic views are preserved under AHC-I002-F005, F006, and M004. Broad front-side and rear three-quarter shoulder views are preserved under AHC-I002-M005. Waist-to-upper-thigh views are preserved under AHC-I002-M006. Lower-leg views are preserved under AHC-I002-M007. Foot views are preserved under AHC-I002-M008. Arm and hand views are preserved under AHC-I002-M009. If further evidence is authorized, capture closer unobstructed shoulder/underarm views. Keep the orientation gizmo and viewport header in frame.
5. Remaining useful views include the overall candidate silhouette, close knee views, a complete bottom view of the sole, and closer elbow, wrist, finger-joint, and thumb-root views. Include enough of the Outliner to identify the active candidate and object.
6. For Candidate B, capture Retopo_-_Base first; inspect X2, X4, and Sculpt_w/_MakeHuman_Hands only in separate, clearly labeled views. Do not overlay unlike meshes and infer matching edge flow from their silhouettes.
7. For Candidate A, capture the body and the four-edge boundary loop at a readable scale. If entering Edit Mode to show the loop, do not transform, delete, or otherwise alter geometry; return to Object Mode afterward.
8. For Candidate C, capture the full assembly and separate close views of the head, shoulder/chest, pelvis, and limb joints. Keep component names visible; do not join or hide parts without recording and restoring their prior visibility.
9. Before saving each image, verify: exact candidate and object name; requested view label and orientation gizmo; correct mesh visible; requested region fills enough of the view; wireframe edges are readable; and the image was captured after the current viewport was set.
10. Save only screenshots, if desired, under Documentation/Evaluations/Evidence/Investigation_002/ with stable names such as I002_B_RetopoBase_back_wire.png, I002_B_RetopoBase_threequarter_face_wire.png, I002_A_FemaleBase_boundary_close.png, and I002_C_assembly_front.png. Attach or provide those files for review. Candidate B head, upper-torso, shoulder three-quarter, waist-to-upper-thigh, lower-leg, foot, and arm/hand images are already stored there. Do not save or overwrite Master_Mesh_Evaluator.blend.
11. Restore collection visibility, workspace, viewport, mode, active object, and selection to their prior values. Do not save the .blend.

## 9. Lessons and human approval checkpoint

A live JSON description and an MCP screenshot are separate evidence sources; agreement must be checked before treating an MCP image as current. The supplied manual images support limited Candidate B head, upper-torso, shoulder/underarm, waist-to-upper-thigh, lower-leg, foot, and arm/hand observations. Shading variants from the same direction do not add viewing angles. M005 makes hidden geometry a plausible explanation for the M004 opening, but does not verify that state. M006–M009 do not establish exact topology properties or morph performance. M008 shows no visible individual toes; M009 shows separate fingers and thumbs, but neither finding establishes joint behavior. A complete plantar view, full-body silhouette, and close knee-loop views remain outstanding; the M009 red proximal surfaces remain ambiguous.

No master mesh, topology change, deformation experiment, retopology, asset reconstruction, or add-on work is approved. Per the user’s decision, Retopo_-_Base remains a provisional body candidate and its facial topology is not approved. Human review is required before proceeding. Investigation 002 stops here pending additional evidence.
