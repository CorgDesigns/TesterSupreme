# AHC — Investigation 002: Manual Visual Findings

**Status:** Preserved manual findings; documentation only. No geometry changes or Blender-file operations are authorized by this record.  
**Date:** 2026-11-19  
**Candidate identity as reported:** Candidate B, object and mesh datablock Retopo_-_Base, collection Female_Base_Meshes_B, in Master_Mesh_Evaluator_Testing.blend.  
**Protected source:** Master_Mesh_Evaluator.blend (original).  
**Approval state:** No master topology or model approved. Retopo_-_Base remains a provisional structural lead.

## Evidence provenance and access

The three finding records below are preserved from the user-supplied Downloads supplement. The supplement states that its findings came from manual screenshots supplied by the user and reviewed in conversation, not from Blender MCP screenshot endpoints. It also states that the screenshots do not prove deformation, shape-key compatibility, exact edge connectivity, skinning quality, or legal asset provenance.

Evidence availability during this documentation pass:

- **I002-M-E01 / M001:** The supplement references a normalized full-body image, but that actual image was not available as a conversation attachment for this pass. M001 is retained as a provided manual-review note and is **not independently reverified here**.
- **I002-M-E02 and E03 / M002:** Front-view screenshots were available in the conversation as Screenshot 2026-11-19 135014.png and Screenshot 2026-11-19 135050.png. Their visible front views were reviewed. Matching these attachments to the supplement's E02/E03 labels is based on view and description, not file hashes.
- **I002-M-E04 and E05 / M003:** Right-side screenshots were available in the conversation as Screenshot 2026-11-19 135527.png and Screenshot 2026-11-19 135539.png. Their visible side views were reviewed. Matching these attachments to the supplement's E04/E05 labels is based on view and description, not file hashes.
- Shading variants from the same direction are not independent viewing angles. No live Blender scene or mesh datablock was inspected for this documentation task.

The user-reported Origin to Geometry, centering, and apply-transforms process applies to the testing copy only. Its reported transforms and approximate dimensions are not attributed to the untouched original. Screenshot-displayed counts remain screenshot observations, not new measurements.

---

---

## AHC-I002-M001 — Full-body baseline and normalization context

- **Candidate / object:** Candidate B, `Retopo_-_Base` in `Master_Mesh_Evaluator_Testing.blend`.
- **Region:** Whole body and pose; no detailed joint-topology claims.
- **Evidence:** I002-M-E01.
- **Method:** Manual inspection of an isolated, selected, front-orthographic, full-body Blender screenshot. Displayed transform and mesh statistics recorded from the UI.
- **Directly observed:** One visible humanoid figure standing upright with arms extended roughly horizontally; narrower waist, broader hip/thigh silhouette, and distinct head, neck, limbs, hands and feet. The wireframe is visible but too small to resolve critical face and joint edge loops. Transform fields display zero location/rotation and unit scale in the testing copy. The viewport statistics display 2,939 vertices / 5,879 edges / 2,942 faces, consistent with the prior audit.
- **Interpretation:** Sufficient as a baseline presentation for later region-specific inspection. The full-body image cannot establish that the geometry is suitable for masculine, feminine, or androgynous morphs, or that the model has good joints.
- **Morph/deformation relevance:** Shoulder-width, rib-cage, pelvis and limb transformations will require region-specific close-up topology inspection and later controlled deformation tests.
- **Confidence:** High for visible pose/UI fields and broad silhouette; low for any inference about topology quality from this scale.
- **Limitations:** Orthographic front view only; visible edge crowding at this zoom; model is a normalized testing copy, not the untouched original; no visual side/back body assessment.
- **Disposition:** **Baseline evidence only.** Candidate B remains provisional. No permission to modify geometry.
- **Next evidence:** Front/side/back close-ups of shoulders, chest, pelvis, elbows, knees, hands, and feet; compare under consistent views and transforms.

## AHC-I002-M002 — Front head / facial topology

