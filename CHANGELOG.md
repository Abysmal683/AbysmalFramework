# Changelog

All notable changes to Abysmal Framework are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-28

Slice 2 extraction from Ordered Work; additive, with the slice 1 public API unchanged.
Published on the Steam Workshop on 2026-12-29 (item `3865877972`).

### Added

- Layout constants and helpers: `UiScrollRules` (Core, RimWorld-free), `UiInset`, `UiKeyBindings`.
- Drag helpers: `UiDragGhost` (with `UiDragMidpoint`, `UiDragGap`, `UiDragCardLayout`, `UiDragLane`, `UiDragCardGesture`, `UiDragPaintGesture`, `UiCardPreview`), `UiDragState`, `UiDragPriority`, `UiDragToggle`, `UiDragList`.
- Scroll helpers: `UiScrollPane`, `WorkGridScrollView`.
- Additive coupling hooks, all default-identical when unset: `UiDragGhost.DestinationBodyProvider`, `UiDragGhost.WorkControlDestinationBodyProvider`, `UiDragState.Log`, `UiDragList.MoveTargetIndex`.
- Accessibility widenings from `internal` to `public` so dependent mods can consume the types across the assembly boundary: `UiKeyBindings`, `UiScrollPane`, `WorkGridScrollView`.
- Pure tests: three `UiScrollRules` cases added (suite 8 -> 11), plus six file-based contract guards (About.xml identity, Source/Core RimWorld-free scan, localization parity, csproj invariants, slice 2 surface, no OrderedWork references in Source), taking the pure suite from 8 to 17 cases (all passing).

### Fixed

- `About/About.xml` uses the valid top-level `<url>` element for the repository link instead of the invalid top-level `<downloadUrl>` (RimWorld logged `XML error: <downloadUrl>... doesn't correspond to any field in type ModMetaDataInternal`); `downloadUrl`/`steamWorkshopUrl` are only valid inside `modDependencies` entries.

## [0.1.0] - 2026-12-25

### Added

- Initial scaffold: `About/About.xml`, `Source/Abysmal.Framework.csproj` building `Abysmal.Framework.dll`.
- RimWorld-free Core helpers: `AtomicJsonRecordStore<T>`, `SaveNameRules` / `SaveNameValidation` / `SaveNameError`, `CleanupPathRules`, `CleanupNameRules`, `LibraryRowRules`.
- UI layout leaf types: `UiSpacing`, `UiColors`, `UiBorder` / `UiBorderStyle` / `UiBorderLayer` / `UiBorderPrecedence`, `SaveNameFieldState` / `SaveNameFieldRules`, `UiNameField`, `UiText`.
- Five localization keys `Abysmal.Framework.Name.Error.*` with English, Spanish and Spanish (Latin America) parity.
- Pure test project `Tests/Abysmal.Framework.Tests` covering 8 cases (all passing).
