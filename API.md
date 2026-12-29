# Abysmal Framework — Slice 1 frozen public API and migration contract

Status: **Slice 1 frozen for Ordered Work dependency migration (2026-12-25)**. Assembly: `Abysmal.Framework.dll` (`Abysmal.Framework` project, packageId `Abysmal683.AbysmalFramework`). Source namespaces: `Abysmal.Framework.Core` (pure, no RimWorld/Unity references), `Abysmal.Framework.UI.Layout` (UI leaf types), `Abysmal.Framework.Localization`.

Do not change these names/signatures in later slices without a versioned migration. Slice 2 (`UiScrollPane`/`UiDrag*`) and later are additive.

## 1. Frozen public API — Core (`Abysmal.Framework.Core`)

### `AtomicJsonRecordStore<T> where T : class`
- Constructor:
  `AtomicJsonRecordStore(string directory, Func<T, int> schemaVersion, int minimumSchema, int maximumSchema, Action<T> normalize, Action<T> beforeSave, Action<T, string>? afterLoad, Func<T, string> id, Func<string, string> normalizeId, Func<T, string> sortKey, bool descending, Action<string> warning, Action<string> error)`
- `string DirectoryPath { get; }`
- `string PathFor(string value)`
- `List<T> LoadAll()`
- `T? TryLoadById(string value)`
- `T? TryLoad(string path)`
- `bool Save(T value)`
- `bool Delete(string value)`
- `static string SanitizeFileName(string value, string fallback, bool replaceInvalidWithUnderscore)`

### `CleanupPathRules` (static)
- `static StringComparison PathComparison { get; }`
- `static bool TryNormalizeRootedDirectory(string? path, string emptyError, string invalidCharactersError, string notRootedError, string invalidError, out string normalized, out string error)`
- `static bool TryGetDirectChildPath(string? normalizedParent, string? path, out string fullPath, out string fileName, out string error)`

### `CleanupNameRules` (static)
- `const string TimestampFormat = "yyyyMMddHHmmssfff"`
- `static string FormatTimestampCounter(DateTime utcNow, int counter)`
- `static bool IsValidTimestampCounter(string? stamp, string? counter)`
- `static bool AllDigits(string? text)`

### `LibraryRowRules` (static)
- `const string DateFormat = "yyyy-MM-dd HH:mm"`
- `static string FormatDate(string? raw, string fallback)`
- `static string RowText(string? name, string? rawDate, string fallback)`
- `static string Tooltip(string? name, string? rawDate, string fallback, string? hint)`

### `SaveNameRules` / `SaveNameValidation` / `SaveNameError`
- `enum SaveNameError { None = 0, Empty = 1, ControlCharacter = 2, InvalidCharacter = 3, ReservedDeviceName = 4, TrailingDotOrSpace = 5 }`
- `readonly struct SaveNameValidation`: `string NormalizedName { get; }`, `SaveNameError Error { get; }`, `string Reason { get; }`, `bool IsValid { get; }`, `static SaveNameValidation Valid(string? normalizedName)`, `static SaveNameValidation Invalid(string? normalizedName, SaveNameError error)`, `static string ReasonFor(SaveNameError error)`.
- `SaveNameRules`: `static SaveNameValidation Validate(string? raw)`, `static bool IsValid(string? raw)`, `static bool TryValidate(string? raw, out string normalizedName)`, `static bool IsReservedDeviceName(string? name)`.

## 2. Frozen public API — UI Layout (`Abysmal.Framework.UI.Layout`)

### `UiSpacing` (static)
- Constants (all `public const`): `Micro=2f`, `Pad=4f`, `Gap=4f`, `RowPadding=6f`, `PanelPadding=6f`, `Large=16f`, `Small=8f`, `Medium=10f`, `MediumLarge=12f`, `LargeGap=14f`, `XLarge=18f`, `RowHeight=28f`, `RowGap=4f`, `MaxVisibleRows=10`, `CompactRowHeight=20f`, `SectionBodyOffset=22f`, `ControlHeight=24f`, `ControlWidthWide=120f`, `LeftColumnRatio=0.22f`, `LeftColumnMin=120f`, `LeftColumnMax=260f`, `MinBodyHeight=40f`, `ResizeGripWidth=160f`, `ResizeGripHeight=12f`, `CloseButtonSize=18f`, `IconSmall=16f`, `IconMedium=20f`, `IconLarge=24f`, `EllipsisSlack=13f`, `EllipsisPadding=1f`.
- `static Rect CompactEmptyState(Rect area)`
- `static float FitLabelWidth(float measuredWidth, float maxWidth)`

