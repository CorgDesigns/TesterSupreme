# LPHC — Pass 1 / Reference Research 001
## Low-Poly Character Style and Modeling Reference Investigation

**Milestone:** P1-00-R001  
**Project:** Low-Poly Humanoid Creator (LPHC)  
**Parent project:** Anime Character Creator (AHC)  
**Status:** Research only — no implementation authorized

---

## 1. Objective

Conduct a structured investigation of existing low-poly 3D humanoid character designs to help us select a practical visual direction for our first original character.

We are developing a smaller, independent character-creation project to learn the complete character-production pipeline before applying those lessons to our more advanced Anime Humanoid Creator.

Our intention is to:

1. Research existing low-poly humanoid and anime-inspired character designs.
2. Identify styles suitable for a beginner-to-intermediate Blender 5.3 modeling apprenticeship.
3. Examine available visual and technical evidence.
4. Identify designs that can support a complete, simple character-production workflow.
5. Recommend three promising original-design directions.
6. Prepare a detailed specification for creating our own matching character reference images.

**Do not create the character, generate reference artwork, or begin Blender work during this investigation.**

We will review the findings together before making design decisions.

---

## 2. Project instructions and boundaries

Locate the existing AHC project directory and its child folder:

`Anime_Character_Creator/LPHC Creator/`

Do not create another LPHC folder.

Before beginning:

- Read applicable parent and project-local `AGENTS.md` instructions.
- Read existing LPHC planning documents, especially its README, roadmap, Pass 1 reference brief, and apprenticeship workflow.
- Review relevant documentation and evidence-review skills when applicable.
- Confirm that LPHC Setup 001 was completed.

If the project structure or required instructions are missing, report the missing information and stop. Do not reconstruct project files from memory.

**Authorized write:**

`LPHC Creator/Pass_01/Reference_Research_001.md`

This must be a new report. If it already exists, stop and report the conflict rather than overwriting it.

All other project files are read-only during this milestone, including the source register.

Do not modify AHC documents, existing Blender assets, `.agents` skills, external sibling projects, or repository configuration.

Do not install software, stage or commit Git changes, or change Blender settings.

---

## 3. Existing project context

### Anime Humanoid Creator

AHC is our long-term project for developing an original, morphable, semi-realistic anime humanoid.

Its master mesh is intended to support multiple body proportions, gender presentations, and future fantasy variations.

That project requires more advanced topology, deformation, rigging, and customization systems.

LPHC exists to help us learn those processes with much simpler character geometry.

Lessons may eventually be reviewed for adoption into AHC, but findings from LPHC must not automatically change AHC requirements.

### Low-Poly Humanoid Creator

LPHC has two primary learning passes.

**Pass 1 — Complete non-customizable character**

We manually build an original character from beginning to end, including modeling, textures, clothing, rigging, expressions, animation, rendering, and Unity import.

There are no body customization sliders during this pass.

Simple facial expressions may use texture changes, separate facial geometry, bones, or shape keys if appropriate.

**Pass 2 — Controlled customization**

After completing and validating Pass 1, we create a separate development version with a few body sliders.

We then investigate how those changes affect clothing, textures, rigging, expressions, animation, and Unity integration.

Pass 2 is not authorized during this investigation.

### Apprenticeship

We are studying 3D character creation through Rainhet Chaneru's tutorials and manually learning Blender modeling techniques.

Codex will eventually document our modeling process and attempt to reconstruct completed milestones from clean starting files.

This research should help us choose an achievable design for that apprenticeship.

Do not copy a tutorial creator's distinctive character design.

---

## 4. Character 001 — Initial requirements

Our first character should be:

- An original, visibly adult, androgynous humanoid.
- Anime-inspired, but considerably simpler than our advanced AHC targets.
- Low-poly enough to make the entire production process manageable.
- Suitable for learning intentional topology and basic deformation.
- Capable of supporting future clothing and limited customization.

### Expected complete character

| Component | Initial target |
|---|---|
| Body | One original androgynous humanoid |
| Face | Simplified anime-inspired proportions |
| Hands | Five digits per hand, including thumbs |
| Feet | Simplified but usable for basic animation |
| Hair | One simple hairstyle |
| Outfit | One shirt, pants, and shoes |
| Materials | Simple colors or small texture maps |
| UVs | Basic UV unwrap and consistent texturing |
| Rigging | One functional humanoid skeleton |
| Expressions | Neutral, happy, sad, and blinking |
| Animation | One simple looping idle animation |
| Rendering | One finished presentation render |
| Unity | Successful import and basic animation test |
| Body morphs | None in Pass 1 |

These are eventual production requirements, not tasks to implement now.

A later Character 002 may introduce an elf or another simple fantasy humanoid to test whether the workflow is reusable.

Do not design Character 002 yet.

---

## 5. Research existing low-poly character styles

Investigate approximately 8–12 credible examples, provided enough suitable sources exist.

Focus on:

