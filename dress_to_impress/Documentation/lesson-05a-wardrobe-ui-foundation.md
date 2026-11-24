# Lesson 5A - Wardrobe UI Foundation

## Record

- Lesson: `5A - Wardrobe UI Foundation`
- Status: `COMPLETE - DEVELOPER-CONFIRMED`
- Date captured: 2026-11-19
- Project: `dress_to_impress`
- Milestone: `5 - Basic Wardrobe UI` (`PROPOSED`)
- Scene: `Assets/scenes/basic_example.scene`
- Source revision: `working-tree`
- Evidence basis: Developer-reported Inspector, compile, Play-mode, and save results, cross-checked against current source and scene serialization
- Related issue IDs: `none`

## Lesson goal

Establish one independent screen-space wardrobe panel without changing the existing clothing stands, prompt UI, or clothing application path.

This lesson is the foundation for later wardrobe UI work. It proves that a Razor component can be authored, styled, attached to a screen-space `ScreenPanel`, and displayed beside the existing clothing prompt. It does not create a clothing catalog or a second clothing system.

## Prerequisites and verified project facts

- Milestone 4 is accepted with documented limitations for the single-player learning prototype.
- The existing clothing behavior remains in `Code/ClothingPromptTrigger.cs`.
- The existing prompt remains in `Code/ClothingPromptUI.razor` and is driven by the clothing-zone trigger.
- The working scene is `Assets/scenes/basic_example.scene`.
- The project uses the Razor SDK and existing `PanelComponent`/`ScreenPanel` conventions.
- Milestone 5 remains `PROPOSED` in the roadmap.
- Lesson 5B is proposed as `Display Clothing Options`; no catalog or equip behavior was added in Lesson 5A.

## Files and components inspected

### Wardrobe markup

`Code/UI_Code_Milestone_5/WardrobeUI.razor`

```razor
@using Sandbox;
@using Sandbox.UI;
@inherits PanelComponent
@namespace Sandbox

<root>
    <div class="wardrobe-panel">
        <div class="wardrobe-title">Wardrobe</div>
        <div class="wardrobe-status">Wardrobe screen is connected.</div>
    </div>
</root>
```

This file contains the `PanelComponent` Razor root and the static heading/status text. It contains no clothing references, buttons, input handling, Dresser calls, or trigger references.

### Wardrobe styling

`Code/UI_Code_Milestone_5/WardrobeUI.razor.scss`

The stylesheet defines the `WardrobeUI` root as a full-screen absolute panel. The `.wardrobe-panel` is centered with a dark background, gold border, rounded corners, and centered text. `.wardrobe-title` and `.wardrobe-status` define the heading and connection message sizes/colors.

### Existing prompt UI

`Code/ClothingPromptUI.razor` and `Code/ClothingPromptUI.razor.scss` remain the existing prompt implementation. Lesson 5A did not change them.

### Scene setup

`Assets/scenes/basic_example.scene` contains a separate enabled `WardrobeScreen` GameObject with:

- Enabled `Sandbox.ScreenPanel`.
- Enabled `Sandbox.WardrobeUI`.
- `AutoScreenScale: true`.
- `ScaleStrategy: "ConsistentHeight"`.
- `ZIndex: 100`.

The existing `InteractionPromptScreen` remains a separate screen-space UI object with its own `ScreenPanel` and `ClothingPromptUI`. The three clothing stand triggers continue to reference the shared prompt UI.

### Source-path note

The developer described the files as being created beside `ClothingPromptUI.razor`. Current repository serialization places them in `Code/UI_Code_Milestone_5/`, while `ClothingPromptUI.razor` remains directly under `Code/`. The milestone folder is the authoritative current path for the new files.

## Work completed and results

