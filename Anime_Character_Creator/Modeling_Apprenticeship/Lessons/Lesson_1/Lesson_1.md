# Lesson 1 — Vtuber Modeling Practice

- **Record status:** IN PROGRESS; Parts 1 and 2 checkpoints recorded.
- **Procedure state:** OBSERVED.
- **Replay outcome:** UNRESOLVED — the user positively reviewed the three-ring refinement as much better. It remains a guided shared-scene attempt, so no independent replay is claimed.
- **Observation scope:** The user authorized review of the Part 1 and Part 2 recordings, supplied screenshots, and named `.blend` file. The file and current scene were inspected read-only after confirming the exact path.
- **Related AHC Finding or issue ID:** N/A — no mesh issue was identified in this checkpoint.

## Lesson and source

- **User's learning objective:** Set up front and side reference images, then develop the initial cube into a neck and shoulder blockout.
- **Tutorial source:** The specific tutorial title, creator, link, and timestamp were not supplied. `Lesson_1_01.mp4` is the user's modeling recording.
- **Reference-art provenance:** The scene references `Reference_Art_Vtuber_Models.jpg`. Its creator, source, license, and permitted downstream use are unresolved. Keep this as practice material; its presence in the file does not establish rights for AHC production use.
- **User's explanation:** Part 1 added front and side references, created a basic cube with a Mirror modifier, and resized the cube for the neck.

## Checkpoint CP-L1-P1-01 — Part 1: references and neck block

- **User marked this part complete:** 2026-11-20.
- **Blender file:** [Vtuber_Modeling_Practice.blend](Vtuber_Modeling_Practice.blend)
- **Recording:** [Lesson_1_01.mp4](Lesson_1_01.mp4), 3:07, 1916 × 1022. Selected frames were reviewed at approximately 00:00:05, 00:01:02, 00:01:34, 00:02:02, 00:02:32, and 00:03:07. This was sampled-frame review, not continuous frame-by-frame inspection. Temporary extracted frame files were removed after review.
- **Blender version:** 5.3.0, confirmed from the installed executable (`Blender 5.3.0`, build date 2026-11-10). The supplied image and recording title bars show the same version.
- **Saved-file state at review:** The active Blender path matched the named file; Blender reported `is_saved: true`, `is_dirty: false`, and a file size of 93,454 bytes. File modification time was 2026-11-20 1:26:40 PM local time. No save or scene edit was issued during review.

### User-reported procedure

1. Added front and side modeling references.
2. Created a basic cube and attached a Mirror modifier.
3. Resized the cube for use as the neck block.

### Video observations

These are observations from the selected frames; actions between frames may not be represented.

| Approximate time | Direct observation | Evidence class and limitation |
|---|---|---|
| 00:00:05 | `Cube` is selected in perspective view. The transform panel shows zero location, unit scale, and 2 m dimensions; viewport statistics show 8 vertices, 12 edges, 6 faces, and 12 triangles. | Directly observed in the recording; sampled frame only. |
| 00:01:02 | An image `Empty` is selected in perspective view while being moved; the viewport reports a 1.7511 m global move distance. | Directly observed in the recording; the frame does not establish the final placement. |
| 00:01:34 | A reference sheet is visible in Right Orthographic view. It includes the front character, a side head profile, and several face drawings. The selected image settings show 0.300 opacity. | Directly observed in the recording; source and rights remain unresolved. |
| 00:02:02 | `Side_Reference` is selected in perspective view. A save notification is visible. The image field names `Reference_Art_Vtuber_Models.jpg`. | Directly observed in the recording; this is an intermediate saved state. |
| 00:02:32 | `Cube` is selected in Front Orthographic view during a Resize operation. The viewport displays a 0.3207 m change along global Z. The Mirror modifier panel shows X enabled, Merge enabled at 0.001 m, and Clipping disabled. Statistics show 16 vertices, 24 edges, 12 faces, and 24 triangles while the modifier is visible in the viewport. | Directly observed in the recording; the operation is in progress and the value is not a final dimension. |
| 00:03:07 | The cube remains selected in Front Orthographic view. The title bar has an unsaved marker, the operation label still says `Resize`, and viewport statistics remain 16/24/12/24. | Directly observed at the final sampled frame; does not establish that the operation was confirmed or saved. |