### `UiColors` (static readonly `Color` fields)
`PanelBody`, `ColumnBackground`, `ColumnHeaderBackground`, `DisabledText`, `DisabledButtonBackground`, `DisabledButtonBorder`, `WarningText`, `PrimaryState`, `ActiveState`, `BorderDefault`, `ExtraDark`, `AvailableHighlight`, `SelectionGreen`, `CompareBlue`, `CompareBlueFill`, `SafeZoneInvalid`, `PreviewFill`, `PreviewWarningFill`, `RowZebra`, `ConfirmDanger`, `Forced`, `EmptyColumn`, `SectionSeparator`, `Card`. Values identical to OrderedWork's current `UiColors`.

### `UiBorder.cs`
- `enum UiBorderLayer { Default = 0, State = 1, Selected = 2, StateSelected = 3, Hover = 4 }`
- `static class UiBorderPrecedence`: constants `DefaultThickness=1`, `StateThickness=1`, `SelectedThickness=2`, `StateSelectedThickness=2`, `HoverThickness=3`; `static UiBorderLayer Resolve(bool hovered, bool selected, bool hasState)`, `static int Thickness(UiBorderLayer layer)`, `static bool UsesStateColor(UiBorderLayer layer)`.
- `struct UiBorderStyle`: public fields `Color Default; Color Hover; Color Selected;` + `static UiBorderStyle Standard { get; }`.
- `static class UiBorder`: `static void Draw(Rect rect, bool selected = false)`, `static void Draw(Rect rect, UiBorderStyle style, bool selected = false, bool hovered = false, Color? state = null)`, `static void DrawHover(Rect rect)`, `static void DrawHover(Rect rect, UiBorderStyle style)`, `static Color ColorOf(UiBorderStyle style, UiBorderLayer layer, Color? state = null)`.

### `SaveNameFieldState` / `SaveNameFieldRules`
- `struct SaveNameFieldState`: public fields `string NormalizedName; SaveNameError Error; bool NameValid; bool UniqueValid;` + `bool IsValid { get; }`.
- `static class SaveNameFieldRules`: `static SaveNameFieldState Evaluate(string? raw, Func<string, bool>? isUnique, bool allowEmpty = false)`, `static bool CanSubmit(string? raw, Func<string, bool>? isUnique, bool allowEmpty = false)`, `static string ErrorKey(SaveNameError error)`.
- `ErrorKey` returns `Abysmal.Framework.Name.Error.Empty/ControlCharacter/InvalidCharacter/ReservedDeviceName/TrailingDotOrSpace` (empty string for None).

### `UiNameField`
- `static void Draw(Rect rect, ref string name, string? tooltip = null, bool invalid = false)`
- `static void DrawLabeled(Rect row, ref string name, string? label, float labelWidth, string? tooltip = null, bool invalid = false)`
- `static string ErrorMessage(SaveNameFieldState state, string? duplicateMessage)`
- `static void ShowTemporaryNameError(string message)`

### `UiText` (extracted text helper)
- `static void DrawRowText(Rect row, string text)`
- `static void DrawCellText(Rect cell, string text, TextAnchor anchor)`
  - Implementation identical to OrderedWork `WorkPanel.DrawRowText`/`DrawCellText`: `TextAnchor.MiddleLeft` + `Text.WordWrap=false` + `Widgets.LabelEllipses` + restore anchor/wrap.

### `Abysmal.Framework.Localization.AbysmalFrameworkText`
- `static string T(string key, string fallback)` (same semantics as `OrderedWorkText.T`: `key.Translate()`; fallback when empty or equal key).

## 3. `UiNameField` parity note (framework vs Ordered Work)

`UiNameField` keeps identical public signatures/members/default values. Behavior parity:
- `Draw`: same tooltip via `TooltipHandler.TipRegion`, same `Widgets.TextField(rect, name ?? "")`, same invalid red border via `UiBorder.Draw(rect, UiBorderStyle.Standard, selected:true, hovered:false, state: UiColors.SafeZoneInvalid)`. Only namespace changed and border/colors/spacing come from framework.
- `DrawLabeled`: same label layout: `labelRect = new Rect(row.x, row.y, labelWidth, row.height)`; same `UiText.DrawRowText` implementation as the previous `WorkPanel.DrawRowText` (`Text.Anchor = MiddleLeft`, `WordWrap=false`, `Widgets.LabelEllipses`, restore both); same `field = row.x + labelWidth + UiSpacing.Pad`, same `Mathf.Max(0f, ...)` width guard, same null/empty label condition. No metric, padding, font, alignment or clipping change.
- `ErrorMessage`: same branch logic (`!NameValid` → `ErrorKey` fallback, else `!UniqueValid` → duplicateMessage, else empty). Text lookup changes from `OrderedWorkText.T` to `AbysmalFrameworkText.T` (identical `Translate`+fallback semantics). Error keys are now `Abysmal.Framework.Name.Error.*`; EN/ES/ESLat values are copied verbatim from OrderedWork's existing keys (5 keys each, parity verified). OrderedWork must drop the moved `OrderedWork.Name.Error.*` keys after its migration and update tests expecting the old `ErrorKey` strings.
- `ShowTemporaryNameError`: identical `Messages.Message(message, MessageTypeDefOf.RejectInput, false)`.
- `UiBorder`/`UiSpacing`/`UiColors` copied verbatim with only namespace changes; `UiBorderPrecedence` pure rules unchanged.
- `Abysmal.Framework.Name.Error.*` XML files live under `Languages/{English,Spanish,SpanishLatin}/Keyed/Abysmal.Framework.xml` in the Framework mod.

