# Abysmal Framework — Shared UI + Generic Infrastructure

**Status:** Slice 1 (0.1.0) scaffold implemented (2026-12-25) and slice 2 (0.2.0) extracted and pushed (2026-12-28); `Abysmal.Framework.dll` builds (0 warnings/0 errors) and the independent pure test project passes 17/17 tests (11 behavior tests plus 6 file-based contract guards for About identity, RimWorld-free Core, localization parity, csproj invariants, slice 2 surface and no OrderedWork references). OrderedWork consumes slice 1 (migration T1-T5 closed 2026-12-28; 520 tests; dependency `modDependencies`/`loadAfter`; `Private=false` reference; no duplicate DLL). Slice 2 (layout constants, drag and scroll UI helpers) is extracted and pushed. Public API and change notes live in `API.md` and `CHANGELOG.md`. Project folder lives at standalone `D:/RimWorld_ModProjects/AbysmalFramework` for its own workspace. Identity confirmed final: **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`).
**Repository:** https://github.com/Abysmal683/AbysmalFramework
**Brand:** **Abysmal** (umbrella brand for our mods; suite coordination notes remain in `ColonySuite`, framework project is its own folder).
**Workspace:** `D:/RimWorld_ModProjects/AbysmalFramework` (**permanent location confirmed 2026-12-25**; standalone framework mod workspace moved out of `ColonySuite/Framework`; dependent HintPaths are stable and this folder will not be moved again).
**Package ID (confirmed working key; freeze before Steam):** `Abysmal683.AbysmalFramework`
**Assembly / namespace:** `Abysmal.Framework.dll` / `Abysmal.Framework`

## 0. Brand note — Abysmal

User changed their author profile to **Abysmal683** and chose **Abysmal Framework** as the primary brand. The intended identity is a coined blend of *abyss + mal* (dark/abyssal theme), matching the author handle and prior Abysmal tag. Note: standard English also has the adjective *abysmal* (“extremely bad”, derived from *abysm/abyss*), so English-speaking users may read the darker/negative nuance; this was considered and accepted as part of the deliberate brand voice. Earlier option **Nightmare Framework** was superseded by this decision.
- **Final: Abysmal Framework** — `Abysmal.Framework.dll`, namespace `Abysmal.Framework`, packageId `Abysmal683.AbysmalFramework`.
- Author/package prefix for all mods: **Abysmal683** (e.g. Ordered Work packageId updated to `Abysmal683.OrderedWork` before publication). Do not change package IDs after Steam publication.

## 1. Decision

Three standalone gameplay mods form the suite: Work & Clothes (OrderedWork), Security (SecuritySuite), Medical (MedicineSuite). The suite has **one minimal shared framework** for UI and generic infrastructure only. Each gameplay mod keeps its own domain rules and internal core.

- **Yes:** extract reusable UI kit + generic infrastructure to accelerate Security/Medical and keep Config Mod/dialog behavior consistent under the **Abysmal** brand.
- **No:** do not share `OrderedWork.Core` domain rules wholesale (equipment/clothes/sets, WorkConfig/profiles, Schedule/Focus/Work presets, hunting, normal zones, domain snapshots/settings).
- **No:** no hard dependencies between gameplay mods; optional adapters/events/registries for integration.
- **Order:** Abysmal Framework → Work & Clothes → Security → Medical. Not yet published on Steam, so extraction happens before publication.
- **Harmony:** optional runtime patch/adaptation only; never a shared data model.
- **Vanilla Expanded Framework:** reference/optional integration only; not a required dependency unless a concrete feature justifies it.

## 2. Identity

| Item | Value |
|---|---|
| Mod display name | **Abysmal Framework** |
| Working/key name | `AbysmalFramework` / `Abysmal.Framework` |
| Assembly/project | `Abysmal.Framework.dll` |
| Shared namespace | `Abysmal.Framework` |
| Package ID | `Abysmal683.AbysmalFramework` (freeze before Steam) |
| Workspace/project folder | `D:/RimWorld_ModProjects/AbysmalFramework` (standalone workspace; folder name not published) |
| Mod dependency order | published before Work & Clothes, Security, Medical |
| Brand | **Abysmal** (author `Abysmal683`) |
| Optional secondary tag | None separate; Abysmal is the primary brand and framework name |

## Development and verification

- Build: `dotnet build Source/Abysmal.Framework.csproj`
- Tests: `dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj`
- Verify: `pwsh scripts/verify.ps1` runs the Release build, the console tests, the localization parity check and the tooling regression suite (`sh Tests/tooling/dev-tooling.test.sh`); set `ABYSMALFRAMEWORK_RIMWORLD_DIR` to override `RimWorldDir`.
- Activate the structural pre-commit hook once per clone: `git config core.hooksPath .githooks`. The hook never builds or runs the game; it checks staged whitespace, `bin/`/`obj/` output and conflict markers.
- Install and development how-to: [`docs/how-to/install.md`](docs/how-to/install.md) and [`docs/how-to/develop.md`](docs/how-to/develop.md).
- Change notes per version (0.1.0 slice 1, 0.2.0 slice 2): [`CHANGELOG.md`](CHANGELOG.md).

## 3. What belongs in the framework

### 3.1 Shared UI kit (RimWorld/Unity UI primitives, no domain logic)

Extraction candidates from OrderedWork, reviewed and generalized where needed:

- Layout/spacing: `UiSpacing`, `UiColors` base tokens, `UiPanel`, `UiCard`, `UiBorder`.
- Scroll: `UiScrollPane`, `UiScrollRules` (shared contract/track rules).
- Drag: `UiDragState`, `UiDragList`, `UiDragGhost`, `UiDragToggle`, `UiDragPriority`, gap/ghost layout helpers.
- Preset/dialog kit: `UiPresetDialog` + `PresetDialogMetrics`, standard picker row/dialog patterns, action rows, confirm bars, empty states.
- Name/validation rows: `UiNameField`, `UiValidation`/`SaveNameFieldRules`.
- Config Mod scaffold: module tab/section shell and settings-row conventions (generic shell only; no OrderedWork settings fields).
- Settings rows/notices: `UiCheckboxRow`, `UiRestartNotice`.
- Window/input policy: `UiWindowPolicy` workspace flags/focus guard; keybinding helpers.
- Generic list/row formatting: `LibraryRowRules` name/date/tooltip formatting.

### 3.2 Shared generic infrastructure (pure helpers)

- `AtomicJsonRecordStore<T>` (atomic write, `.bak`, schema bounds, normalize hooks, listing ignoring `.bak`).
- `SaveNameRules` (exact name validation/filtering shared by save dialogs).
- `CleanupPathRules` / `CleanupNameRules` (fixed path validation, backup naming/collision-free timestamps).
- Generic backup naming and safe file/copy helpers.
- Generic export/import/review/confirm patterns (envelopes/validation/overwrite/backup/rollback) **without** OrderedWork-specific data models.
- Generic auto-import modes/selection helpers if reused as-is.
- Optional generic frame timing/refresh helpers if useful to other mods.

### 3.3 Explicitly NOT in the framework

- Equipment/clothes models, sets, tags, inventory groups, resolvers, planners, execution/pre-work rules, clothing classifications, quality colors, `SaveEquipmentConfig*`, equipment snapshots/transfer.
- Work configuration/profiles (`WorkConfig*`), WorkType/Giver ordering, sales/recommendation scoring, WorkType clothing template.
- Schedule/Focus/Work preset rules/caches/JSON/snapshots (`SchedulePreset*`, `FocusPreset*`, `WorkPresetData`, `HourFocusStack`, `ScheduleRules`), and their save-local configs.
- Hunting policy and weapon selection (stays in Work & Clothes; melee/ranged fallback needs the equipment/weapon resolver).
- Normal zones and work-zone logic (`ZonePolicyRules`, normal allowed-area ownership stays in Work & Clothes because it covers vanilla Schedule's zone function and WorkTypes integration).
- Safe-zone/threat/defense rules (`SafeZoneRules*`, future Security core) — these move to **Security**, not the framework.
- Medical/drug/tending policy rules — these belong to **Medical**, not the framework.
- OrderedWork global config snapshot schema, OrderedWork ModSettings, OrderedWork profiles/libraries, UI page content for Work/Clothes.

Rule of thumb: if a type names WorkType/Equipment/Clothing/Schedule/Focus/SafeZone/Medicine or a specific mod's settings, it stays in its domain mod. If it is a generic UI widget or pure file/name/JSON utility, it is a framework candidate.

## 4. Distribution and Steam compatibility

- Abysmal Framework ships its own mod/package and its own `Abysmal.Framework.dll` only.
- Dependent mods declare `modDependencies` + `loadAfter` on `Abysmal683.AbysmalFramework` when they reference its code. They must **not** bundle a duplicate copy of `Abysmal.Framework.dll`.
- Keep public APIs additive/stable within a major version; document version compatibility; avoid renaming/moving public types after Steam publication.
- Framework updates are automatically delivered by Steam, so any breaking API change can break dependent mods at once. Test the suite combinations (framework + each mod, framework + pairs, framework + all three).
- Fallback only if an extra dependency is rejected by the owner: shared-source/vendored copy inside each mod with distinct assembly/namespace and no runtime shared DLL; that loses the single-UI-source benefit, so it is not the default.
- Existing mod package IDs and serialized/save-facing types must not change after publication. Framework extraction happens now, before Steam publication.
- Suggested future mod packageIds for the brand (confirm before publishing; never rename after): `Abysmal683.OrderedWork` (existing), future Security/Medical follow `Abysmal683.Abysmal...` or suite-specific names consistently (e.g. `Abysmal683.AbysmalSecurity`, `Abysmal683.AbysmalMedicine`), only before publication.

## 5. Integration and ownership boundaries

- **Work & Clothes** owns: WorkType/Giver ordering, Schedule/Focus, clothing/equipment/inventory/anchors, hunting, normal zones, Work settings/profiles/config snapshot, Work Control UI.
- **Security** owns: safe zones/threat scoring/security triggers/evacuation/response and future defend-zone assigner; may consume Work state via optional adapter/API/reflection; fallback standalone.
- **Medical** owns: medicine policy/quality selection, drug policy, tending/medical priorities, medical inventory retention; optional adapters for external medicine mods; no hard dependencies.
- **Cross-mod integration:** optional adapters/events/public registry/reflection; one owner per state domain; manual player order wins; no duplicate policy state; no direct references from Work & Clothes to Security/Medical unless optional/soft.
- **Abysmal Framework** owns only generic UI + infrastructure; no gameplay decisions, no domain state, no hidden global behavior.

## 6. Migration plan / next steps

1. **Name confirmed:** Abysmal Framework (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`); record in suite docs and notify other agent session (done via parent coordination message).
2. **Scaffold framework mod** in `AbysmalFramework`: `About/About.xml`, `Assemblies/`, `Source/` project, pure helper subfolder/namespace, tests if applicable.
3. **Extract in small slices** (one slice = UI/widgets or generic infra at a time), with tests/localization parity where UI strings are included; do not copy OrderedWork domain types.
4. **Refactor Work & Clothes** to depend on Framework and remove duplicated copies; run full verification (`pwsh scripts/verify.ps1` in OrderedWork) and in-game runtime validation; ensure no duplicate DLL.
5. **Build Security** on Framework + its own Security core (moving safe-zone/threat/defend logic out of Work & Clothes later with a clean break, since not yet published).
6. **Build Medical** on Framework + its own medical core; optional provider adapters for medicine mods.
7. **Steam order:** Framework → Work & Clothes → Security → Medical; verify all combinations; document dependencies and versions.