### Saved scene observations

Read-only Blender summaries identified scene `Scene`, workspace `Layout`, Object Mode, and active object `Cube`. The scene contains five objects and one mesh datablock. `Cube`, `Front_Reference`, and `Side_Reference` are in `Lesson_1/Human_Vmodel`; `Lesson_1/Codex_Vmodel` is empty. `Camera` and `Light` are also present.

The saved `Cube` is visible and has one `Mirror` modifier. The object summary reports `show_viewport: false` and `show_render: true`. The live screenshot shows the cube under the chin/neck area in Front Orthographic view, with viewport statistics of 8 vertices, 12 edges, 6 faces, and 12 triangles. The saved object summary reports location `[0, 0, 0.375809]`, rotation `[0, 0, 0]`, scale `[0.048889, 0.048889, 0.048889]`, and dimensions `[0.097778, 0.097778, 0.097778]`. The summary did not state coordinate space or scene units; retain these as tool-reported values without interpreting them as verified physical measurements. The UI displays metric labels in the recording.

`Front_Reference` and `Side_Reference` are visible image empties, and both refer to the same image datablock, `Reference_Art_Vtuber_Models.jpg`. Their MCP-reported transforms are:

- `Front_Reference`: location `[1.150664, 4.151486, 0]`, rotation `[1.570796, 0, 0]`, scale `[1, 1, 1]`.
- `Side_Reference`: location `[3.887655, -0.187642, 0]`, rotation `[1.570796, 0, 1.570796]`, scale `[1, 1, 1]`.

The object summary did not state units or coordinate space for these values. The missing-file summary checked one external reference and reported zero missing files; it did not identify the checked path in its result.

## Evidence register

| Evidence ID | Source and method | Result supported | Class | Limitations |
|---|---|---|---|---|
| L1-P1-E01 | User-supplied screenshot; Front Orthographic view. | Front character reference, side-profile drawing, selected cube near the centerline under the chin, Mirror panel settings visible. | Directly observed. | The title bar has an unsaved marker, so this image may show a state different from the saved file. It cannot establish mesh connectivity, operation sequence, or source rights. |
| L1-P1-E02 | User recording, sampled stills at the times listed above using Windows media decoding. | Reference-image setup and cube resize states shown in the recording; final sampled frame is still in Resize with an unsaved marker. | Directly observed. | Sparse frame sampling may miss intervening actions. A preliminary sequential seek batch repeated the first frame for later positions; that batch was discarded. The listed later samples were taken in fresh media sessions with playback positions checked. Temporary PNGs were removed. |
| L1-P1-E03 | Blender live path and datablock summaries; exact active path matched the named `.blend`. | Saved, clean file state; scene/object inventory; saved Mirror viewport/render flags. | Measured/tool-reported. | Summaries do not expose every mesh property or scene-unit setting. Background CLI summary was unavailable because `blender` was not on PATH; the connected read-only summaries were used instead. |
| L1-P1-E04 | Blender object-detail summaries for `Cube`, `Front_Reference`, and `Side_Reference`. | Object transforms, modifier visibility flags, collection membership, and shared image datablock name. | Measured/tool-reported. | The summary does not specify coordinate space, unit interpretation, or the underlying image's authorship. |
| L1-P1-E05 | Installed Blender executable `--version`. | Runtime version 5.3.0, build date 2026-11-10. | Measured. | Version only; no modeling operation was performed. |

## Interpretation and unresolved questions