## 4. Dependent wiring contract (Ordered Work)

### Build-time (Ordered Work `Source/OrderedWork.csproj`)

Use a non-private reference to the Framework DLL at `D:\RimWorld_ModProjects\AbysmalFramework\Assemblies\Abysmal.Framework.dll`:

```xml
<ItemGroup>
  <Reference Include="Abysmal.Framework">
    <HintPath>..\..\AbysmalFramework\Assemblies\Abysmal.Framework.dll</HintPath>
    <Private>false</Private>
  </Reference>
</ItemGroup>
```

`Private=false` is required so Ordered Work's `Assemblies/` never bundles a duplicate `Abysmal.Framework.dll`. Build the Framework project first (`dotnet build D:\RimWorld_ModProjects\AbysmalFramework\Source\Abysmal.Framework.csproj -c Release`) or add a pre-build step in `scripts/verify.ps1`; output is `AbysmalFramework/Assemblies/Abysmal.Framework.dll`.

### Tests (`Tests/OrderedWork.Tests/OrderedWork.Tests.csproj`)

**Yes, the test project should also reference the Framework DLL**, with `Private=true` (copy local to the test output / `bin`) so pure framework types resolve when tests run outside RimWorld:

```xml
<Reference Include="Abysmal.Framework">
  <HintPath>..\..\..\AbysmalFramework\Assemblies\Abysmal.Framework.dll</HintPath>
  <Private>true</Private>
</Reference>
```

