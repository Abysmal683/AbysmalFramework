# Abysmal Framework — slice 2 extraction (UiScrollPane and UiDrag*)

Feature: extract the next framework slice from OrderedWork — UiScrollPane and the UiDrag* family, after first bringing into the framework the layout constants they currently read from OrderedWork (README 7.1 slice 2). Slice 1 migration T1-T5 is closed on OrderedWork (commit 7555212d, suite 521/521), so the extraction is unblocked.
Branch: main · Owner: Abysmal683 · Status: in progress (inventory done, unit A started)

## Specs

S1. Owner instruction (verbatim, earlier session): "cuando ya confirmemos que termino el bot de ordened work, procederiamos la extraccion"

S2. Accepted extraction plan (README 7.1, OrderedWork ACK): slice 2 is "UiScrollPane / UiDrag* after extracting the layout constants they currently read from OrderedWork into the framework first". Slice 3 (UiWindowPolicy and the Config Mod shell) stays last and is not part of this feature.

S3. Slice 1 rules still apply: identical type names and members to the current OrderedWork ones (namespace move plus delete duplicate); framework UI strings move with keys renamed to Abysmal.Framework.*; EN/ES/ESLat parity required; Core stays RimWorld-free; pure test project used for any RimWorld-free logic; no duplicate DLL; OrderedWork consumes the framework through the existing wiring (Private=false).

S4. Nothing from OrderedWork's domain (WorkConfigStore and work rules, WorkType/Quality registries, tabs shells) is extracted; only generic layout/scroll/drag UI primitives and the layout constants they read.

S5. OrderedWork stays read-only from this workspace; its consumption of slice 2 is a separate handoff to the OrderedWork session.

## Tasks

T1 | S2,S3,S4 | explore | inventory the UiScrollPane + UiDrag* files and the layout constants they read (public API, dependencies, localization keys, OrderedWork couplings)
T2 | S2,S3 | writer | done | unit A: Source/Core/UiScrollRules.cs (332), Source/UI/Layout/UiInset.cs (37), Source/UI/Layout/UiKeyBindings.cs (79), 3 pure tests (total 11), API.md section 6; RED/GREEN observed; verify.ps1 exit 0 after staging
T3 | S2,S3 | writer | done | unit B: UiDragGhost.cs (649), UiDragPriority.cs (47), UiDragToggle.cs (70); domain couplings replaced by additive hooks DestinationBodyProvider / WorkControlDestinationBodyProvider (Func<bool?>, default true); DrawFloating uses Contains(char) for CA2249
T4 | S2,S3 | writer | done | unit C: UiDragState.cs (273; UiDragTarget, UiDragResult, UiDragRelease, UiDragState); logging replaced by additive static Log hook (Action<string,string>, default silent); messages drop the [OrderedWork] prefix, consumer supplies it

L5 (evidence, unit D, 2026-12-28): build 0/0, tests 11/11, verify.ps1 exit 0 after staging; grep OrderedWork in the 3 files = 0 matches; diffs pinned in API.md unit D section; WorkGridScrollView moved from OrderedWork Source/UI/WorkPanel to framework Source/UI/Layout.

L4 (evidence, units B-C, 2026-12-28): build 0/0, tests 11/11, verify.ps1 exit 0 after staging, grep OrderedWork in the 4 files = 0 matches, non-namespace diffs pinned in API.md section 6; UiDragState.cs was ported inside unit B to satisfy UiDragGhost.GapIndex(UiDragState?, bool).
T5 | S2,S3 | writer | done | unit D: WorkGridScrollView.cs (247, internal->public), UiScrollPane.cs (275, internal->public), UiDragList.cs (229) with additive MoveTargetIndex hook (Func<int,int,bool,int,int>?, default identical private math); RowKey uses InvariantCulture (CA1305)
T6 | S3 | parent | done | API.md section 6 units A-D; build 0/0; tests 11/11; verify.ps1 exit 0; slice 2 surface complete (9 files)
T7 | S5 | parent | hand off slice 2 consumption to the OrderedWork session; commit and push framework work units

## Log

L1 (user, verbatim, earlier): "cuando ya confirmemos que termino el bot de ordened work, procederiamos la extraccion"

L3 (evidence, inventory, 2026-12-28): candidates in OrderedWork with line counts — UiScrollRules 332 (Core, pure), UiInset 36, UiKeyBindings 79, WorkGridScrollView 249, UiScrollPane 275, UiDragState 265, UiDragGhost 634, UiDragList 190, UiDragPriority 47, UiDragToggle 70 (total ~2177 lines). Framework currently has only slice 1 (UI/Layout: UiBorder, UiColors, UiNameField, UiSpacing, UiText, UiValidation; Core: 5 helpers). Domain couplings limited to 3 files: UiDragGhost (3 lines), UiDragList (1 line, EquipmentInventoryViewRules.MoveTargetIndex), UiDragState (7 lines, OrderedWorkMod logging); no OrderedWorkText localization keys in the candidate set. Work units ordered A (constants) -> B (ghost/priority/toggle) -> C (drag state) -> D (drag list, scroll pane, scroll view).

L2 (evidence, 2026-12-28): OrderedWork closed slice 1 — odd/tasks/abysmal-framework-slice1-migration.md header "Complete; T1-T5 closed", commit 7555212d, suite 521/521. Framework repo clean at origin/main (last commits aed6832, 7e62151).
