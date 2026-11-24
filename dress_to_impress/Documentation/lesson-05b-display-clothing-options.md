# Lesson 5B - Display Clothing Options

## Record

- Lesson: `5B - Display Clothing Options`
- Status: `COMPLETE - DEVELOPER-CONFIRMED`
- Date captured: 2026-11-22
- Project: `dress_to_impress`
- Milestone: `5 - Basic Wardrobe UI` (`PROPOSED`)
- Scene: `Assets/scenes/basic_example.scene`
- Source revision: `working-tree`
- Evidence basis: Developer-provided Inspector, Play-mode, and save evidence, cross-checked against current source and scene serialization
- Related issue IDs: `none`

## Lesson goal

Display the clothing options already assigned to the three physical stands in the Wardrobe UI. The panel reads each existing `ClothingPromptTrigger.StandClothing` reference and displays that asset's title.

This lesson is display-only. It does not equip, remove, or reset clothing and does not create a second inventory or clothing-application system.

## Starting point

- Lesson 5A established `WardrobeScreen` as a separate screen-space UI GameObject with an enabled `ScreenPanel` and `WardrobeUI` component.
- Lesson 5A established the static Razor panel and recorded that its centered layout overlaps the player/scene.
- Existing stands already used `ClothingPromptTrigger` components with assigned clothing assets.
- Milestone 4 clothing behavior remains in the existing trigger/Dresser path.

## Work recorded

### Wardrobe component references

`Code/UI_Code_Milestone_5/WardrobeUI.razor` contains three scene-assignable references:

```csharp
[Property]
public global::ClothingPromptTrigger Stand01 { get; set; }

[Property]
public global::ClothingPromptTrigger Stand02 { get; set; }

[Property]
public global::ClothingPromptTrigger Stand03 { get; set; }
```

The `global::` qualifier resolves the project-level `ClothingPromptTrigger` type from the Razor component namespace.

### Display markup

Each row is null-checked before reading the clothing title:

```razor
@if (Stand01?.StandClothing != null)
{
    <div class="clothing-option">@Stand01.StandClothing.Title</div>
}
```

The same pattern is used for `Stand02` and `Stand03`. The UI reads existing stand references; it does not own or mutate the clothing assets.

### BuildHash

The component includes the displayed titles in its rebuild hash:

```csharp
protected override int BuildHash()
    => System.HashCode.Combine(
        Stand01?.StandClothing?.Title,
        Stand02?.StandClothing?.Title,
        Stand03?.StandClothing?.Title
    );
```

This is source-observed behavior. A live refresh after changing a stand asset during Play was not separately tested.

### Styling

`Code/UI_Code_Milestone_5/WardrobeUI.razor.scss` styles the full-screen root, centered panel, heading, clothing list, and option rows. The current panel remains centered and therefore overlaps the player/scene, as first observed in Lesson 5A.

### Scene wiring

`Assets/scenes/basic_example.scene` contains an enabled `WardrobeScreen` with an enabled `ScreenPanel` and `WardrobeUI`. The serialized `WardrobeUI` properties reference the three existing `ClothingPromptTrigger` components:

- `Stand01` → the jeans stand trigger.
- `Stand02` → the hoodie stand trigger.
- `Stand03` → the football-shoes stand trigger.

The component references and source structure are `TOOL_OBSERVED`. The assignment actions and saved state are recorded as developer-confirmed based on the supplied evidence.

## Results and evidence

| Check | Result | Evidence label and limits |
|---|---|---|
| `WardrobeUI.razor` and SCSS compiled | Completed | `DEVELOPER_CONFIRMED`; Codex did not independently run the build |
| Inspector references assigned | Completed | `DEVELOPER_CONFIRMED`; supplied Inspector evidence showed all three fields assigned |
| Clothing titles visible in Play | Completed | `DEVELOPER_CONFIRMED`; supplied runtime screenshot showed `Jeans`, `Black Hoodie`, and `Football Shoes` |
| Stand-to-title display order | Completed for reported result | `DEVELOPER_CONFIRMED`; the runtime result showed the expected three titles, while the supplied Inspector labels were generic component references |
| Scene saved after wiring | Completed | `DEVELOPER_CONFIRMED`; Codex did not independently observe the save |
| Existing clothing logic changed | No | `TOOL_OBSERVED`; the Wardrobe component reads references and does not call equip/remove/reset methods |
| Live title refresh during Play | Not established | `NOT_RUN` |

The screenshot evidence is developer-confirmed, not independently observed by Codex. The attached archive's `TOOL_OBSERVED` labels for the user-provided runtime screenshot are normalized here to the project's `DEVELOPER_CONFIRMED` evidence convention.

## Failures and corrections

- No failed compile or failed runtime attempt was reported for the dynamic title display.
- The first Inspector evidence showed generic `ClothingPromptTrigger on (InteractionZone)` labels, so those labels alone did not prove the stand names. The expected three titles in the reported runtime result supplied the displayed-result evidence.
- The current repository path is `Code/UI_Code_Milestone_5/`, not the same directory as `Code/ClothingPromptUI.razor`. This actual path is recorded as authoritative.

## What this lesson teaches

- A Razor component can receive existing scene components through `[Property]` fields assigned in the Inspector.
- Null-conditional checks prevent a missing stand or missing clothing reference from being read as a title.
- UI can display a property from an existing asset reference without taking ownership of clothing behavior.
- Displayed source values can participate in `BuildHash()` so Razor has the values needed for rebuild decisions.
- Display and gameplay action remain separate responsibilities.

## Not tested / not claimed

- Clicking or selecting a clothing row.
- Equipping, removing, or replacing clothing from the Wardrobe UI.
- Calling `Dresser.Apply()` from the UI.
- UI open/close input, keyboard focus, movement blocking, or conflict with stand Use input.
- UI lifecycle, respawn, scene changes, hotload, or cleanup.
- Missing stand references, missing clothing assets, or all-null list behavior at runtime.
- Live refresh after changing a stand's clothing asset during Play.
- Responsive layout or correction of the centered-panel overlap.
- Persistence, networking, or multiplayer behavior.

## Reusable pattern

For a display-only UI that reflects existing scene setup:

1. Reference the existing owner/component instead of creating a duplicate data source.
2. Assign the references in the Inspector.
3. Null-check each reference before reading display data.
4. Include displayed source values in the component's rebuild hash when appropriate.
5. Verify the resulting labels in Play mode while keeping display verification separate from action/equip verification.

## Stopping point and handoff

Lesson 5B stops after the three existing stand clothing titles are displayed. No menu action should be added under this lesson.

The next proposed lesson is **5C - Select and Equip Clothing**. Before implementation, its ownership route must be defined deliberately. The existing equip methods are private and depend on a player reference populated by trigger entry; the Wardrobe UI must reuse the existing clothing operation rather than duplicate conflict-removal or Dresser application logic.

## References

- [Current learning checkpoint](learning/CURRENT.md)
- [Lesson 5A - Wardrobe UI Foundation](lesson-05a-wardrobe-ui-foundation.md)
- [Lesson 4K - Milestone 4 Acceptance](lesson-04k-milestone-4-acceptance.md)
- [Product vision and roadmap](product-vision-roadmap.md)
- [Engineering learning log](engineering-learning-log.md)