- **High confidence:** The named saved file contains the reference empties and a cube with a Mirror modifier. The exact active file path was confirmed before querying scene summaries.
- **High confidence:** The saved file has the Mirror modifier disabled in the viewport and enabled for render. The recording shows it enabled in the viewport during the sampled resize frames. The saved file was modified at 1:26:40 PM, later than the recording's 1:16:12 PM modification time, so the saved file represents a later state; the intervening changes are not documented.
- **Unresolved:** Whether the saved viewport-disabled Mirror state is intentional. This is a configuration difference, not a confirmed modeling error.
- **Unresolved:** Both reference empties use one image datablock. This may be intentional; confirm whether the same composite sheet is meant to serve both views.
- **Unresolved:** The reference image's creator, source, and rights; the specific tutorial source; and the scene's unit/coordinate-space settings.
- **No mistake or correction was reported** for Part 1. No alternative procedure or mesh repair is proposed here.

## Replay and transfer

- **Sanitized replay procedure:** Not prepared. This attempt used the shared active scene and is not a blind replay.
- **Replay outcome:** UNRESOLVED — user acknowledged the attempt as on track; independent replay criteria remain unmet because the target was visible in the shared scene.
- **Transfer test:** NOT PROPOSED.
- **Procedure state:** OBSERVED. REPRODUCED is pending user acceptance; no independent reproduction or generalization is claimed.

### Guided attempt 1 — user-directed shared-scene attempt

- **Authorization:** The user asked Codex to reproduce at least Part 1 in the collection they created and said they would verify the result. The collection was `Codex_Vmodel` in the active Lesson 1 file.
- **User's check criterion:** The new collection should contain a fresh cube with a Mirror modifier, sized and placed as a neck block against the existing references. The user will decide whether it is on track; no numeric tolerance was specified.
- **Isolation:** The target and its references remained in the same file and session, and Codex had already reviewed the target. This does not satisfy the approved blind-replay isolation procedure. It is recorded as a guided attempt at the user's request, not an independent replay result.
- **Starting guides:** The existing `Front_Reference` and `Side_Reference` in `Human_Vmodel` were used as visible guides. No copies of the reference objects or target mesh were made. The original `Human_Vmodel` objects were left untouched.
- **Created output:** A fresh cube mesh, `Codex_Neck_Block_Mesh`, linked to `Codex_Vmodel` as `Codex_Neck_Block`. It has 8 vertices, 12 edges, and 6 faces; object location `[0, 0, 0.38]`; scale `[0.05, 0.05, 0.05]`; and reported dimensions `[0.1, 0.1, 0.1]` Blender units. The scene unit setting was not queried.
- **Mirror settings:** X axis enabled; Y and Z disabled; Merge enabled at `0.001`; Clipping disabled; viewport display disabled; render enabled. The viewport toggle follows the saved-file state observed at the checkpoint. No render was performed.
- **Persistence:** At the time of this attempt, the active `.blend` was already dirty. Codex did not save it or overwrite the on-disk file; the user subsequently saved the active scene, as observed at Part 2.
- **Verification limitation:** The structured object summary confirmed `Codex_Neck_Block` in `Codex_Vmodel`. The MCP screenshot initially showed the original `Cube` properties, so it did not independently confirm the new viewport appearance. The user later responded "Good job," which is recorded as acceptance that the minimum attempt was on track, not as independent replay evidence.
- **Potential follow-up:** Because this is a full cube with a render-enabled Mirror modifier, mirrored surfaces may overlap in a render. This is a hypothesis only; no render check was run.

## Review limits

The Part 1 recording was inspected through selected frames, not played frame-by-frame. The initial checkpoint inspection was read-only. The separate user-authorized guided attempt used Blender Python to create `Codex_Neck_Block`; Codex did not save the file during that attempt. The user later saved the active file; the clean saved state is noted under Part 2. Temporary Part 1 video frames were extracted for review and removed. The `.blend` remains the user's source asset.

## Checkpoint CP-L1-P2-01 — Part 2: neck and shoulder blockout

- **User marked this part complete:** 2026-11-20.
- **Blender file:** [Vtuber_Modeling_Practice.blend](Vtuber_Modeling_Practice.blend)
- **Recording:** [Lesson_1_02.mp4](Lesson_Videos/Lesson_1_02.mp4), 2:47.5, 1912 × 1022 at 30 fps. Reviewed sampled frames at approximately 00:00, 00:20, 00:40, 01:00, 01:20, 01:40, 02:00, 02:20, and the final frame. This is sparse frame review, not continuous inspection.
- **Blender version:** 5.3.0, visible in the recording and current Blender window.
- **Saved scene state at review:** The active path matched the named file; Blender reported `is_saved: true` and `is_dirty: false`. File modification time was 2026-11-20 2:10:42 PM local time; the recording modification time was 2:04:07 PM, and its final frame showed an unsaved `*`. The saved file is a later state than the recording.

