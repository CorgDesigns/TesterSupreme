# Lesson 4K - Milestone 4 Acceptance

## Record

- Lesson: `4K - Milestone 4 Acceptance`
- Status: `ACCEPTED WITH DOCUMENTED LIMITATIONS`
- Date captured: 2026-11-17
- Project: `dress_to_impress`
- Scope: Current single-player learning prototype
- Scene: `Assets/scenes/basic_example.scene`
- Source revision: `working-tree`
- Evidence basis: Acceptance inventory, current project documentation, static source/scene review, and the developer's latest cleanup confirmation
- Related issue IDs: `none`

## Acceptance decision

Milestone 4 is accepted with documented limitations for the current single-player prototype scope. The decision accepts the reported clothing workflow and its recorded lesson evidence without claiming independent runtime replay, production readiness, multiplayer support, or complete reliability coverage.

Milestone 4 produces the following prototype increment:

- Clothing can be equipped and replaced through the existing stand interaction flow.
- Compatible clothing is preserved and duplicate entries are prevented in the tested flows.
- The three configured stands have documented regression results.
- The tested jeans stand can remove its assigned clothing and reset to a configured three-item baseline.

The learning/workflow increment is the documented Dresser ownership, clothing-reference, trigger, regression, reliability, and evidence-capture record across Lessons 4F-4J.

## Evidence boundary

Earlier runtime outcomes are `DEVELOPER_CONFIRMED` reports. Codex inspected the records and current source/scene configuration but did not independently replay those outcomes during the acceptance inventory. Static inspection is not runtime proof.

The acceptance is limited to the behavior and evidence listed below. It does not establish production readiness, multiplayer support, automated regression coverage, or complete failure recovery.

## Accepted core behavior

| Acceptance item | Evidence | Status |
|---|---|---|
| Clothing equip and replacement | Lessons 4F and 4G developer-reported Play-mode results | `DEVELOPER_CONFIRMED` |
| Compatible clothing preservation | Lessons 4F and 4G reported results | `DEVELOPER_CONFIRMED` |
| Duplicate prevention | Lessons 4F, 4G, and 4I reported results | `DEVELOPER_CONFIRMED` |
| Three-stand regression flow | Lesson 4G reported sequential checks | `DEVELOPER_CONFIRMED` |
| Tested jeans removal | Lesson 4H reported removal and preservation checks | `DEVELOPER_CONFIRMED` |
| Configured three-item baseline reset | Lesson 4I reported reset and repeat-reset checks | `DEVELOPER_CONFIRMED` |
| Conflicting action-mode rejection | Lesson 4J warning evidence | `DEVELOPER_CONFIRMED` |
| Empty-baseline rejection | Lesson 4J warning evidence | `DEVELOPER_CONFIRMED` |
| Missing stand-clothing rejection | Lessons 4G and 4J warning evidence | `DEVELOPER_CONFIRMED` |

## Saved scene cleanup

The developer most recently confirmed that the jeans stand cleanup is saved:

- `RemoveInsteadOfEquip`: off
- `ResetToBaseline`: on
- The unsaved-change asterisk is gone

This cleanup state is recorded as `DEVELOPER_CONFIRMED`. Codex did not change the scene or independently replay the save operation. The current configuration is intentionally accepted as part of this single-player prototype decision.

## Documented limitations and open items

| Limitation or open item | Evidence status | Interpretation |
|---|---|---|
| Earlier lesson runtime outcomes | `DEVELOPER_CONFIRMED` | Reported by the developer; not independently replayed by Codex |
| `Local User` Dresser source test | `BLOCKED` | The test could not be completed; it is neither a pass nor a failure |
| All-invalid baseline test | `UNVERIFIED` | The Inspector reference state was ambiguous; no guard result is claimed |
| Missing-player runtime branch | `NOT_RUN` | Source guards exist, but runtime behavior was not tested |
| Missing-Dresser runtime branch | `NOT_RUN` | Source guards exist, but runtime behavior was not tested |
| `Dresser.Apply()` failure recovery | `NOT_RUN` | No safe runtime failure injection was performed |
| Apply failure behavior | `TOOL_OBSERVED` | Source changes the Dresser list before `Apply()`, catches/logs an exception, and clears `_isApplying`; it does not restore the old list. This is a source-observed limitation, not a runtime-tested failure |
| Interop error | `HISTORICAL` / `UNVERIFIED` cause | `Interop No value provided for parameter 'clothing' and it has no default value.` remains unresolved; no cause is assigned |
| Lesson 4I canonical record | `TOOL_OBSERVED` | No standalone Lesson 4I file exists; its detailed record remains in `engineering-learning-log.md` |

## Scope exclusions

This acceptance does not cover:

- Production readiness or release readiness.
- Multiplayer support or network architecture.
- Automated regression tests.
- Overlapping stand zones or multiple simultaneous players.
- Appearance-property reset such as skin tint, height, age, or eyes.
- A guaranteed rollback after a failed `Dresser.Apply()`.
- Resolution of the recurring Interop error.

## Lessons learned

- Acceptance can be granted for a bounded prototype scope while blocked, unverified, and untested paths remain explicitly recorded.
- Developer-reported runtime evidence must remain distinct from static source inspection.
- A caught `Apply()` exception does not by itself prove that the player's previous outfit was restored.
- Scene cleanup state should be confirmed before closeout; the saved jeans-stand reset mode is part of the accepted prototype configuration.

## Milestone transition

Milestone 4 is accepted with documented limitations. The next planned area is Milestone 5 - Basic Wardrobe UI, which remains `PROPOSED`; no specific Lesson 5A contract has been established in the repository yet.

## References

- [Current learning checkpoint](learning/CURRENT.md)
- [Lesson 4J - Single-Player Clothing Reliability](lesson-04j-single-player-clothing-reliability.md)
- [Lesson 4I interim record](engineering-learning-log.md)
- [Lesson 4H - Remove Clothing](lesson-04h-remove-clothing.md)
- [Lesson 4G - Clothing-Stand Regression Checks](lesson-04g-regression-checks.md)
- [Lesson 4F - Same-Category Clothing Replacement](lesson-04f-clothing-replacement.md)
- [Product vision and roadmap](product-vision-roadmap.md)
