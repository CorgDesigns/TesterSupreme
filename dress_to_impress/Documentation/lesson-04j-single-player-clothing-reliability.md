# Lesson 4J - Single-Player Clothing Reliability

## Record

- Lesson ID: 'L4J-001'
- Project: 'dress_to_impress'
- Status: 'IN_PROGRESS - COMPLETION DECISION OPEN'
- Documentation capture date: 2026-11-17
- Exact runtime test date: not supplied
- Engine: '26.10.27c' (last recorded project version; not revalidated during this documentation-only capture)
- Scene: 'scenes/basic_example.scene'
- Source revision: 'working-tree'
- Evidence source: developer-reported manual checks and Console screenshots, cross-checked against current source and scene serialization
- Related issue IDs: 'none'

The individual checks below are recorded, but the overall Lesson 4J completion decision remains open for Lesson 4K acceptance and closeout. This lesson does not close Milestone 4.

## Goal and scope

Review the single-player clothing-stand system's invalid-mode, missing-reference, baseline, duplicate, and Dresser-configuration handling.

The lesson is limited to the existing Player Controller Dresser, the three clothing-stand InteractionZones, existing equip/remove/reset modes, reversible Inspector checks, and source inspection. It does not add inventory, persistence, online collections, multiplayer behavior, or new clothing features. No tests were run during this documentation capture.

## Starting setup

The current source is 'Code/ClothingPromptTrigger.cs'. Each stand's 'InteractionZone' has an enabled 'ClothingPromptTrigger' and a shared 'ClothingPromptUI'.

The current saved jeans stand configuration is:

- 'StandClothing': 'jeans.clothing'.
- 'BaselineClothing': 'blue_shirt', 'blue_sneakers', 'binman_trousers'.
- 'RemoveInsteadOfEquip': false.
- 'ResetToBaseline': false.

The Player Controller Dresser currently uses Manual source and targets the Body 'SkinnedModelRenderer'. The developer reported restoring the normal stand configuration after the individual checks. The three baseline references remain assigned. However, the current saved scene inspected during this documentation pass has 'RemoveInsteadOfEquip' false and 'ResetToBaseline' true on the jeans stand, which conflicts with the reported restoration to both flags false. No scene edit was made to resolve that discrepancy.

## Code walkthrough

The following excerpts are copied from the current source.

### Conflicting action modes

~~~csharp
if ( ResetToBaseline && RemoveInsteadOfEquip )
{
    Log.Warning( "[ClothingPrompt] Choose only one clothing action mode." );
    return;
}
~~~

The two Boolean properties select different actions. The guard stops before any clothing operation when both are enabled. The '&&' operator means both conditions must be true.

### Use routing

~~~csharp
if ( !_playerInside )
    return;

if ( !Input.Pressed( "use" ) )
    return;

if ( ResetToBaseline )
    _ = ResetClothingToBaseline();
else if ( RemoveInsteadOfEquip )
    _ = RemoveStandClothing();
else
    _ = EquipStandClothing();
~~~

Use is ignored outside the zone. The current source first checks the mode conflict above, then selects reset, remove, or normal equip. The '_ =' starts the asynchronous operation without blocking the update method.

### Missing player, Dresser, and Manual source

~~~csharp
if ( _player == null )
{
    Log.Warning( "[ClothingPrompt] Player was not found." );
    return;
}

var dresser = _player.Components.Get<Dresser>();

if ( dresser == null )
{
    Log.Warning( "[ClothingPrompt] Player Controller has no Dresser component." );
    return;
}

if ( dresser.Source != Dresser.ClothingSource.Manual )
{
    Log.Warning( "[ClothingPrompt] Set the player's Dresser Source to Manual." );
    return;
}
~~~

The remove and reset methods contain the same Dresser and Manual-source guards. Source inspection confirms these protections exist. Missing-player and missing-Dresser runtime behavior was not tested in 4J.

### Missing stand clothing

~~~csharp
if ( StandClothing == null )
{
    Log.Warning( "[ClothingPrompt] No clothing asset is assigned to this stand." );
    return;
}
~~~

The equip and remove paths check the stand reference before editing the Dresser.

### Empty and invalid baseline checks

~~~csharp
if ( BaselineClothing == null || BaselineClothing.Count == 0 )
{
    Log.Warning( "[ClothingPrompt] No baseline outfit is assigned to this stand." );
    return;
}
~~~

The reset method then filters null entries and duplicate references:

~~~csharp
var baselineEntries = new List<ClothingContainer.ClothingEntry>();