### User-reported procedure

1. Renamed the cube to `Body_Cube`.
2. Added split loops.
3. Removed half the cube and enabled the Mirror modifier in the viewport.
4. Shaped the cube from the top to make it rounder.
5. Scaled the geometry to give the body more shape.
6. Selected the bottom vertices and extruded down.
7. Switched to Front Orthographic view and corrected alignment.
8. Adjusted vertices around the neck and shoulders.

### Video and scene observations

These are observations from sampled frames and the current read-only scene; intervening actions may not be represented.

| Evidence ID | Direct observation | Evidence class and limitation |
|---|---|---|
| L1-P2-E01 | Early recording frames show `Body_Cube` in Edit Mode with loop-cut work underway and the Mirror modifier panel visible. Later front-view frames show a narrow neck section widening toward the shoulder line while vertices are extruded/moved and resized. | Directly observed in sampled video frames; exact operation boundaries and the reported top-rounding step are not clear from sparse sampling. |
| L1-P2-E02 | The final recorded frame is Front Orthographic in Edit Mode. The overlay reports 15 vertices, 22 edges, 8 faces, and 16 triangles. The Mirror modifier has X enabled; Clipping and Merge are checked, with the merge threshold shown as 0.001 m. | Directly observed; these are viewport overlay counts, not an independent evaluated-mesh audit. The video title bar has an unsaved marker. |
| L1-P2-E03 | The current scene has active object `Body_Cube` (`MESH`, mesh datablock `Cube`) in `Human_Vmodel`; the Mirror modifier is enabled for viewport and render. The live Front Orthographic screenshot shows X, Clipping, and Merge enabled, with 0.001 m displayed. | Blender read-only object summary plus current screenshot. Screenshot contents agree with the contemporaneous object summary; the tool did not provide a capture timestamp token. |
| L1-P2-E04 | The object summary reports location `[0, 0, 0.363472]`, scale `[0.048889, 0.048889, 0.020964]`, and dimensions `[0.374023, 0.126509, 0.090803]`. The edit-mode viewport overlay currently reports 15 vertices, 22 edges, 8 faces, and 16 triangles. | Tool-reported values; the summary did not state coordinate space or unit interpretation. Viewport counts are not an independent audit and may describe the editable half with the modifier active. |
| L1-P2-E05 | The user supplied the eight-step procedure above and marked the part complete. | User-reported; the wording is preserved as intent where video sampling cannot resolve an operation. |

### Review and limits

- **Visual observation:** In Front Orthographic view, the editable shape forms a short central neck that widens into a simple shoulder/upper-torso blockout over the front reference. This supports review of the frontal silhouette only; no side-view geometry was captured for this checkpoint.
- **Optional next-view suggestion (not a mesh finding):** A Right Orthographic view at a later checkpoint would let us discuss neck, chest, and shoulder depth. This checkpoint only shows the front silhouette, so no depth judgment is made here.
- **Unresolved:** “Shaped the cube from the top to make it rounder” is retained as the user's description; the sampled frames do not make that specific operation unambiguous. No error or correction was reported for Part 2.
- **Persistence:** The user has since saved the active file cleanly. The scene contains the earlier `Codex_Neck_Block` in `Codex_Vmodel` and the updated `Body_Cube` in `Human_Vmodel`; this checkpoint review did not change either object or save the file.
- **Checkpoint-review scope:** The read-only review above made no geometry, modifier, selection, mode, visibility, or save-state changes. The separate guided attempt below created a new object.

## Guided attempt 2 — Part 2 approximation