1. Simple geometric low-poly humanoids.
2. Smooth-shaded, low-complexity stylized humanoids.
3. Anime-inspired low-poly humanoids.
4. Simple anime VTuber-style 3D characters.
5. Androgynous humanoids and optionally simple fantasy humanoids.

Avoid evaluating fundamentally different character types as equivalent. A model with highly realistic anatomy or complicated materials should not receive a favorable beginner score merely because its triangle count is modest.

Classify each candidate as:

- **Visual-style reference:** Useful for appearance, proportions, design, or aesthetic direction.
- **Technical/modeling reference:** Useful for understanding geometry, topology, modeling approach, or construction.
- **Both:** Provides meaningful evidence for appearance and technical structure.

Prefer sources where the actual 3D character can be inspected.

Potential sources include creator portfolios, original modeling showcases, public model viewers, and educational modeling demonstrations.

Do not reuse the previous AHC third-party candidate meshes as default source material.

External models may be researched through authorized public information, but must not be downloaded or imported.

---

## 6. Evidence requirements

For every candidate, explicitly distinguish:

**Observed:** Information directly visible in a successfully inspected image or model viewer.

**Verified:** Technical information supported by documentation, metadata, or another credible source.

**Inferred:** Reasoned possibilities not directly confirmed.

**Unknown:** Information for which the available evidence is insufficient.

Do not claim to have inspected a character visually if only text or search snippets were available.

Never invent polygon counts, rig structures, vertex layouts, expressions, blend shapes, or deformation quality.

A rendered character is not proof of well-constructed topology.

Do not make technical claims about how a mesh deforms without suitable evidence.

If source images or model viewers cannot be accessed, record that limitation.

---

## 7. Candidate documentation

For each suitable candidate, record:

### A. Source identification

- Candidate ID.
- Character or model name.
- Creator.
- Original source URL.
- Direct image, gallery, or model-viewer URL where available.
- Date accessed.
- Evidence actually inspected.
- License information and verification status.
- Any source or reuse restrictions.

### B. Visual characteristics

- Overall character proportions.
- Head-to-body proportions, if reasonably observable.
- Androgynous presentation suitability.
- Facial design and eye complexity.
- Hair construction.
- Hand and foot detail.
- Clothing complexity.
- Surface style: faceted, smooth-shaded, anime-stylized, or other.
- Availability of multiple angles.

### C. Technical characteristics

Evaluate only where supported by evidence:

- Apparent mesh complexity.
- Available polygon information.
- Edge-flow and topology observations.
- Potential joint-deformation considerations.
- Expected rigging difficulty.
- Facial expression potential.
- Clothing construction difficulty.
- Future customization considerations.
- Potential usefulness for Unity and VTuber workflows.

Record uncertainty clearly.

### D. Practical lessons

Explain:

- What makes the design useful for our first apprenticeship.
- Which techniques or general characteristics we could learn from it.
- Which aspects are unnecessarily complicated.
- What information is still missing.
- Whether it merits inclusion in the final shortlist.

---

## 8. Compare the candidates

Use a consistent 1–5 assessment scale:

- **1:** Poor fit for our initial goals.
- **2:** Significant challenges or limited suitability.
- **3:** Reasonably suitable with manageable compromises.
- **4:** Strong candidate with limited concerns.
- **5:** Excellent match for the relevant requirement.

Use **Unknown** when supporting information is insufficient.

Evaluate:

1. Modeling accessibility.
2. Androgynous character-design suitability.
3. Facial simplicity and expression potential.
4. Rigging and animation learning value.
5. Clothing-development suitability.
6. Potential for later limited body morphs.
7. Availability and quality of useful visual references.
8. Overall practicality for a complete A-to-Z apprenticeship.

Do not turn missing technical information into favorable scores.

Avoid an overly precise combined score when important evidence is missing.

Explain the reasoning behind each recommendation.

---

## 9. Shortlist candidates and define original design directions

Identify the strongest three to five research candidates and distinguish their purposes.

The shortlist should ideally contain:

- A very simple baseline for learning.
- A preferred anime-inspired low-poly design direction.
- A slightly more advanced direction appropriate for later progression.

For each shortlisted candidate, explain why it was chosen, what role it would serve, and which observations are supported by evidence.

Synthesize three provisional, original Character 001 design directions from broad, transferable lessons in the research. Do not reproduce or combine distinctive features from source characters. For each direction, describe its silhouette and approximate proportions, modeling complexity, facial and hair simplicity, clothing complexity, and why it is practical for the apprenticeship. Make clear which observations informed it and which details are new design proposals.

If evidence does not support three meaningfully distinct directions, explain the shortfall rather than inventing certainty.

Compare the three original directions, then make one provisional recommendation for Character 001's appearance and complexity. The recommendation is not approval to model or generate artwork.

## 10. Future original reference-image preparation

Reference-image generation is a later, separately reviewed and explicitly approved milestone. During Research 001, prepare a concrete image-generation specification only. Do not generate images or modify the existing character sheet.

The existing multi-view concept at LPHC Creator/Androgynous_Character_Sheets/LPHC Character 001 Turnaround Sheet.png may inform the preferred appearance if the learner selects it. Treat it as a design presentation sheet, not a Blender alignment sheet, topology specification, or formal design approval. Do not overwrite it.