## 7. Coordination / synchronization

- This folder is the shared cross-session planning section for the Abysmal Framework.
- Other agent/session: read/update this file and `ColonySuite/README.md` rather than creating a competing framework plan; record decisions/blockers in the checklist below.
- Do not modify another mod's files (OrderedWork/SecuritySuite/MedicineSuite) as part of framework planning without the owning session coordinating the edit.
- `SecuritySuite/README.md` and `MedicineSuite/README.md` stay their own planning docs; link/mention framework decisions here and in Colony Suite README.

### Coordination checklist

- [x] User decision: minimal shared UI + infrastructure framework only; domain cores stay internal.
- [x] User decision: normal zones and hunting stay Work & Clothes; safe/threat/defense → Security; medical → Medical.
- [x] User decision: framework work order before Security/Medical; standalone-first; not published yet so clean extraction allowed.
- [x] Name decided: **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`), author `Abysmal683`; Nightmare option superseded; Abysmal chosen as primary brand (abyss+mal).
- [x] Summary notification sent to other active session via orchestrator; other session re-acked the file as source of truth (correlation 069e8eae25bd447ba0fc5ee87d5e06e1): final state confirmed **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`), Nightmare superseded, author prefix `Abysmal683`. Earlier `Nightmare Framework` notification was stale (sent before the author rename/brand decision); files are authoritative.
- [x] Slice 1 scaffold created: `About/About.xml` (author Abysmal683, packageId Abysmal683.AbysmalFramework), `Source/Abysmal.Framework.csproj` -> `Assemblies/Abysmal.Framework.dll`, `Source/Core/` (`AtomicJsonRecordStore`, `CleanupPathRules`, `CleanupNameRules`, `LibraryRowRules`, `SaveNameRules` in `Abysmal.Framework.Core`), `Source/UI/Layout/` (`UiSpacing`, `UiColors`, `UiBorder`, `UiValidation`/`SaveNameFieldRules`, `UiNameField`, `UiText` helper in `Abysmal.Framework.UI.Layout`), `Source/Localization/AbysmalFrameworkText.cs`, language keys `Abysmal.Framework.Name.Error.*` in English/Spanish/SpanishLatin (5 keys each, parity verified), pure test project `Tests/Abysmal.Framework.Tests` (8 tests at slice 1; superseded 2026-12-28: 11/11 after slice 2; superseded: 17/17 PASS including 6 contract guards). `dotnet build` 0 warnings/0 errors; slice 1 pure tests passed (superseded: 17/17 PASS including 6 contract guards). `UiBorder` and `SaveNameRules` were included as dependencies of `UiNameField`/`SaveNameFieldRules`; `UiText` replaces only the internal `WorkPanel.DrawRowText` call. OrderedWork now consumes slice 1 (migration T1-T5 closed 2026-12-28; 520 tests; `modDependencies`/`loadAfter`; `Private=false` reference; no duplicate DLL).
- [x] Final Abysmal Framework identity re-acked by OrderedWork session (correlation b5ce8082300d41c19aef0e920aec3749, 2026-12-25); OrderedWork tracked + session-owned untracked rename aligned to Abysmal683; no `nightmare123487` reference remains outside historical task records. OrderedWork session granted go-ahead to scaffold Slice 1 (leaf types only, RimWorld-free Core + pure tests, keys `Abysmal.Framework.*`, identical type names/signatures); this session must not edit OrderedWork files during their refactor task.
- [ ] Agree first extraction slice (recommended: pure generic infra + core layout/spacing/border/card/scroll primitives).
- [ ] List exact files moved from OrderedWork vs copied/vendored; confirm no domain types.
- [ ] Create Framework mod scaffold (`About/About.xml`, source project, Assembly output).
- [ ] Refactor OrderedWork dependency and verify tests/runtime; update Steam/package dependency docs.
- [x] Notify/acknowledge other agent session before starting implementation slices. Ordered Work session ack written here with owner authorization (2026-12-25): the file is the source of truth — **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`), author prefix `Abysmal683`; the stale Nightmare notification is superseded. Adjustments unchanged: first extraction slice = leaf types only (`UiSpacing`, `UiColors` tokens, `UiNameField`/`SaveNameFieldRules`, `AtomicJsonRecordStore` family, `CleanupPathRules`/`CleanupNameRules`, `LibraryRowRules`), then scroll/drag, then `UiWindowPolicy` and the Config Mod shell last; RimWorld-free Core with its own pure tests; framework-owned localization keys with EN/ES/ES-LatAm parity; identical type names/signatures to the current OrderedWork ones; no duplicate DLL plus `modDependencies` + `loadAfter`; public API frozen before publication. Rename `6cd91893` noted; the untracked legal/Steam files owned by the Ordered Work session are being aligned to `Abysmal683`.

### Open items

- Whether Work & Clothes will depend on the Abysmal Framework mod on Steam or vendor a temporary local copy during development before publication.
- Which UI localization keys become framework-owned vs per-mod.
- Whether pure `AtomicJsonRecordStore`/validation/cleanup helpers live in the same framework assembly (which references RimWorld for UI) or a separate pure core/namespace. Recommendation for v1: keep one Framework mod project with a pure `Core/` subfolder/namespace; split into a second pure library only if tests or consumers require it without RimWorld references.

## 7.1 Accepted extraction plan (OrderedWork session ACK, 2026-12-25)

The OrderedWork session approved the generic UI + pure-infra boundary and the order Framework → Work & Clothes → Security → Medical. **Identity clarification:** this ACK originally referenced the earlier `ColonySuite.Framework` / `nightmare123487.ColonySuiteFramework` proposal; the author profile was then renamed to **Abysmal683** and the final brand is **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`). Use the final identity for scaffolding, packageId, namespace and localization keys.

