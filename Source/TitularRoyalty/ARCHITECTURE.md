# Titular Royalty architecture for RimWorld 1.7

Start with `Titles/TitleManager.cs` for roster changes, `Titles/TitleDesign.cs` for validation and `Titles/Defs/PlayerTitleDef.cs` for gameplay effects. The mod builds against RimWorld's .NET 10 and Waylith assemblies. Run `dotnet build TitularRoyalty.sln` from this directory. Set the MSBuild property `RimWorldDir` if the installation is elsewhere. The build writes to `Current/Assemblies`.

## Ownership and layout

A roster entry has three independent properties. Its **slot** gives it a permanent runtime identity while it exists. Its **design** stores the player's choices. Its **rank** follows its position in the tier-ordered roster. Renaming a title or moving it between tiers leaves its slot and its holders intact.

```mermaid
flowchart LR
    Preset[RealmTypeDef] -->|copies| Manager[TitleManager]
    Save[Save file] <-->|TRDesigns| Manager
    Manager -->|owns| Design[TitleDesign]
    Design --> Tier[TitleTierDef]
    Design --> Feature[TitleFeatureDef]
    Feature --> Category[TitleFeatureCategoryDef]
    Manager --> Pool[TitlePool]
    Pool -->|applies design| Title[PlayerTitleDef]
    Feature -->|one or more| Effect[TitleFeatureEffect]
    Effect -->|applies configuration| Title
    Pawn[Pawn_RoyaltyTracker] -->|holds by faction| Title
```

| Location | Responsibilities |
| --- | --- |
| `Titles/` | `TitleManager` owns the roster. `TitleDesign` represents a saved entry, template or draft. `TitleTiers` defines rank order and thought stages. `TitlePool` synchronizes defs. `TitleUtility` handles pawns. `TitleAccessExtensions` provides game access. |
| `Titles/Defs/` | `PlayerTitleDef` carries live Royalty fields. `RealmTypeDef` supplies a preset. `TitleTierDef` sets the minimum cost. `TitleFeatureCategoryDef` controls display order. `TitleFeatureDef` groups one or more effects under a single name, point value and set of exclusions. |
| `Titles/Effects/` | `TitleFeatureEffect` defines how to apply and validate one effect. The concrete effects set apparel quality, minimum expectations, inheritance and dignified meditation. |
| `Titles/Generation/` | `PlayerTitleDefGenerator` registers the implied defs and requests synchronization after hot reload. |
| `UI/Windows/` | `Dialog_ManageTitles` shows the roster, `Dialog_TitleEditor` owns a draft, `TitleFeaturePanel` edits its features and `Dialog_ChooseTitles` grants a title to the staff's target. |
| `Commands/` and `Components/` | `Verb_TitleGranter` opens the staff picker. `CompProperties_ManageTitles` configures the throne icon and attaches `Comp_ManageTitles`, which provides roster and heir actions. |
| `Miscellaneous/` | `TitularRoyaltyMod` registers Harmony patches. `Resources` loads icons. `TitleThoughtUtility` caches titled colonists and maps tiers to thought stages. |
| `ThoughtWorkers/` | `ThoughtWorker_HasTitle` uses the holder's tier. `ThoughtWorker_FamilyHasTitle` uses the highest eligible close relative's tier. `ThoughtWorker_TitledPawnOpinion` uses the other pawn's tier. |

Title namespaces follow the folders under `TitularRoyalty.Titles`. Keep **`TitularRoyalty.TitleManager`** in the root namespace. RimWorld records the concrete class name when saving the game component list. Renaming the component would require a save migration.

`TitleAccessExtensions` uses Waylith's Prepatcher-compatible `[PrepatcherField, InjectComponent]` accessor. Both `Current.Game.PlayerTitles` and `Find.PlayerTitles` resolve the game-owned component. The throwing accessor body signals missing injection. Avoid caching the component across games.

## Generation, saving and synchronization

