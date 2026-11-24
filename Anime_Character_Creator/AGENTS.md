# Anime Humanoid Creator (AHC) — Agent Guidance

## Project

AHC is an independent Blender character-creation add-on project for semi-realistic anime humanoids. Blender 5.3 is the target version; verify the actual runtime for each task rather than assuming it is installed. The long-term goal is a topology that can support feminine, masculine, and androgynous characters. Treat that goal as a design objective, not proof that a suitable master mesh exists. No candidate or master topology is approved by this guidance.

## Project boundary

- This directory is the AHC project root. It is nested inside the broader `S&Box_Development` repository. Keep AHC work inside this directory and preserve the parent repository and sibling projects.
- `.agents/skills/` under this directory contains AHC-local skills. The parent repository currently ignores `.agents/`; do not change parent Git ignore rules without separate approval. Verify skill discovery in a fresh Codex session when needed.
- Inspect only files and assets authorized by the current task. Do not open or inspect a Blender file during setup. A later request may authorize read-only inspection of specifically named assets; it does not authorize saving or changing them.
- Changes to source meshes, topology, project direction, dependencies, settings, or add-on behavior require explicit authorization for that work.

## Working stages and approval

Keep investigation, experiment, implementation, and approval distinct. Read-only investigation may inspect only authorized assets and may write a report only where the task authorizes it. A proposed experiment is not approved work. Explicit approval is limited to its stated files and actions.

Record skill or framework proposals before changing them. Use an existing AHC decision process; the one-time `Documentation/Decisions/Setup_001_Proposal.md` bootstrap applies only to Setup 001. A future proposal should state scope and exact files, rationale, expected benefit, negative effects, validation, rollback, and explicit approval. Do not create a second history ledger or edit parent repository decision records.

## Skill routing

- Use `ahc-blender-mesh-audit` for authorized, read-only structural measurements and datablock inventories.
- Use `ahc-humanoid-topology-review` for authorized visual anatomy, stylization, edge-flow, and morph-potential discussion; use audit findings as separate evidence when relevant.
- Use `ahc-evidence-review` to check material findings and recommendations before publication.
- Use `ahc-learning-and-governance` to check approval boundaries, provenance, or recording of an approved decision.

Use one primary skill for the request and hand off only when the next skill’s work is needed. A handoff never grants additional inspection or mutation authority. Do not use a skill merely because the task mentions Blender or a character mesh.

## Evidence and reporting

Separate measured facts, direct visual observations, inferences or hypotheses, externally sourced claims, and unverified claims. Preserve exact object and datablock names, methods, units or coordinate space where relevant, evidence references, confidence with justification, limitations, and contradictory evidence. Never infer mesh quality from vertex count alone, claim a morph works without an authorized deformation experiment, or rank candidates without agreed criteria.

For material findings, use the compact record defined in `ahc-evidence-review/SKILL.md`. Keep the main report concise and reference Finding IDs rather than duplicating records. Distinguish proposed verification experiments from approved experiments.

## Setup 001 limit

Setup 001 creates the four AHC skills, this local guidance, and its proposal record only. It does not authorize opening `Master_Mesh_Evaluator.blend` or its backup, evaluating candidates, choosing or creating a master mesh, modifying Blender assets, or implementing the add-on. Report unavailable runtime or discovery checks as unverified; do not install or configure tools to make them pass.