(From `Tests/OrderedWork.Tests` it is three levels up to `RimWorld_ModProjects`; from `Source/OrderedWork.csproj` two levels up. A `ProjectReference` to the Framework csproj is an acceptable alternative for tests if you prefer always rebuilding it, but do not copy the DLL into Ordered Work's `Assemblies/` folder.) Ensure `scripts/verify.ps1` builds/checks the framework assembly before running OrderedWork build/tests; do not add a duplicate DLL to OrderedWork's mod folder.

### Runtime / mod folder

- Install Framework as its own local RimWorld mod during development (e.g. copy `About/`, `Assemblies/Abysmal.Framework.dll`, `Languages/` to a local `Mods/AbysmalFramework` folder; packageId is `Abysmal683.AbysmalFramework`).
- Ordered Work `About/About.xml` should declare a `modDependencies` entry and `loadAfter` for packageId `Abysmal683.AbysmalFramework` (use the RimWorld schema expected by the target version; no duplicate DLL).
- Framework must be loaded before Ordered Work; `loadAfter` + dependency ensures load order and surfaces a clear missing-dependency message if absent.
- RimWorld loads framework localization from Framework's `Languages/`; remove the moved `OrderedWork.Name.Error.*` keys from Ordered Work after its code/tests no longer reference them.
- `Mods`/Steam publication order: `Abysmal Framework` first, then Work & Clothes, Security, Medical.

## 5. Frozen tests / validation evidence

- Framework build: 0 warnings / 0 errors.
- Pure tests: 17/17 PASS in `Tests/Abysmal.Framework.Tests` (slice 1: SaveNameRules, SaveNameFieldRules new error keys, AtomicJsonRecordStore roundtrip/backup/recovery, unsupported schema rejection, LoadAll ignoring backups, CleanupPathRules, CleanupNameRules, LibraryRowRules; slice 2 `UiScrollRules`: wheel axis/steps/clamping, nested wheel owners, viewport gutters/overflow/thumbs; 6 file-based contract guards: About.xml identity, Source/Core stays RimWorld-free, localization parity for the 5 name error keys, csproj output/reference invariants, slice 2 files/namespaces/public types, and no OrderedWork references in Source).
- Localization parity: 5/5/5 keys EN/ES/ESLat.
- No Ordered Work files were edited when creating this slice; migration/dependency refactor and removing duplicates/moved keys belong to the Ordered Work session.

## 6. Slice 2 additions (additive; unit A: layout constants, unit B: drag ghost/priority/toggle, unit C: drag state, unit D: scroll view/pane and drag list)

Ported verbatim from Ordered Work (identical type names and members; namespace move only unless a subsection states an adaptation). Nothing in section 1-2 changes.

### `UiScrollRules` — Core (`Abysmal.Framework.Core`), RimWorld-free
- `enum ScrollAxis { None = 0, Vertical = 1, Horizontal = 2 }`
- `readonly struct ScrollRegion`: `ScrollRegion(int id, float x, float y, float width, float height, int depth, bool canScrollVertical, bool canScrollHorizontal)`; `int Id { get; }`, `int Depth { get; }`, `float X/Y/Width/Height { get; }`, `bool CanScrollVertical { get; }`, `bool CanScrollHorizontal { get; }`, `bool Contains(float x, float y)`.
- `readonly struct ScrollWheelTarget`: `ScrollWheelTarget(int ownerId, ScrollAxis axis)`; `int OwnerId { get; }`, `ScrollAxis Axis { get; }`, `bool Handled { get; }`, `static ScrollWheelTarget None { get; }`.
- `readonly struct ScrollViewportLayout`: `ScrollViewportLayout(bool vertical, bool horizontal, float width, float height)`; `bool Vertical { get; }`, `bool Horizontal { get; }`, `float Width { get; }`, `float Height { get; }`.
- `readonly struct ScrollOverflow`: `ScrollOverflow(bool vertical, bool horizontal)`; `bool Vertical { get; }`, `bool Horizontal { get; }`.
- `static class UiScrollRules`:
  - constants `VerticalWheelSpeed=20f`, `HorizontalWheelSpeed=40f`, `OverflowEpsilon=0.1f`, `WheelDeltaEpsilon=0.001f`, `MinThumb=24f`.
  - `static bool HasOverflow(float contentExtent, float viewportExtent)`; `static bool HasOverflow(float contentExtent, float viewportExtent, float epsilon)`
  - `static float MaxScroll(float contentExtent, float viewportExtent)`
  - `static float ScrollDelta(float deltaX, float deltaY)`
  - `static ScrollAxis RequestedAxis(bool shiftHeld)`
  - `static bool CanScroll(ScrollAxis axis, bool canScrollVertical, bool canScrollHorizontal)`
  - `static ScrollAxis ResolveWheelAxis(bool shiftHeld, bool canScrollVertical, bool canScrollHorizontal)`
  - `static float WheelStep(ScrollAxis axis, float delta)`
  - `static float ClampScroll(float value, float max)`
  - `static float SnapScroll(float value, float step, float max)`
  - `static ScrollOverflow ResolveOverflow(float viewportWidth, float viewportHeight, float contentWidth, float contentHeight, bool allowVertical = true, bool allowHorizontal = true)`
  - `static ScrollWheelTarget ResolveWheelOwner(IReadOnlyList<ScrollRegion>? regions, float pointerX, float pointerY, bool shiftHeld)`
  - `static ScrollViewportLayout ResolveViewport(float outerWidth, float outerHeight, float contentHeight, float contentWidth, float trackThickness, float gap, bool allowVertical = true, bool allowHorizontal = true)`
  - `static float ThumbLength(float trackLength, float viewportExtent, float contentExtent, float minThumb = MinThumb)`
  - `static float ThumbOffset(float trackStart, float trackLength, float thumbLength, float scroll, float maxScroll)`

### `UiInset` — UI Layout (`Abysmal.Framework.UI.Layout`), static
- `static Rect All(Rect rect, float value)`
- `static Rect Horizontal(Rect rect, float value)`
- `static Rect Vertical(Rect rect, float value)`
- `static Rect Top(Rect rect, float value)`
- `static Rect Bottom(Rect rect, float value)`

### `UiKeyBindings` — UI Layout (`Abysmal.Framework.UI.Layout`), static
- `static bool IsDown(KeyBindingDef? def)`
- `static bool IsEvent(Event? current, KeyBindingDef? def)`
- `static bool QueueOrder { get; }`, `static bool Increment10x { get; }`, `static bool Increment100x { get; }`
- `static string? BoundKeyLabel(KeyBindingDef? def)`
- `static bool SelectMultiple { get; }`, `static bool HorizontalScroll { get; }`

Parity note: `UiScrollRules` and `UiInset` are byte-identical to the Ordered Work originals apart from the namespace move. `UiKeyBindings` keeps identical member names and signatures but widens `internal` to `public` on the type and its members, which is required because Ordered Work consumes them across the assembly boundary; no behavior changed.

Slice 2 unit A validation: `dotnet build Source/Abysmal.Framework.csproj -c Release` 0 warnings / 0 errors; pure tests 17/17 PASS (8 slice 1 + 3 `UiScrollRules` cases + 6 contract guards added later). `UiInset`/`UiKeyBindings` are RimWorld-bound UI helpers and are covered by the framework build rather than the pure test project.

### `UiDragGhost.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit B

Ported from Ordered Work with identical type names and members. Namespace move `OrderedWork.UI.Layout` -> `Abysmal.Framework.UI.Layout`; the redundant `using Abysmal.Framework.UI.Layout;` line was dropped. Non-namespace differences vs the Ordered Work original: the two provider hooks described below (replacing the two `OrderedWorkMod.Settings` reads), and `DrawFloating`'s newline test is `text.Contains('\n')` instead of `text.IndexOf('\n') >= 0` (identical ordinal char search; the framework project enables `EnableNETAnalyzers` with `AnalysisLevel=latest-recommended`, and the previous spelling raised CA2249, which Ordered Work's csproj never ran).