```mermaid
flowchart TD
    Startup[GenerateImpliedDefs_PreResolve] --> Slots[Register 50 permanent slots]
    Slots --> New[New game]
    Slots --> Load[Load game]
    New --> Kingdom[Copy RealmType_Kingdom]
    Load --> Read[Read TRDesigns]
    Kingdom --> Apply[TitleManager.ApplyChanges]
    Read --> Apply
    Change[Accepted roster change or completed def reload] --> Apply
    Apply --> Order[Stable sort by tier]
    Order --> Rebuild[TitlePool.Rebuild]
    Rebuild --> Active[Apply active designs and reset unused slots]
    Active --> Lists[Refresh faction title lists]
    Lists --> Refresh[Invalidate thoughts and refresh living holders]
```

1. With Royalty active, the generator registers `TR_PlayerTitle_01` through `TR_PlayerTitle_50` in `DefDatabase<RoyalTitleDef>`. Preserve these names. Vanilla pawn royalty trackers serialize title references by def name.
2. `TitleManager.ExposeData` deep-scribes the ordered list under `TRDesigns`. Each entry stores `slot`, `label`, `labelFemale`, `description`, `iconName`, `iconRank`, `followTier`, `tier` and feature def references under `features`. Keep feature def names stable. Missing references are removed on load. An empty roster stays empty.
3. `Save` assigns the lowest free slot to a draft with slot zero. The existing slot survives edits. New and retiered designs go at the top of their tier. `Move` swaps adjacent entries only within one tier. The list runs low to high and the UI displays the reverse.
4. `ApplyChanges` preserves the within-tier order. `TitlePool.Rebuild` assigns seniority in steps of 100. `PlayerTitleDef.ApplyDesign` resets the slot, copies metadata, configures vanilla fields, applies each eligible feature’s effects and clears cached labels. Unused slots lose their tags, effects and awardability.
5. Both player faction title lists are refreshed. `TitleThoughtUtility.Notify_TitlesChanged` expires the 250-tick holder cache. `TitleUtility.RefreshTitleHolders` updates apparel, meditation availability and missing eligible heirs.
6. `Delete` checks holders before releasing a slot. `Replace` checks the entire roster and validates the incoming preset before copying it. Holder searches include off-map, temporary and dead pawns so a reused slot cannot silently change their title.

### Recovery and validation

On load and rebuild, keep the first structurally usable entry per slot. Discard null, duplicate, out-of-range, unnamed and unknown-tier entries. The game warns the player and logs each discarded entry. Occupied slots remain reserved even without a roster entry.

`TitleValidation` excludes invalid features and both sides of conflicts from points and effects. Resolved selections remain editable. Valid downsides continue to apply while configuration or funding problems suspend perks. Missing or ambiguous tier defs invalidate the selection until repaired. Missing feature references are logged and removed.

## Editing and points

```mermaid
flowchart TD
    Roster[Manage titles] --> Draft[Copy design or create a new draft]
    Draft --> Editor[Edit names, tier and icon]
    Editor <-->|shared draft| Picker[Feature picker]
    Picker --> Toggle[ToggleFeature removes conflicts]
    Toggle --> Editor
    Editor --> Cancel[Cancel discards draft]
    Editor --> Validate{Valid on accept?}
    Validate -->|No| Editor
    Validate -->|Yes| Save[Save design and apply roster]
```

The feature picker changes the editor's draft. Closing the picker keeps those choices in the draft. Cancelling the parent window discards them. `Copy()` duplicates the selection list and shares the feature defs.

The six tier minimums are 0 through 5, from Lowborn to Sovereign. The minimum is a threshold. All positive points remain available to spend. For example, Kingdom's Baron is Low Noble and needs two points. High expectations supply two. Inheritance and dignified meditation each spend one, leaving zero.

`TitleDesign.Valid` checks the name, tier, feature configuration, exclusions, minimum and nonnegative balance. A duplicate or any shared exclusion tag conflicts. Categories only group the UI. The picker replaces conflicts automatically, while an invalid preset is rejected. If a saved design loses a required source of points, its downsides still apply and its perks are suspended until the budget is valid again.

## Adding content

All paths below are relative to `Current/Defs/`. Keep unique def names across the base mod and compatibility content. Give additions their own identifiers. The combined feature below is an example only.