- **Candidate / object:** Candidate B, `Retopo_-_Base` in testing copy.
- **Region:** Front of skull, forehead, eyes, nose, mouth, chin, jaw, neck connection.
- **Evidence:** I002-M-E02 and I002-M-E03.
- **Method:** Manual front-orthographic Edit Mode inspection with vertices and edges visible; nothing selected (UI shows 0 of 2,939 vertices, 0 of 5,879 edges, and 0 of 2,942 faces selected).
- **Directly observed:** Rounded/oval head narrowing toward the chin and upper neck. On the visible front surface, relatively regular vertical and horizontal strips cross the area where eyes, eyebrows, nose and mouth would be modeled. No recognizable eyelid rings, eye openings, nostril definition, separate lip loops, or mouth opening are visible. The central front strip runs through the face rather than around distinct facial landmarks. The visible view appears approximately bilateral in broad layout, but symmetry was not quantitatively checked.
- **Interpretation:** The front head is best treated as a simplified featureless **head volume/blockout**, not as ready-to-use expressive anime facial topology. Building large eyes, expressive eyelids, mouth opening and face morphs will likely require substantial planned facial retopology, rather than only stretching the current front grid.
- **Morph/deformation relevance:** An eye-size slider, blink shapes, mouth open/smile shapes, and mixed masculine/feminine facial proportions would require anatomical loops and carefully managed pole placement that are not demonstrated by the current face.
- **Confidence:** High that recognizable facial features and their surrounding loops are absent **in this visible front view**; medium that major reconstruction is required for the intended expressive system; low for any conclusion about the uninspected back of the head, hidden geometry, exact edge connectivity, or final deformation quality.
- **Limitations:** Front view only for this record; no actual shape-key experiment; no precise count of loops around potential future facial regions; not proof that a blank face is defective for its original purpose.
- **Disposition:** **Do not approve existing frontal facial topology for AHC.** Keep model as potential body starting volume, pending body and other candidate comparisons.
- **Next evidence:** Right-side head view (M003), three-quarter view if needed, and comparative views of candidate A and C heads. Later separately authorized test of a disposable face-topology rebuild.

## AHC-I002-M003 — Right-side head / jaw-to-neck topology

- **Candidate / object:** Candidate B, `Retopo_-_Base` in testing copy.
- **Region:** Skull profile, forehead, facial plane, nose/mouth regions, jaw/chin and head-to-neck transition.
- **Evidence:** I002-M-E04 and I002-M-E05.
- **Method:** Manual Right Orthographic Edit Mode inspection of visible vertex/edge layout.
- **Directly observed:** Rounded cranial profile with a relatively smooth, flattened/sloping forward facial outline; no discernible protruding nose, external ear, lip shape, or mouth opening in the shown side surface. The lower face tapers and rounds into the chin. Several diagonally oriented edges and apparent changes in edge direction occur around the lower side of the head and the jaw/neck junction, contrasting with the more regular upper-head grid. The head and neck are visually adjacent, but the view alone cannot establish all relevant face/edge connectivity.
- **Interpretation:** This side view reinforces the characterization of the head as an undetailed volume. The more concentrated/redirected topology around the jaw-to-neck region deserves close scrutiny if the region is retained, because changes to neck length, jaw width and chin form may stress that transition. It is **not** established that a pole or loop arrangement is defective; exact vertex valences and deformation behavior have not been measured here.
- **Morph/deformation relevance:** Future brow, nose bridge, cheek, mouth, chin, jawline, ear and neck morphs require a more deliberate anatomical structure. A later elf-ear feature is not meaningfully supported or ruled out by this view alone; there is no recognizable ear form to evaluate.
- **Confidence:** High for absence of discernible side-profile facial features in these images; medium for the qualitative identification of irregular/reoriented jaw-to-neck edge flow; low for severity, exact connectivity, and actual morph impact.
- **Limitations:** Single right orthographic direction shown twice with different shading; no three-quarter or back view; no vertex-index/valence inspection; no actual deformation test.
- **Disposition:** **Keep head reconstruction as a likely requirement, not a performed or approved operation.** Do not reject the whole body candidate on head anatomy alone.
- **Next evidence:** Shoulder/chest/neck close-up, three-quarter profile if useful, future region-specific mesh-data inspection and controlled deformation only upon separate authorization.

---

---

## Approval boundary

These findings authorize recording and scrutiny of evidence only. They do not authorize edits, shape keys, transformations, retopology, file saves, changes to the original reports, or final master-mesh selection. The testing copy and original evaluator are distinct evidence sources and must not be conflated.