The future specification should describe:

- Character silhouette and approximate proportions.
- Head and facial proportions.
- Shoulder, waist, hip, arm, and leg characteristics.
- General hand and foot design.
- One simple hairstyle and one outfit.
- Suggested color palette and shading style.
- The recommended neutral modeling pose and why it suits this apprenticeship.
- How the same approved character and design details remain consistent across views.

### Dedicated Blender front-and-side alignment reference

Specify a separate, uncluttered modeling reference for Blender. It must be distinct from any richer turnaround or presentation sheet and must show only:

1. One full-body, straight-on front orthographic view.
2. One full-body, exact 90-degree side-profile orthographic view of the same character.

Requirements for this two-view image:

- Use a neutral A-pose, with the arms angled slightly down from horizontal and separated from the torso enough to show the body silhouette.
- Keep the character, pose, expression, hairstyle, outfit, shoes, and proportions consistent in both views.
- Match overall height, image scale, ground line, and framing; show the complete head, hands, and feet.
- Keep the face, torso, waist, hips, elbows, knees, ankles, hands, and shoes readable. Avoid bulky folds, hair, or accessories that conceal important silhouette landmarks.
- Use a plain background and clear flat 2D illustration. Do not use perspective, dramatic lighting, a 3D render, or a viewport capture.
- Include no three-quarter or back view, face inset, palette, outfit breakdown, callouts, decorative panels, props, or text on this alignment sheet.
- Prepare one wide PNG containing the two views side by side. Also plan to provide undistorted front-only and side-only PNG crops for placing on separate Blender reference planes.

Three-quarter and back views may remain useful on a separate design presentation sheet, but they must not be added to the Blender front-and-side alignment image.

### Validation checklist for the later image-generation milestone

Check that:

- Both views depict the same selected original character and outfit.
- Overall height, head size, shoulder line, waist, hips, knees, ankles, and ground line align.
- The side view is a true profile rather than a three-quarter view.
- Hands, feet, limbs, and facial landmarks are visible and consistent.
- The pose and camera do not hide or distort important modeling landmarks.
- The paired image contains only the two requested views; the separate crops preserve the same proportions without stretching or warping.

Image generation and any correction passes remain separate from this research task and require their own explicit authorization.

## 11. Intellectual property and provenance

We will create an original character.

Third-party designs are research material, not assets to reproduce.

Do not:

- Download or copy an existing character mesh.
- Trace or replicate an existing character design.
- Reproduce distinctive franchise characters.
- Assume publicly available assets are commercially reusable.
- Treat a license as verified without supporting evidence.

Separate permission to view material for research from permission to copy, redistribute, modify, or commercially use an asset.

Where terms are unclear, record them as unresolved.

The eventual modeling references should be original designs, not direct copies of shortlisted characters.

---

## 12. Report structure

Create:

LPHC Creator/Pass_01/Reference_Research_001.md

Use these sections:

1. Research objective and project scope.
2. Instructions and project preflight.
3. Research methodology and evidence limitations.
4. Low-poly style categories.
5. Candidate source register within the report.
6. Detailed candidate assessments.
7. Comparison matrix.
8. Shortlisted candidates and three provisional original design directions.
9. Provisional Character 001 recommendation.
10. Future original reference-image generation brief, including the separate front-and-side Blender alignment image.
11. Validation checklist for the later image-generation milestone.
12. Unresolved questions and technical uncertainties.
13. Future learning opportunities for AHC.
14. Research conclusions and next checkpoint.
15. File-change and preservation report.

Keep source URLs and evidence references directly accessible.

Do not modify the existing LPHC source register during this research.

## 13. Acceptance criteria

Research 001 is complete only when:

- Applicable project instructions were reviewed.
- Genuine external examples were researched to the extent available.
- Inspected visual evidence is distinguished from assumptions.
- Candidate sources and restrictions are documented.
- Low-poly modeling approaches have been compared.
- The shortlist and any original design directions are supported by explicit reasoning; evidence shortfalls are reported honestly.
- An original Character 001 design direction is provisionally recommended.
- A practical future image-generation brief is prepared, distinguishing the existing design sheet from the separate front-and-side Blender alignment image.
- The image-validation checklist is included; no image has been generated as part of Research 001.
- No Blender files or existing AHC assets were modified.

Report incomplete requirements and blockers explicitly rather than claiming a complete investigation.

## 14. Stop condition

After completing the research report:

- Do not open or modify Blender scenes.
- Do not use Blender MCP.
- Do not generate or edit character reference images.
- Do not create character meshes.
- Do not start Pass 2.
- Do not initiate Unity implementation.
- Do not alter AHC documentation or master-mesh work.

Provide the report location, findings summary, unresolved questions, and preservation status.

Stop and await user and ChatGPT review. The next milestone is reviewing the evidence and selecting a provisional Character 001 design direction. Generating the separate front-and-side Blender alignment image is a later task and requires explicit approval after that review.
