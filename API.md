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
- Pure tests: 8/8 PASS in `Tests/Abysmal.Framework.Tests` (SaveNameRules, SaveNameFieldRules new error keys, AtomicJsonRecordStore roundtrip/backup/schema/LoadAll, CleanupPathRules, CleanupNameRules, LibraryRowRules).
- Localization parity: 5/5/5 keys EN/ES/ESLat.
- No Ordered Work files were edited when creating this slice; migration/dependency refactor and removing duplicates/moved keys belong to the Ordered Work session.

## 6. Slice 2 additions — layout constants (unit A, additive)

Ported verbatim from Ordered Work (identical type names and members; namespace move only). Nothing in section 1-2 changes.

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

Slice 2 unit A validation: `dotnet build Source/Abysmal.Framework.csproj -c Release` 0 warnings / 0 errors; pure tests 11/11 PASS (8 slice 1 + 3 new `UiScrollRules` cases). `UiInset`/`UiKeyBindings` are RimWorld-bound UI helpers and are covered by the framework build rather than the pure test project.