### Categories and features

Keep one XML file per category in `TitleFeatureDefs/`. Place the `TitleFeatureCategoryDef` first, followed by its features. Use `TR_FeatureCategory_<Category>` for the category and `TR_Feature_<Category>_<Name>` for its features. The category's `order` controls its position in the picker.

```xml
<TitularRoyalty.Titles.Defs.TitleFeatureCategoryDef>
  <defName>TR_FeatureCategory_Clothing</defName>
  <label>Clothing</label>
  <order>1</order>
</TitularRoyalty.Titles.Defs.TitleFeatureCategoryDef>

<TitularRoyalty.Titles.Defs.TitleFeatureDef>
  <defName>TR_Feature_Clothing_Good</defName>
  <label>Good</label>
  <category>TR_FeatureCategory_Clothing</category>
  <points>2</points>
  <description>Minimum apparel quality of Good</description>
  <iconPath>UI/TitleFeatures/Temporary/RankIcon1</iconPath>
  <exclusionTags>
    <li>TR_ApparelQuality</li>
  </exclusionTags>
  <effects>
    <li Class="TitularRoyalty.Titles.Effects.TitleFeatureEffect_Clothing">
      <quality>Good</quality>
    </li>
  </effects>
</TitularRoyalty.Titles.Defs.TitleFeatureDef>
```

### Combining effects

The editor presents one choice per feature. RimWorld loads each nested `li` using its fully qualified `Class` name. `TitleFeatureDef.Apply` runs those effects in XML order. A saved design references the feature by def name, so changing its effects also changes existing titles on the next rebuild.

This example grants three downside points in total. Selecting it replaces existing clothing and expectation alternatives because it shares both exclusion tags. If a design falls below its budget requirements, eligibility is determined for the whole feature by its point value, so the meditation effect in this positive-point feature still applies.

```xml
<TitularRoyalty.Titles.Defs.TitleFeatureDef>
  <defName>TR_Feature_Privileges_RoyalLifestyle</defName>
  <label>Royal lifestyle</label>
  <description>Requires excellent apparel and royal expectations. Allows dignified meditation.</description>
  <category>TR_FeatureCategory_Privileges</category>
  <points>3</points>
  <exclusionTags>
    <li>TR_ApparelQuality</li>
    <li>TR_ExpectationLevel</li>
  </exclusionTags>
  <effects>
    <li Class="TitularRoyalty.Titles.Effects.TitleFeatureEffect_Clothing">
      <quality>Excellent</quality>
    </li>
    <li Class="TitularRoyalty.Titles.Effects.TitleFeatureEffect_Expectations">
      <expectation>Royal</expectation>
    </li>
    <li Class="TitularRoyalty.Titles.Effects.TitleFeatureEffect_Meditation" />
  </effects>
</TitularRoyalty.Titles.Defs.TitleFeatureDef>
```

Each feature requires a category and at least one effect. A feature can contain one clothing requirement and one expectation requirement. Include `TR_ApparelQuality` for clothing and `TR_ExpectationLevel` for expectations, regardless of the display category. These tags prevent two features from earning points for the same requirement. The meditation and succession effects each set a flag to true and can safely repeat.

### Adding an effect

Create a concrete class in `Titles/Effects/` under `TitularRoyalty.Titles.Effects`. Use public fields for XML configuration. The existing succession effect needs no configuration.

```csharp
public sealed class TitleFeatureEffect_Succession : TitleFeatureEffect
{
    public override void Apply(PlayerTitleDef title) => title.canBeInherited = true;
}
```

Override `ConfigErrors(TitleFeatureDef parent)` to report missing data or invalid combinations. For a requirement that sets a single field, use `RequirementErrors(parent, "YourMod_UniqueTag")` to check that the parent declares its exclusion tag and includes only one instance of that effect type.

Effect objects belong to the shared def. Keep mutable gameplay state on the supplied title. Restore every modified field in `PlayerTitleDef.Reset()` and refresh any affected pawn caches in `TitleUtility.RefreshTitleHolders()`. Test removal and slot reuse.