- `enum UiDragAxis { Horizontal, Vertical }` (orientation of the insertion LINE, not of the flow).
- `static class UiDragMidpoint`: `static bool IsBefore(float cursor, float start, float length)`.
- `static class UiDragGap`: `const int NoGap = -1`; `static int InsertIndex(int targetIndex, bool before)`, `static int ShiftedIndex(int itemIndex, int gapIndex)`, `static bool Hidden(int itemIndex, int sourceIndex, int gapIndex)`, `static int VisibleIndex(int itemIndex, int sourceIndex, int gapIndex)`, `static int VisibleGapIndex(int gapIndex, int sourceIndex)`, `static int VisibleCount(int itemCount, int gapIndex, int sourceIndex)`, `static int SlotCount(int itemCount, int gapIndex, int sourceIndex)`.
- `static class UiDragCardLayout`: constants `MinWidth=64f`, `MaxWidth=210f`, `Padding=5f`, `IconSize=20f`, `IconGap=4f`, `LineHeight=14f`, `VerticalPadding=4f`, `MinHeight=22f`, `ExtraSpaceFactor=1.1f`; `static float ExtraWidth(float width)`, `static int LineCount(string? label)`, `static float TextMaxWidth(bool hasIcon)`, `static float ClampTextWidth(float measuredWidth, bool hasIcon)`, `static float CardWidth(float measuredTextWidth, bool hasIcon)`, `static float CardHeight(int lineCount)`.
- `static class UiDragLane`: `static int VisibleGhostIndex(int targetIndex, int draggedIndex)`, `static int SlotFor(int visibleIndex, int ghostIndex, bool bodyMode)`, `static int SlotCount(int visibleCardCount, int ghostIndex, bool bodyMode)`.
- `static class UiDragCardGesture`: constants `LeftButton=0`, `RightButton=1`; `static bool IsRemove(int button, int clickCount)`, `static bool IsDragStart(int button, int clickCount)`.
- `static class UiDragPaintGesture`: constants `LeftButton=0`, `RightButton=1`; `static bool IsPaintButton(int button)`, `static bool IsErase(int button)`.
- `static class UiCardPreview`: `static void Draw(Rect rect, string label, string? subLabel = null, Texture2D? icon = null, Color? state = null, bool selected = false, Color? labelColor = null, Color? fill = null)`.
- `static class UiDragGhost`:
  - `static Func<bool?>? DestinationBodyProvider { get; set; }` — **adaptation, new member** (see coupling note below).
  - `static Func<bool?>? WorkControlDestinationBodyProvider { get; set; }` — **adaptation, new member**.
  - `static bool DestinationBodyEnabled { get; }` — same name/type; now reads `DestinationBodyProvider?.Invoke() ?? true` (default `true` when unset or provider returns null).
  - `static bool WorkControlDestinationBodyEnabled { get; }` — same name/type; now reads `WorkControlDestinationBodyProvider?.Invoke() ?? true` (default `true`).
  - `static int GapIndex(UiDragState? drag, bool bodyMode)` — requires `UiDragState` (ported in unit C/T4).
  - `static bool IsBefore(float cursor, float start, float length)`; `static bool IsBefore(Rect anchor, UiDragAxis axis, Vector2 cursor)`.
  - `static void DrawFloating(Texture2D? icon, string label, Vector2 mouse, Vector2 preferredSize = default(Vector2), Action<Rect>? preview = null, string? tooltip = null)`.
  - `static void DrawSlot(Rect rect, Color? fill = null, Color? state = null)`.
  - `static void DrawDestination(Rect rect, UiDragAxis axis, bool before, bool bodyMode, Texture2D? icon = null, string? label = null, string? tooltip = null)`.

