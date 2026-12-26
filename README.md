# Titular Royalty

Create a title hierarchy for your RimWorld colony. The unreleased 2.0.0 rework targets RimWorld 1.7 with Royalty and Harmony. The published 1.6 version uses the earlier title system.

## Managing titles in RimWorld 1.7

Open the title manager from the map controls or a throne. New colonies start with the Kingdom preset. Each save can have up to 50 titles.

- Choose **New title** or **Edit** to change names, description, icon, tier and features. Accept the editor to save your changes.
- Each downside point pays for one perk point. Meet the tier minimum and keep the remaining balance at zero or above.
- Drag rows or use the keyboard to move a title within its tier. Higher tiers always outrank lower tiers.
- Grant a title from its row or target a pawn with the Staff of Royalty. Use **Revoke title** to remove one.
- Reassign or revoke all holders before deleting a title. Applying a realm preset replaces the entire list after you review and confirm any required revocations. Suppressed titles still count as owned.

Inheritance, work restrictions and clothing requirements are configured per title. At home, active title expectation minimums apply regardless of conceit, before Ideology role adjustments. A warning beside a title means its perks are suspended. Open the editor to repair its features, tier or budget. Holder and family mood effects apply automatically to eligible pawns.

## Development

See the [1.7 architecture and modding guide](Source/TitularRoyalty/ARCHITECTURE.md) for the save model, class responsibilities and examples of adding features and presets.

## Historical release notes and plans

## 1.8.1 Hotfix
- Fixed custom title changes resetting after reloading a save in RimWorld 1.6.


## 1.7 Update
- Title Editor UI available in the Manage Titles menu.
- You can use this to override the title labels, whether it can be inherited, can use meditation focus, what icon it uses and what expectations it has.
- Choose an icon set in Manage Titles. Individual titles can follow their preset rank or tier, or use a fixed icon. Extras includes loose textures from `Textures/TRIcons` and VFE Empire icons. See [adding icon sets](Source/TitularRoyalty/ARCHITECTURE.md#title-icon-sets).
- Vanilla Factions Expanded - Empire Integrations 

## 1.8 Update
- Added title-related mood and opinion thoughts for titled pawns and their families.
- Title thought state now refreshes when titles or custom title overrides change.
- Dropped RimWorld 1.4 support and removed the 1.4 load folder.

## 1.9 Update Plans
- Ability to change order of titles, with a GUI for it, mostly just a preliminary for 2.0
- New Royal Staff Granting UI
- Adding/Removing Titles, might have to be called 2.0 depending on how complex it turns out

## Misc Plans
- Caliphate titles
- Permits System
- Advanced Inheritance System that works similarly to real inheritance with chooseable succession laws


## Acknowledgements
- Rick G. for the staff texture, is an absolute lad
- Anti4iteR and Sl4vP0weR for being cool dudes
- AaronCRobinson for the SettingsHelper Library