**Migrating third-party XML.** Use `TitularRoyalty.Titles.Defs.TitleFeatureDef` for each selectable feature. Replace the old `workerClass` field with an `effects` list and move `quality` or `expectation` inside the corresponding effect. Preserve the feature def name, points, category and exclusion tags. Update any XPath patches that targeted the old XML structure.

### Tiers and presets

Edit the minimums in `TitleTierDefs/TitleTiers.xml`. Keep exactly one def per `TitleTiers` value. Adding a tier also requires matching thought stages and a default rank icon. Preserve existing enum ordinals.

Copy [the realm template](../../RealmTypeDef_Template.xml) into `RealmTypeDefs/`, choose a unique def name, and supply up to 50 designs. Omit slots. Put same-tier entries in ascending rank order. For example, the Kingdom preset includes this title.

```xml
<li>
  <label>Baron</label>
  <labelFemale>Baroness</labelFemale>
  <tier>LowNoble</tier>
  <features>
    <li>TR_Feature_Expectations_High</li>
    <li>TR_Feature_Succession_Inheritable</li>
    <li>TR_Feature_Privileges_DignifiedMeditation</li>
  </features>
</li>
```

`LoadFolders.xml` adds the VFE Empire preset from `Current/Mods/VFE_Empire` when that mod is active. Applying any preset copies its entries. Later changes to the source preset do not overwrite a saved roster.

## Pawn ownership and patches

Use `pawn.GetPlayerTitle()` for active gameplay effects. Use `pawn.GetPlayerTitle(evenIfInactive: true)` for stored ownership, including wild pawns and mutants whose titles are suppressed. Grant and revoke through `pawn.GrantPlayerTitle(title)` and `pawn.RevokePlayerTitle()`. These operations use the vanilla tracker for the player faction with rewards disabled. The throne allows a holder with succession enabled to choose an untitled or lower-ranked heir.

| Patch | Purpose |
| --- | --- |
| `Patch_TitleExpectations` | A Harmony field-read infix applies active player minimums at home regardless of conceit, before role offsets. Stored conceit and other factions are unchanged. |
| `Patch_TitleWork` | Applies temporary work restrictions and invalidates cached eligibility. |
| `Patch_AddManageTitlesWidget` | Opens the manager from the map controls. |
| `Patch_PawnRoyaltyTracker_SetTitle` | Invalidates cached holders when a player title changes. |
| `Patch_TitleInheritance` | Preserves vanilla heir selection and letters, then grants the exact player title in the deferred award callback. Other factions retain vanilla favor awards. |
| `Patch_PreventSameFactionQuests` | Excludes player pawns from quest roles that require faction royalty. |
| `Patch_RoyalTitleIcons` | Draws player title icons over a faction-colored glow in Widgets.DefIcon. The Bio title row uses the same glow. The info card header draws the icon alone. A standalone hook supplies the hyperlink title when VFE Empire is absent. |
| `Patch_ThingDef_IsRangedWeapon` | Excludes the royal staff from ranged weapon classification. |

When updating RimWorld, verify the compiler-generated callback under `Pawn_RoyaltyTracker.Notify_PawnKilled` still captures `titleLocal` and `outcome`. In a live session, test lower and higher ranked heirs, another faction's inheritance, off-map holders, and switching between two saves with different designs in the same slot.

## Live title management

The map widget, throne and **Debug actions → Titular Royalty → Manage titles (live)** open the same manager. All changes affect the loaded game. The staff opens the title picker directly for its target.