foreach ( var clothing in BaselineClothing )
{
    if ( clothing == null )
        continue;

    bool alreadyAdded = false;

    foreach ( var entry in baselineEntries )
    {
        if ( entry.Clothing != clothing )
            continue;

        alreadyAdded = true;
        break;
    }

    if ( alreadyAdded )
        continue;

    baselineEntries.Add(
        new ClothingContainer.ClothingEntry
        {
            Clothing = clothing
        }
    );
}

if ( baselineEntries.Count == 0 )
{
    Log.Warning( "[ClothingPrompt] The baseline outfit has no valid clothing items." );
    return;
}
~~~

Null entries are skipped and duplicate references are not added to 'baselineEntries'. The final count check handles a list with no valid clothing references. The 4J all-invalid attempt did not establish that the Inspector row was actually null, so that guard remains unverified at runtime.

### Apply handling and recovery boundary

~~~csharp
dresser.Clothing ??= new List<ClothingContainer.ClothingEntry>();
dresser.Clothing.Clear();
dresser.Clothing.AddRange( baselineEntries );

_isApplying = true;

try
{
    await dresser.Apply();
    Log.Info( "[ClothingPrompt] Baseline outfit applied." );
}
catch ( System.Exception exception )
{
    Log.Error( $"[ClothingPrompt] Failed to reset clothing: {exception}" );
}
finally
{
    _isApplying = false;
}
~~~

The code changes the Dresser list before calling 'Apply()'. The exception is caught and '_isApplying' is cleared in 'finally', but the previous Dresser list is not restored if 'Apply()' fails. No safe failure injection was performed, so runtime Apply-failure recovery remains 'NOT_RUN'.

## Procedures and results

The following are developer-reported checks. They were not rerun during documentation capture.

### 1. Conflicting action modes - PASS

Both 'RemoveInsteadOfEquip' and 'ResetToBaseline' were temporarily enabled on the jeans stand. The user pressed Use and reported that the check passed. The Console screenshot showed:

~~~text
[ClothingPrompt] Choose only one clothing action mode.
~~~

The screenshot also showed two 'Player entered' messages before the warning. They are recorded without guessing why they occurred. The screenshot does not establish the Dresser list before and after. The action flags were restored.

### 2. Empty baseline list - PASS

Reset mode was enabled, remove mode was disabled, and the baseline list was temporarily empty. The Console showed:

~~~text
[ClothingPrompt] No baseline outfit is assigned to this stand.
~~~

The user reported completion. The baseline references were restored and Reset To Baseline was turned off.

### 3. Non-Manual Dresser source - BLOCKED

The Dresser source was changed to 'Local User', then restored to Manual. Screenshots showed both settings, but no screenshot showed the expected warning or a completed Use interaction. The user reported the runtime check as blocked.

This is recorded as 'BLOCKED', not 'FAIL' or 'PASS'. It should not be repeated without a new reason and approved procedure.

### 4. Valid baseline plus blank-looking row - PASS with an unverified detail

An extra blank-looking row was added while the three valid baseline references remained. The Console showed 'Baseline outfit applied.' twice, and the Player Controller Dresser showed one each of 'blue_shirt', 'blue_sneakers', and 'binman_trousers'.

This confirms successful application of the valid baseline. The blank-looking row's serialized value was not established, so this does not prove that a null entry was skipped.

### 5. Attempted all-invalid baseline - UNVERIFIED

The Inspector showed one row labeled 'Clothing Definition', with Reset To Baseline enabled and Remove Instead Of Equip off. The Console showed 'Baseline outfit applied.' instead of the expected all-invalid warning. The displayed row did not establish whether its reference was actually null.

The user restored the baseline references and turned Reset To Baseline off. This is 'UNVERIFIED', not a code failure or a successful all-invalid guard test.

### 6. Missing stand clothing reference - PASS

The jeans stand's Stand Clothing reference was temporarily cleared in normal equip mode. The Console showed:

~~~text
[ClothingPrompt] No clothing asset is assigned to this stand.
~~~

The user reported the check passed and restored the jeans reference. The screenshot does not independently establish Dresser preservation.

### 7. Duplicate reference in baseline list - PASS

The baseline temporarily contained 'blue_shirt' twice alongside 'blue_sneakers' and 'binman_trousers'. Reset was run. The Console showed 'Baseline outfit applied.', and the Dresser showed one each of the three baseline items. The user reported the test passed and restored the duplicate-free baseline and normal jeans-stand settings.

## Results table