Coupling removal note (Ordered Work consumer contract): Ordered Work's `UiDragGhost.cs` read its domain settings directly (`OrderedWorkMod.Settings?.equipmentApparelDragGap ?? true` and `OrderedWorkMod.Settings?.workControlDragSlotBody ?? true`). The framework has no domain settings, so those two reads became explicit `Func<bool?>?` provider hooks on the same type, with the identical default (`true` when the provider is unset or returns null). Ordered Work restores previous behavior by assigning the providers at startup (or in its settings accessor), e.g. `UiDragGhost.DestinationBodyProvider = () => OrderedWorkMod.Settings?.equipmentApparelDragGap;` and `UiDragGhost.WorkControlDestinationBodyProvider = () => OrderedWorkMod.Settings?.workControlDragSlotBody;`. No test or UI expectation changes: with the setting on, body previews draw; with it off, insertion lines draw, exactly as before.

### `UiDragPriority.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit B

Ported verbatim from Ordered Work apart from the namespace move (no domain references, no behavior change).

- `sealed class UiDragPriority`: `bool IsBlocked { get; }`, `void Begin()`, `void BlockOver(Rect rect)`, `void Block()`, `void Reset()`.

### `UiDragToggle.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit B

Ported verbatim from Ordered Work apart from the namespace move (no domain references, no behavior change).

- `sealed class UiDragToggle`: `bool IsDragging { get; }`, `bool TargetValue { get; }`, `bool ProcessRow(int key, bool current, bool disabled, Rect row)`, `void HandleMouseUp()`, `void Reset()`.

Slice 2 unit B validation: `UiDragGhost`/`UiDragPriority`/`UiDragToggle` are RimWorld-bound IMGUI helpers (`Rect`/`Vector2`/`Event`/`Mouse`/`Widgets`/`GUI`/`TooltipHandler`), so the pure-test applicability exception applies: the framework test project (`Tests/Abysmal.Framework.Tests`) currently exercises only Core behavior rules (plus file-based contract guards), and these ports have no new pure tests. Verification surface for unit B is the framework Release build (0 warnings / 0 errors) plus a line-by-line diff against the Ordered Work originals confirming the only non-namespace differences are the two `Func<bool?>?` provider hooks and the `Contains('\n')` spelling noted above. `UiDragMidpoint`, `UiDragGap`, `UiDragCardLayout`, `UiDragLane`, `UiDragCardGesture` and `UiDragPaintGesture` are engine-free static rules that live in the same RimWorld-referencing assembly; they are candidates for pure tests in a later slice if the test project is granted RimWorld-free access to them.

### `UiDragState.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit C

Ported from Ordered Work with identical public type names and members. Namespace move `OrderedWork.UI.Layout` -> `Abysmal.Framework.UI.Layout`. Non-namespace differences vs the Ordered Work original: (1) new additive member `UiDragState.Log`; (2) the four `OrderedWorkMod.DebugLog(...)` calls became `Log?.Invoke("WorkControl", ...)`; (3) the message literals lost their leading `[OrderedWork]` prefix (see coupling note). No other line changed.

- `readonly struct UiDragTarget`: public fields `int Index; string Key; bool Before;`; constructor `UiDragTarget(int index, string key, bool before)`.
- `readonly struct UiDragResult`: public fields `int SourceIndex; string SourceKey; int TargetIndex; string TargetKey; bool Before; bool Moved;`; constructor `UiDragResult(int sourceIndex, string sourceKey, int targetIndex, string targetKey, bool before, bool moved)`.
- `static class UiDragRelease`: `static bool ShouldCancel(bool dragActive, bool buttonHeld, bool repaintPass)`.
- `sealed class UiDragState`:
  - `const float DragThreshold = 4f`.
  - `static Action<string, string>? Log { get; set; }` — **adaptation, new member** (see coupling note below).
  - constructor `UiDragState(string name = "row", bool slotIndex = false)`.
  - `bool IsAny { get; }`, `bool Active { get; }`, `int SourceIndex { get; }`, `int TargetIndex { get; }`, `string? SourceKey { get; }`, `string? TargetKey { get; }`, `bool TargetBefore { get; }`, `bool Moved { get; }`.
  - `bool CancelIfReleased()`, `bool CancelIfReleased(int button)`.
  - `bool Begin(int index, string key, Vector2 mouse)`.
  - `bool UpdateMoved(Vector2 mouse, float threshold)`.
  - `void ClearTarget()`.
  - `void Hover(UiDragTarget target, Vector2 mouse)`.
  - `bool TryComplete(out UiDragResult result)`.
  - `void Cancel()`, `bool IsSource(int index)`, `bool IsTarget(int index)`.

Coupling removal note (Ordered Work consumer contract): the Ordered Work original wrote four diagnostics through `OrderedWorkMod.DebugLog(message, OrderedWorkLogCategory.WorkControl)` (in `Begin`, `Hover`, `TryComplete`, `Cancel`). The framework has no logger and no domain categories, so they now go through ONE additive, default-silent hook: `UiDragState.Log`, invoked as `Log?.Invoke("WorkControl", message)`. First argument: the Ordered Work log category label the calls used (`"WorkControl"`); second argument: the message text. With `Log` unset (the framework default) nothing is emitted, which matches Ordered Work with logging disabled; no logic, state transition or return value depends on the hook.