- The manager displays a reversed snapshot of the ascending saved roster. Dragging and keyboard moves convert the final display index to a storage index for `TitleManager.MoveTo`. Only same-tier moves are valid. Slots stay attached to designs.
- The paused manager groups holders by runtime title on opening and refreshes after changes. Map targeting closes the manager temporarily. Completion and cancellation reopen it. Revocation checks the current assignment before changing it.
- The editor owns a detached draft. Saving commits through `TitleManager.Save` and reveals the changed row. Closing without saving discards the draft. Feature filtering, folding and scroll state live in the panels.
- Controls in `UI/Widget/` use the `TitularRoyalty.UI.Widget` namespace to avoid conflicts with Verse.Widgets. Styling owns artwork and surfaces.
- Realm presets open a highest-first browser. Importing copies a template into a slot-zero editor draft. Saving returns to the browser and reveals the new title in the manager. Duplicate names are allowed.
- Full replacement validates and copies the entire preset before changing assignments. Ordinary `Replace` refuses held rosters. Only the explicit revoke-and-replace confirmation calls `ReplaceAndRevoke`, which verifies the entire reviewed assignment snapshot before the first revocation and checks for remaining holders before reusing slots. Cancelling has no side effects.

## Localization

Declare each mod-owned keyed string as a `public const string` in an internal static class under `Localisation/`. Import `TitularRoyalty.Localisation.UI` for UI keys and `TitularRoyalty.Localisation` for command keys. Translate at the point of use so the active language and formatting arguments apply.

Under `Current/Languages/English/Keyed/`, keep `TR_Commands.<Purpose>` in `Commands.xml` and `TR_UI.<Area>.<Purpose>` in `UI/<Area>.xml`. For example, `ManagerKeys.NewTitle` maps to `TR_UI.TitleManager.NewTitle` in `TitleManager.xml`. Use `CommonKeys` for shared wording and keep vanilla keys such as `Cancel` and `Close` in RimWorld's own catalog. Preserve numbered placeholders when translating. Def labels and descriptions continue to use RimWorld's def translation system.

### Feature incompatibilities

Use shared `exclusionTags` for groups where every pair conflicts. For a specific pair, put `<incompatibleWith><li>OtherFeatureDefName</li></incompatibleWith>` on either feature. References must resolve, be unique within the list and exclude the declaring feature. Conflicts are symmetric and do not propagate through other features. The picker previews and replaces all conflicting choices. Design validation rejects conflicts in presets and drafts.

### Work restrictions

`TitleFeatureEffect_WorkRestriction` combines vanilla flags from `<tags><li>Cleaning</li></tags>`. `TitleFeatureEffect_WorkPassion` takes `<minimum>Minor</minimum>` or `Major` and requires the shared `TR_WorkPassion` exclusion tag. Declare covered choices in the bundle's `incompatibleWith` list. Points are fixed per feature regardless of the holder's skills.

`TitleWorkUtility` evaluates each WorkTypeDef using the highest passion among its relevant skills. Major passion exempts that work from title restrictions. A minimum passion also blocks unskilled work. Patient and bed rest are exempt. Player titles keep these rules separate from vanilla conceit. Shared work tags are suppressed if they would block an exempt job. Hunting never adds a violence or shooting incapability.

`Patch_TitleWork` extends temporary disabled work, work tags and vanilla title explanations. The holder cache follows `Pawn.Notify_DisabledWorkTypesChanged()`. Call this after custom changes to passions. Vanilla grants, revocations and gene changes already notify, while roster rebuilds and growth choices refresh explicitly. Removing a restriction leaves disabled work priorities at zero.

## Title icon sets

Copy the first def in [Realms.xml](../../Current/Defs/TitleIconSetDefs/Realms.xml) into your mod's Defs folder. Give it a unique defName and label. Each ordered icon entry supplies a stable rank, a label (translation key or literal) and a texturePath relative to Textures without the extension. Use the same rank identifiers across sets. Each tierDefaults field must name an entry in that set. Invalid sets log an error and are skipped.

Set `<iconSet>TR_Realms</iconSet>` on a RealmTypeDef to select a set when replacing the roster. Add `<iconRank>Baron</iconRank>` to a title to follow that rank. An absent or unmatched rank uses the tier default. A fixed `iconName` takes precedence and can reference a registered texture path or a legacy texture name. The save stores the active set under `TRIconSet`. Importing one title keeps the current set.

Use `<pickerOnly>true</pickerOnly>` for collections without tier defaults. The built-in Extras collection also receives unassigned TRIcons and active VFE Empire textures. Fixed choices remain unchanged when switching sets.