| Check | Expected result | Actual result | Evidence label | Status |
|---|---|---|---|---|
| Both action flags enabled | Warn and stop before choosing an action | Expected warning appeared; two earlier Player entered messages were also visible | Developer-confirmed screenshot/report | 'PASS' |
| Empty baseline list | Warn and stop | 'No baseline outfit is assigned to this stand.' | Developer-confirmed screenshot/report | 'PASS' |
| Non-Manual Dresser source | Warn and stop | Setting changed and was restored, but expected interaction warning was not captured | Developer report and screenshots | 'BLOCKED' |
| Valid baseline plus blank-looking row | Apply valid baseline | Baseline applied twice; three valid Dresser entries shown | Developer Console/Inspector report | 'PASS' |
| Null filtering in blank-looking row | Skip a confirmed null entry | Serialized value was not established | Evidence review | 'UNVERIFIED' |
| All-invalid baseline | Warn that no valid items exist | 'Baseline outfit applied.'; Inspector value was unclear | Developer screenshot/report | 'UNVERIFIED' |
| Missing StandClothing | Warn and stop before equip | Exact missing-clothing warning appeared | Developer-confirmed screenshot/report | 'PASS' |
| Duplicate baseline reference | Apply one copy of each reference | Dresser showed one each of the three baseline items | Developer Console/Inspector report | 'PASS' |
| Missing player | Guard logs and stops | Runtime path not tested | Source inspection | 'NOT_RUN' |
| Missing Dresser | Guard logs and stops | Runtime path not tested | Source inspection | 'NOT_RUN' |
| Failed Dresser.Apply recovery | Catch error and recover safely | No safe failure injection; no rollback exists in source | Source inspection | 'NOT_RUN' |

## Prior lesson evidence

These are earlier-lesson results, not new 4J tests:

- Lesson 4C verified player entry and exit detection.
- Lesson 4G recorded sequential use of all three stands, conflict removal, and duplicate prevention.
- Lesson 4H recorded missing-item handling and removal of jeans while preserving unrelated clothing.
- Lesson 4I recorded reset to the configured baseline and a repeated reset without duplicate entries.

## What the user learned

- A mode guard prevents two mutually exclusive clothing actions from running together.
- A missing stand reference is different from an empty baseline and needs its own guard.
- A valid baseline can be applied even when an Inspector row is ambiguous, but that does not prove the row was null.
- Duplicate checking must happen before applying the baseline.
- Source inspection can confirm that a guard exists even when runtime configuration testing is blocked.
- Catching an Apply exception is not the same as rolling the clothing list back.
- Runtime evidence, source evidence, blocked checks, and unverified screenshots must remain separate.

## Known issues and limitations

The earlier error remains unchanged:

~~~text
Interop No value provided for parameter 'clothing' and it has no default value.
~~~

It was observed during Lesson 4H and remains unresolved. The 4J evidence does not establish that it occurred during 4J. It is not attributed to 4J, called harmless, or called fixed.

Additional limitations:

- Missing player and missing Dresser were not runtime-tested.
- Non-Manual source testing was blocked.
- Failed Apply recovery was not runtime-tested and has no rollback in the current code.
- The all-invalid baseline result is unverified.
- No automated reliability tests were created.
- No multiplayer or persistence behavior was tested.

## Cleanup and next lesson

The user reported restoring the temporary action flags, baseline references, Dresser source, and jeans stand reference. The three baseline references remain assigned, but current scene inspection shows 'ResetToBaseline' true on the jeans stand while 'RemoveInsteadOfEquip' is false. This conflicts with the reported restored state and remains an open configuration discrepancy; no scene edit was made during this documentation task.

Lesson 4J's individual checks are documented, but the overall completion decision remains open because one check was blocked, the all-invalid baseline result was unverified, and the saved jeans-stand action flags do not match the reported restored state. Lesson 4K - Milestone 4 Acceptance and Closeout should make the acceptance decision. Milestone 4 is not marked complete, and Milestone 5 has not started.

## References

- [Current learning checkpoint](learning/CURRENT.md)
- [Lesson 4I interim record](engineering-learning-log.md)
- [Lesson 4H - Remove Clothing](lesson-04h-remove-clothing.md)
- [Lesson 4G - Clothing-Stand Regression Checks](lesson-04g-regression-checks.md)
- [Lesson 4F - Same-Category Clothing Replacement](lesson-04f-clothing-replacement.md)
- [Lesson 4E - Apply Clothing through C#](lesson-04e-apply-clothing.md)
- [Engineering learning log](engineering-learning-log.md)
- [ClothingPromptTrigger.cs](../Code/ClothingPromptTrigger.cs)
- [basic_example.scene](../Assets/scenes/basic_example.scene)