- **Authorization:** On 2026-11-20 the user asked Codex to get as close as possible to Lesson 1 Part 2. The attempt was made in the existing `Codex_Vmodel` collection in the active Lesson 1 Blender scene. This is a guided shared-scene attempt; the target and front reference were available, so it is not an independent replay.
- **Other supplied path:** The user also supplied `C:\Users\carlo\AppData\Local\Temp\DressingUp-Phase6-Part2-20261120.rbxlx`. Only its file metadata was checked. It is a Roblox place file and was not opened or modified for this Blender attempt.
- **Starting state:** The active file path matched `Vtuber_Modeling_Practice.blend`. Before the attempt Blender reported `is_saved: true` and `is_dirty: true`; `Body_Cube` was active in Edit Mode. These user changes were preserved.
- **Reference used:** The current `Body_Cube`, its front-view silhouette, and the prior checkpoint's Blender-reported dimensions and viewport counts were used as guides. This exposes the target and disqualifies the work as blind replay.
- **Created output:** New object `Codex_Body_Cube_P2` with mesh `Codex_Body_Cube_P2_Mesh`, linked to `Codex_Vmodel`. The base mesh is a hand-built five-row half-grid with 15 vertices, 22 edges, and 8 quad faces. It uses an X Mirror modifier with Merge enabled at 0.001 m, Clipping enabled, and viewport and render display enabled. Its reported location is `[0, 0, 0.363472]` and dimensions are `[0.374000, 0.126509, 0.090803]` Blender-reported units. The object is displayed as a wire overlay for comparison.
- **Method limitation:** This reproduces the low-poly frontal neck-to-shoulder blockout and reported base counts, but it was constructed directly as a grid. Codex did not literally replay each reported edit operation (loop cuts, deleting half, top shaping, scaling, extrusion, then vertex alignment). Similar dimensions and counts do not establish matching topology or modeling method.
- **Target preservation:** The creation call left `Body_Cube` active and in Edit Mode with the same selection; it did not edit the target mesh or call a save operation.
- **Visual verification limitation:** Blender's object summary lists `Codex_Body_Cube_P2` in `Codex_Vmodel` as visible. Two subsequent window screenshots still showed the earlier viewport and did not list the new object in the outliner. Screenshot freshness/current display could not be established, so the new object has not been visually verified by Codex.
- **Persistence uncertainty:** After creation, Blender's path summary reported `is_saved: true`, `is_dirty: false`, and file size 94,429 bytes (the pre-attempt size was 94,340 bytes); the window also showed a “Saved” notification. Codex did not issue a save call and cannot attribute the later clean state. The object may have been persisted by another action. No further save or file change was attempted.
- **Outcome:** REJECTED by the user. The user identified incorrect loop cuts and excessive face deletion, and asked for the top and bottom caps to be the only deleted faces. The attempt is retained but hidden for comparison.

## Guided attempt 3 — Part 2 topology correction

- **Authorization:** On 2026-11-20 the user requested a retry and specifically directed Codex to use the current `Body_Cube` as reference. The supplied front and side screenshots were also used. This remains a guided shared-scene attempt, not a blind replay.
- **User correction:** The user reported that the previous loop cuts were incorrect and that faces beyond the top and bottom had been deleted. The requested correction was to retain the cube's lateral faces, remove only the top and bottom caps, and form a more cylindrical neck before shaping the shoulders.
- **Starting state:** The active file path remained `Vtuber_Modeling_Practice.blend`. Before this retry Blender reported `is_saved: true`, `is_dirty: true`, and file size 94,429 bytes. `Body_Cube` was available as the reference; the scene was in Object Mode. Reference-image empties were hidden in the user's current scene and were not changed.
- **Created output:** `Codex_Body_Cube_P2_Retry` with mesh `Codex_Body_Cube_P2_Retry_Mesh`, linked to `Codex_Vmodel`. The base mesh has 30 vertices, 49 edges, and 20 quad faces. It has six height rings and five points around the positive-X half of an elliptical section; X Mirror produces an eight-sided cross-section. The top and bottom caps are absent, while the lateral panels are retained. Mirror X is enabled with Merge at 0.001 m and Clipping on; viewport and render display are enabled.
- **Method limitation:** The corrected result was built directly from explicit rings rather than by literally applying Blender Loop Cut and Delete operators to a cube. It matches the requested resulting side-wall topology, but does not demonstrate the exact edit-operation sequence.
- **Fit to reference:** The object uses location `[0, 0, 0.363472]` and reports dimensions `[0.374000, 0.126509, 0.090803]`, matching the current `Body_Cube` summary. This is a guided fit using the visible target and prior measured summary, not an independent result.
- **Presentation:** The rejected `Codex_Body_Cube_P2` is hidden in the viewport but retained in `Codex_Vmodel`. The retry is selected in Object Mode for review. `Body_Cube` and its geometry were not modified. The front and side reference empties remain in their pre-attempt hidden state.
- **Visual verification:** A post-creation screenshot shows the selected retry as a wire overlay and the retained `Body_Cube` in the scene. The view is User Perspective; the supplied front/side screenshots provide orthographic comparison. The Blender object summary and screenshot identify the same retry object.
- **Persistence:** Codex issued no save call. Blender reported `is_dirty: true` after the retry and the file size remained 94,429 bytes. The retry remains an unsaved live-scene change unless the user saves it.
- **Outcome:** REJECTED by the user's follow-up: the faces were not visible, the lower vertices looked unnecessary, and front/side height and shape were misaligned. The top view was accepted as adequate.