| Checkpoint | Result | Evidence |
|---|---|---|
| Create separate `WardrobeScreen` screen-space object | Completed | `DEVELOPER_CONFIRMED`; current scene serialization also shows the object |
| Add `ScreenPanel` | Completed | `DEVELOPER_CONFIRMED`; current scene shows it enabled |
| Create `WardrobeUI.razor` | Completed | `DEVELOPER_CONFIRMED`; file contents are `TOOL_OBSERVED` |
| Create `WardrobeUI.razor.scss` | Completed | `DEVELOPER_CONFIRMED`; file contents are `TOOL_OBSERVED` |
| Add `WardrobeUI` to `WardrobeScreen` | Completed | `DEVELOPER_CONFIRMED`; current scene shows it enabled |
| Compile both files | Completed | `DEVELOPER_CONFIRMED`; not independently rebuilt by Codex |
| Display in Play mode | Completed | `DEVELOPER_CONFIRMED`; centered dark panel with gold border was visible |
| Wardrobe heading | Completed | `DEVELOPER_CONFIRMED`; Play-mode result showed `Wardrobe` |
| Connection message | Completed | `DEVELOPER_CONFIRMED`; Play-mode result showed `Wardrobe screen is connected.` |
| Existing clothing prompt remains visible | Completed | `DEVELOPER_CONFIRMED`; same runtime screenshot showed the reset prompt |
| Scene saved | Completed | `DEVELOPER_CONFIRMED`; not independently replayed by Codex |
| Layout quality | Observation | Centered placeholder overlaps the player/scene; preserve for later layout work |

## Evidence boundary and untested behavior

The compile result, Inspector setup, runtime appearance, and save confirmation are `DEVELOPER_CONFIRMED`. Codex did not independently compile, enter Play mode, inspect the live UI tree, or replay the save operation for this capture.

The following remain `NOT_RUN`:

- Open/close input.
- Keyboard, controller, or mobile navigation.
- Clothing catalog display.
- Clothing selection or equip behavior.
- Dresser integration.
- UI lifecycle behavior across scene changes, disable/enable, or hotload.
- Responsive layout at other resolutions or aspect ratios.
- Interaction and pointer focus behavior.
- Multiplayer ownership or replication.

## Architecture and ownership boundary

`WardrobeUI.razor` is presentation-only. It displays static markup and does not duplicate or call clothing logic. `ClothingPromptTrigger` remains the owner of proximity, Use input, and clothing actions. `ClothingPromptUI` remains the owner of the stand prompt.

The separate `WardrobeScreen` keeps the foundation panel isolated from `InteractionPromptScreen`. This is a scene-attachment decision for the prototype, not proof that the final wardrobe UI layout or ownership model has been decided.

## Visual observation

The centered placeholder overlaps the player and scene in the current layout. This is a confirmed visual observation from the developer's Play-mode result, not a failure of panel attachment. Future layout work should choose a non-obstructive position before adding clothing options.

## Lesson learned

A static Razor panel can be established independently of gameplay logic by combining a `PanelComponent` Razor file, a matching SCSS file, and an enabled `ScreenPanel` in the scene. Keeping the wardrobe foundation separate from the clothing prompt prevents the first UI lesson from creating a second clothing behavior path.

## Stopping point before Lesson 5B

Lesson 5A stops after the static panel is visible, readable, saved, and confirmed to coexist with the existing prompt. Do not add a clothing catalog, clothing buttons, menu input, Dresser calls, or equip behavior as part of this lesson.

Lesson 5B - `Display Clothing Options` is the next proposed lesson. Its data source, layout, and ownership contract still need to be defined before implementation.

## References

- [Current learning checkpoint](learning/CURRENT.md)
- [Lesson 4K - Milestone 4 Acceptance](lesson-04k-milestone-4-acceptance.md)
- [Lesson 4J - Single-Player Clothing Reliability](lesson-04j-single-player-clothing-reliability.md)
- [Product vision and roadmap](product-vision-roadmap.md)
- [Engineering learning log](engineering-learning-log.md)