Message-text deviation: the four message literals dropped their leading `[OrderedWork]` token (e.g. `"[RowDrag:" + name + "] begin index=" + index + " key=" + key` instead of `"[OrderedWork][RowDrag:..."`) so no mod identity string lives in framework code. `OrderedWorkMod.DebugLog` already prepends `"[OrderedWork] "` before writing to the player log, so Ordered Work restores its exact legacy output with a single assignment at startup:

```csharp
UiDragState.Log = (category, message) =>
    OrderedWorkMod.DebugLog("[OrderedWork]" + message,
        category == "WorkControl" ? OrderedWorkLogCategory.WorkControl : OrderedWorkLogCategory.Config);
```

(That reproduces `[OrderedWork] [OrderedWork][RowDrag:row] ...` in the player log byte-for-byte; omitting the `"[OrderedWork]"` prepend yields the tidier single-prefix line `[OrderedWork] [RowDrag:row] ...`. Either choice is consumer-side and needs no framework change.)

Slice 2 unit C validation: `UiDragState.cs` is a RimWorld-bound helper (`Rect`/`Vector2`/`Event`/`Input`/`EventType`), so the same pure-test applicability exception as unit B applies; verification surface is the framework Release build (0 warnings / 0 errors) plus the diff against the Ordered Work original.

### `WorkGridScrollView.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit D

Ported from Ordered Work `Source/UI/WorkPanel/WorkGridScrollView.cs` with identical type and member names. Namespace `OrderedWork.UI` -> `Abysmal.Framework.UI.Layout`; `using OrderedWork.Core` -> `Abysmal.Framework.Core`; `using OrderedWork.UI.Layout` and the redundant `using Abysmal.Framework.UI.Layout` dropped. Accessibility widening (required to consume the type across the assembly boundary, same precedent as `UiKeyBindings` in unit A): `internal static class` -> `public static class`, and every `internal` const, `static readonly` Color field and `static` method -> `public`; private state fields stay private. No behavior, metric, color or signature change.

- constants: `Thickness = UiSpacing.MediumLarge` (12f), `MinThumb = UiScrollRules.MinThumb` (24f), `TrackGap = UiSpacing.Gap` (4f).
- `static readonly Color TrackColor / ThumbColor / ThumbHoverColor` (values unchanged: `(0.07, 0.07, 0.08, 0.75)`, `(0.45, 0.50, 0.56, 0.90)`, `(0.62, 0.70, 0.78, 0.95)`).
- `static bool IsDragging { get; }`
- `static void ResetState()`
- `static bool HandleWheel(Rect area, Rect viewport, Rect content, ref Vector2 scroll, bool shiftHorizontal = false)`
- `static bool ApplyWheel(Event? current, ref Vector2 scroll, float maxX, float maxY)`
- `static void HandleVertical(Rect track, Rect viewport, Rect content, ref Vector2 scroll, object? owner = null)`
- `static void DrawVertical(Rect track, Rect viewport, Rect content, ref Vector2 scroll, string? tooltip = null)`
- `static void HandleHorizontal(Rect track, Rect viewport, Rect content, ref Vector2 scroll, object? owner)`
- `static void DrawHorizontal(Rect track, Rect viewport, Rect content, ref Vector2 scroll, string? tooltip = null)`
- `static void DrawTrackAndThumb(Rect track, Rect thumb, string? tooltip = null)`

### `UiScrollPane.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit D

Ported from Ordered Work `Source/UI/Layout/UiScrollPane.cs` with identical type and member names. Namespace `OrderedWork.UI.Layout` -> `Abysmal.Framework.UI.Layout`; `using OrderedWork.Core` -> `Abysmal.Framework.Core`. Accessibility widening (same precedent as `UiKeyBindings`): `internal static class` -> `public static class`, `internal const TrackGap` -> `public`, `internal struct Frame` and its six `internal` fields -> `public`, and every `internal static` method -> `public static`; the private `wheelAncestorsCanHandleRequested` counter and private helpers keep their original accessibility. No behavior or signature change.