## Guided attempt 4 — three-ring faced refinement

- **Authorization:** The user requested another refinement and said the top view was acceptable. Work was limited to the Codex attempt; `Body_Cube` remained the read-only reference.
- **Read-only reference measurement:** In Object Mode, `Body_Cube` (`MESH`, data `Cube`) has raw counts of 15 vertices, 22 edges, 32 loops, and 8 polygons. Its X Mirror evaluates to 24 vertices, 40 edges, 64 loops, and 16 polygons. A read-only Blender Python query measured raw world bounds X `[0, 0.187012]`, Y `[-0.063022, 0.063487]`, Z `[0.293634, 0.384436]`; mirrored world X bounds are `[-0.187012, 0.187012]`. The raw vertices form three Z levels, each with five vertices: `0.293634`, `0.342508`, and `0.384436`. The query used `matrix_world @ vertex.co`; evaluated counts and bounds used `evaluated_get(depsgraph).to_mesh()` and `to_mesh_clear()` in a `finally` block. Scene unit system was METRIC; values are reported in Blender world coordinates without further unit conversion.
- **Created output:** `Codex_Body_Cube_P2_Retry_3Ring` with mesh `Codex_Body_Cube_P2_Retry_Mesh` in `Codex_Vmodel`. It has 15 vertices, 22 edges, 32 loops, and 8 quad faces across three height rings; X Mirror supplies the other half. The top and bottom caps are absent, with side panels retained. The top-view footprint from the preceding retry was preserved as requested; the three Z levels were aligned to the measured `Body_Cube` levels. The object reports location `[0, 0, 0.363472]` and dimensions `[0.374000, 0.126509, 0.090802]`. Mirror X, Merge at 0.001 m, Clipping, viewport, and render are enabled. Viewport display is Solid with wire edges shown, so faces are visible.
- **Preserved attempts:** The six-ring retry was renamed `Codex_Body_Cube_P2_Retry_6Ring` and hidden, not deleted. Earlier failed attempts remain hidden in `Codex_Vmodel`.
- **Target preservation and visual check:** `Body_Cube` was not modified. A current User Perspective screenshot shows the selected three-ring mesh with filled faces and edge overlay; the supplied front/side views guided the height adjustment. No new orthographic capture was made.
- **Persistence:** Codex did not issue a save call. The live scene contains the new object, but Blender reported `is_dirty: false` and the on-disk file size remained 96,155 bytes. The save state of this script-created change is therefore unconfirmed; no save was attempted.
- **User review:** On 2026-11-20 the user said, “Good job overall, look so much better,” and asked to stop for the moment. No further scene change was requested.
- **Outcome:** Accepted by the user as an improved guided result. Replay remains UNRESOLVED under the independent-replay criteria; no generalization is claimed.