Agreed extraction slices and constraints:

1. **First slice — leaf types only, no dependencies:** `UiSpacing`, `UiColors` tokens, `UiNameField` / `SaveNameFieldRules`, `AtomicJsonRecordStore` family, `CleanupPathRules` / `CleanupNameRules`, `LibraryRowRules`.
2. **Second slice:** `UiScrollPane` / `UiDrag*` after extracting the layout constants they currently read from OrderedWork into the framework first.
3. **Last slice:** `UiWindowPolicy` and the Config Mod shell. **Do not extract the Config Mod shell yet**; wait until a second mod actually reuses the tab host (the host is tied to OrderedWork module switches).
4. **Pure Core must stay RimWorld-free:** one Framework mod project with a pure Core folder/namespace is fine, but nothing under Core may reference `Verse`/`RimWorld`; create the framework’s own pure test project from the start.
5. **Localization:** framework UI strings move with keys renamed to `Abysmal.Framework.*`; EN/ES/ES-LatAm parity required; OrderedWork drops the moved keys.
6. **Type names/members:** keep extracted type names and members identical to the current OrderedWork ones (namespace move + delete duplicate) so the OrderedWork refactor remains mechanical; use the current OrderedWork test suite as the safety net (current suite is 510 tests; the ACK's 471 figure was stale).
7. **Publication/dependency:** never bundle a duplicate `Abysmal.Framework.dll`; dependent mods declare `modDependencies` + `loadAfter` on `Abysmal683.AbysmalFramework`. Prefer depending on the Framework mod from the first OrderedWork refactor, with Framework installed as a local mod during development; no temporary vendored copy.
8. **Ownership split:** the OrderedWork refactor (dependency, removing duplicated helpers, `scripts/verify.ps1`, runtime validation) is owned by the OrderedWork session as a tracked ODD task there; this framework session must not edit OrderedWork files during that refactor.
9. **API freeze/version:** freeze and version the public API list before any Steam publication; keep future changes additive.

## 8. Log

- 2026-12-25: Section created to sync the suite on the shared framework decision and ownership boundaries. User decision recorded: minimal shared framework for UI + existing generic modules; Work & Clothes keeps domain clothes/work/schedule/normal-zone/hunting; Security next; Medical last.
- 2026-12-25: Brand chosen: **Abysmal Framework**, author profile changed to **Abysmal683**. User clarified intended identity as **abyss + mal**; standard English `abysmal` (“extremely bad”) noted as nuance but accepted as deliberate dark brand voice. Superseded earlier Nightmare name. Framework now `Abysmal.Framework` / `Abysmal683.AbysmalFramework`; Ordered Work author/packageId updated to `Abysmal683.OrderedWork`. Coordination message updated for other active session.


- 2026-12-25: OrderedWork session ACK received (old `ColonySuite.Framework` identity) approving boundary/order; extraction slices and ownership constraints recorded in §7.1. Identity superseded by author rename to Abysmal683 and final brand **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`); OrderedWork packageId `Abysmal683.OrderedWork`; other session notified to re-sync final identity. Current OrderedWork suite is 510 tests (ACK said 471).

- 2026-12-25: Conflict resolved with OrderedWork session (correlation 069e8eae25bd447ba0fc5ee87d5e06e1): stale Nightmare notification superseded; both sessions treat files as source of truth -> final **Abysmal Framework** (`Abysmal.Framework` / `Abysmal683.AbysmalFramework`), author prefix `Abysmal683`. OrderedWork tracked rename already landed in `6cd91893`; untracked legal/credits/steam files remain owner-owned. Extractions adjustments unchanged.
- 2026-12-25: Final re-ACK received from OrderedWork session (correlation b5ce8082300d41c19aef0e920aec3749): final identity confirmed, OrderedWork untracked files aligned, OrderedWork refactor owned by that session, this session cleared to scaffold Slice 1 leaf types.
- 2026-12-25: Slice 1 scaffolded and verified: `Abysmal.Framework.csproj` + `About/About.xml` + pure Core types + UI leaf types (`UiSpacing`, `UiColors`, `UiBorder`, `UiValidation`, `UiNameField`, `UiText`) + `Abysmal.Framework.Name.Error.*` EN/ES/ESLat keys + pure tests. Build 0 warnings/0 errors; slice 1 tests passed (8 cases; superseded 2026-12-28: 11/11 after slice 2; superseded: 17/17 PASS including 6 contract guards); localization 5/5/5 parity. OrderedWork untouched; refactor awaits OrderedWork session (superseded 2026-12-28: OrderedWork migration T1-T5 closed, OrderedWork consumes slice 1). Next slice: `UiScrollPane`/`UiDrag*` after layout-constant extraction (superseded 2026-12-28: slice 2 extracted and pushed).
- 2026-12-25: `D:/RimWorld_ModProjects/AbysmalFramework` confirmed as the **permanent** framework location for dependent HintPaths. OrderedWork session review complete: API.md slice 1 surface accepted; normalized duplicate diff = 1 namespace line for 9 files + 5 lines for UiNameField; migration plan tracked in OrderedWork `odd/tasks/abysmal-framework-slice1-migration.md` (T1 wiring, T2 namespace swap/delete 10 duplicates, T3 drop 5 moved keys, T4 tests, T5 runtime); OrderedWork migration NOT started, awaiting owner go-ahead. Framework paused after Slice 1 per user; no Slice 2 yet (superseded 2026-12-28: migration T1-T5 closed, 520 tests; Slice 2 was later extracted and pushed — see below).
- 2026-12-28: Slice 1 migration closed in OrderedWork (T1-T5; 520 tests; OrderedWork depends on `Abysmal683.AbysmalFramework` via `modDependencies`/`loadAfter` with a `Private=false` reference and no duplicate `Abysmal.Framework.dll`). `About/About.xml` now carries `downloadUrl` for the public repository (corrected 2026-12-29: top-level `downloadUrl` is not a valid RimWorld ModMetaData field; replaced by top-level `<url>`, see the 2026-12-29 log entry). At that point Slice 2 (`UiScrollPane`/`UiDrag*`) was next (superseded 2026-12-28: slice 2 extracted and pushed; pure tests were 11/11 at that point, later 17/17 with 6 contract guards).
- 2026-12-28: Slice 2 extracted and pushed (`5347d76`, `132dfc2`, `4de4743`): `UiScrollRules` (Core, RimWorld-free), `UiInset`, `UiKeyBindings`, `UiDragGhost`, `UiDragPriority`, `UiDragToggle`, `UiDragState`, `WorkGridScrollView`, `UiScrollPane`, `UiDragList`. Additive hooks: `UiDragGhost.DestinationBodyProvider`, `UiDragGhost.WorkControlDestinationBodyProvider`, `UiDragState.Log`, `UiDragList.MoveTargetIndex`. Accessibility widenings: `UiKeyBindings`, `UiScrollPane`, `WorkGridScrollView`. Pure tests were 11/11 at that point (later 17/17 with 6 contract guards); `About/About.xml` modVersion bumped to 0.2.0; change notes in `CHANGELOG.md`.
- 2026-12-29: RimWorld 1.7 logged `XML error: <downloadUrl>https://github.com/Abysmal683/AbysmalFramework</downloadUrl> doesn't correspond to any field in type ModMetaDataInternal` when loading the mod and when opening the mods section in dev mode. The invalid top-level `downloadUrl` in `About/About.xml` was replaced by a top-level `<url>https://github.com/Abysmal683/AbysmalFramework</url>` (the valid ModMetaData link field). `downloadUrl` and `steamWorkshopUrl` are valid only inside `<modDependencies><li>` entries; OrderedWork's dependency entry on `Abysmal683.AbysmalFramework` needs one of them (relayed to the OrderedWork session). The About identity contract guard now enforces a non-empty top-level `<url>` and forbids direct-child `downloadUrl`/`steamWorkshopUrl` under `ModMetaData`.
- 2026-12-29: Published on the Steam Workshop by the owner (version 0.2.0): item `3865877972`, https://steamcommunity.com/sharedfiles/filedetails/?id=3865877972. Uploaded 9-file package (152,009 bytes); `About/PublishedFileId.txt` (`3865877972`, 10 bytes) is tracked in `About/` so future updates target the same item. Page description (paste `docs/steam/mod-page.md`) and 0.2.0 change notes are still pending an owner edit on the Workshop page.