- `const float TrackGap = WorkGridScrollView.TrackGap`.
- `struct Frame`: public fields `Rect Viewport; Rect Content; Rect VerticalTrack; Rect HorizontalTrack; bool Vertical; bool Horizontal;`.
- `static void ResetScrollState()`
- `static Frame Layout(Rect outer, float contentHeight, float contentWidth = 0f, bool allowVertical = true, bool allowHorizontal = true)`
- `static void Draw(Rect outer, ref Vector2 scroll, float contentHeight, object owner, Action<Rect> draw, bool handleWheel = true, float contentWidth = 0f, bool blockDrag = false)`
- `static void DrawCustom(Rect outer, ref Vector2 scroll, float contentHeight, float contentWidth, object owner, Action<Rect, Rect> draw, bool handleWheel = true, bool blockDrag = false, bool allowVertical = true, bool allowHorizontal = true, float snapStep = 0f, Rect? viewportOverride = null, Rect? verticalTrackOverride = null, Rect? horizontalTrackOverride = null, Rect? wheelAreaOverride = null, string? verticalTooltip = null, string? horizontalTooltip = null)`
- `static void BeginContentGroup(Rect viewport, Rect content, Vector2 scroll)`
- `static void EndContentGroup()`
- `static Vector2 ContentToScreen(Rect viewport, Vector2 scroll, Vector2 contentMouse)`

### `UiDragList.cs` — UI Layout (`Abysmal.Framework.UI.Layout`), unit D

Ported from Ordered Work `Source/UI/Layout/UiDragList.cs` with identical type and public member names; the type was already `public sealed class` there, so no accessibility widening was needed. Namespace `OrderedWork.UI.Layout` -> `Abysmal.Framework.UI.Layout`; `using OrderedWork.Core` removed, redundant `using Abysmal.Framework.UI.Layout` dropped. Non-namespace differences vs the Ordered Work original: the additive `MoveTargetIndex` hook plus its two private helpers (replacing the `EquipmentInventoryViewRules.MoveTargetIndex` call) and the `CultureInfo.InvariantCulture` spelling in `RowKey` (see below).

- `const float RowHeight = UiSpacing.ControlHeight` (24f).
- `static Func<int, int, bool, int, int>? MoveTargetIndex { get; set; }` — **adaptation, new member** (see coupling note below).
- `bool IsDragging { get; }`, `bool IsDragMoved { get; }`, `int DraggingIndex { get; }`.
- `void Draw(Rect viewport, int count, Action<int, Rect> drawRow, Func<int, Rect, Rect>? selectionRect, Action<int>? onSelect, Action<int, int> onMove, Action onCommit, Func<int, string>? rowLabel = null, Action<Rect, int>? drawPreview = null)`.

Adaptation note (CA1305): `RowKey` uses `index.ToString(CultureInfo.InvariantCulture)` instead of `index.ToString()`. Identical result for every non-negative list index; the framework project enables `EnableNETAnalyzers`/`AnalysisLevel=latest-recommended` (Ordered Work's csproj does not), which raised CA1305 on the original spelling — same class of change as the `Contains('\n')` spelling in unit B.

Coupling removal note (Ordered Work consumer contract): the Ordered Work original called `EquipmentInventoryViewRules.MoveTargetIndex(result.SourceIndex, result.TargetIndex, result.Before, count)` from `OrderedWork.Core`. That rule is pure generic index math (`int MoveTargetIndex(int sourceIndex, int targetIndex, bool before, int count)`; returns `-1` when `count <= 0` or either index is outside `0..count-1`, otherwise `index = targetIndex + (before ? 0 : 1)`, decremented when `sourceIndex < index`, then clamped to `0..count-1`) — it holds no equipment domain types, but it lives in Ordered Work's domain-named `EquipmentInventoryViewRules` class. The framework therefore exposes the additive, default-identical `UiDragList.MoveTargetIndex` hook with the exact call-site parameter list, and keeps the identical clamped math as its private `DefaultMoveTargetIndex` fallback, so the list reorders correctly with the hook unset and behaves byte-for-byte like the Ordered Work original either way. A Core helper port was not taken: it would require a new file under `Source/Core/` outside this unit's edit surfaces, and the rule already exists in Ordered Work. Ordered Work restores explicit coupling (optional, behavior-neutral) with one assignment at startup:

```csharp
UiDragList.MoveTargetIndex = EquipmentInventoryViewRules.MoveTargetIndex;
```

Slice 2 unit D validation: `WorkGridScrollView`, `UiScrollPane` and `UiDragList` are RimWorld-bound IMGUI helpers (`Rect`/`Vector2`/`Event`/`Mouse`/`Widgets`/`GUI`/`TooltipHandler`/`GUI.BeginGroup`), so the same pure-test applicability exception as units B-C applies; verification surface is the framework Release build (0 warnings / 0 errors), pure tests 17/17 (11 behavior tests + 6 contract guards), `scripts/verify.ps1` exit 0, and a line-by-line diff against the Ordered Work originals confirming the only non-namespace differences are the accessibility widenings above, the `MoveTargetIndex` hook with its default fallback, and the `CultureInfo.InvariantCulture` spelling.

