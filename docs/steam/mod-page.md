# Steam Workshop page copy — Abysmal Framework

> Paste-ready copy for the Steam Workshop page. Paste only the `text` blocks below (Steam BBCode); never paste this guidance. The whole description must stay under 8000 bytes.

## Page order

1. `[h2]Abysmal Framework[/h2]` title and one-line pitch.
2. Three bullets.
3. What it provides (slice 1 + slice 2): Core helpers, UI layout leaf types, scroll and drag UI helpers, localization keys, tests.
4. Install.
5. Using it from another mod.
6. Development status.
7. Links.
8. Credits and transparency (last).

Rule: nothing about licences, credits, AI assistance or disclaimers appears before "Links".

## Title and pitch

```text
[h2]Abysmal Framework[/h2]
Shared library for Abysmal mods: reusable UI leaf types and RimWorld-free file, name and JSON helpers. It contains no gameplay rules of its own.
```

## Three bullets

```text
[list][*]Pure Core helpers for atomic JSON records, save-name validation and cleanup paths, with no RimWorld or Unity references.
[*]UI leaf types for layout spacing, colors, borders, name fields and validation, plus scroll and drag UI helpers.
[*]One shared DLL: dependent mods declare a dependency instead of bundling their own copy.[/list]
```

## What it provides (slice 1 + slice 2)

```text
[h2]What it provides[/h2]
[b]Core[/b] (Abysmal.Framework.Core):
[list][*]AtomicJsonRecordStore — atomic JSON record store with backup, schema bounds and normalize hooks.
[*]SaveNameRules, SaveNameValidation, SaveNameError — exact save-name validation.
[*]CleanupPathRules and CleanupNameRules — fixed path validation and collision-free backup timestamps.
[*]LibraryRowRules — name, date and tooltip row formatting.
[*]UiScrollRules — scroll axis, wheel step, clamping, wheel-owner resolution, viewport gutters and thumb geometry rules.[/list]
[b]UI layout leaf types[/b] (Abysmal.Framework.UI.Layout):
[list][*]UiSpacing — shared spacing, sizing, column and control constants.
[*]UiColors — shared color tokens.
[*]UiBorder, UiBorderStyle, UiBorderLayer, UiBorderPrecedence — border thickness and precedence.
[*]UiValidation / SaveNameFieldRules, UiNameField and UiText — name field, validation state and text helper.
[*]UiInset — inset rectangle helpers.[/list]
[b]Scroll and drag UI helpers[/b] (Abysmal.Framework.UI.Layout):
[list][*]UiScrollPane, WorkGridScrollView — shared scroll pane layout, tracks, thumbs and wheel handling.
[*]UiDragState, UiDragResult, UiDragTarget — drag lifecycle and target tracking.
[*]UiDragGhost, UiDragMidpoint, UiDragGap, UiDragCardLayout, UiDragLane, UiDragCardGesture, UiDragPaintGesture, UiCardPreview — drag ghost, gap, card layout and preview rules.
[*]UiDragList, UiDragPriority, UiDragToggle — drag-reorder list, block priority and toggle drag.
[*]UiKeyBindings — key binding helpers for multi-select and horizontal scroll.[/list]
[b]Localization:[/b] five Abysmal.Framework.Name.Error.* keys (Empty, ControlCharacter, InvalidCharacter, ReservedDeviceName, TrailingDotOrSpace) with English, Spanish and Spanish (Latin America) parity.
[b]Tests:[/b] 17 pure tests (11 covering the Core helpers, UI validation and UiScrollRules, plus 6 file-based contract guards for About identity, RimWorld-free Core, localization parity, csproj invariants, slice 2 surface and no OrderedWork references), run without the game assemblies.
```

## Install

```text
[h2]Install[/h2]
[list][*]Requires RimWorld 1.7.
[*]Build once in Release from the repository: dotnet build Source/Abysmal.Framework.csproj -c Release writes Assemblies/Abysmal.Framework.dll.
[*]Copy the package folder (About/, Assemblies/, Languages/ and LICENSE only) to RimWorld/Mods/AbysmalFramework.
[*]Enable Abysmal Framework in the mod list before any mod that depends on it.[/list]
```

## Using it from another mod

```text
[h2]Using it from another mod[/h2]
Dependent mods declare modDependencies and loadAfter on Abysmal683.AbysmalFramework in their About/About.xml, and must not bundle a duplicate Abysmal.Framework.dll. Abysmal Framework itself has no modDependencies; it loads after Ludeon.RimWorld. The slice-1 public API is frozen and later slices stay additive.
```

## Development status

```text
[h2]Development status[/h2]
Version 0.2.0. Slice 1 (version 0.1.0) Core helpers and UI layout leaf types are implemented and already consumed by an Abysmal mod. Slice 2 (version 0.2.0) shipped the layout constants, scroll helpers (UiScrollRules, UiScrollPane, WorkGridScrollView) and drag helpers (UiDragGhost, UiDragState, UiDragPriority, UiDragToggle, UiDragList), plus UiInset and UiKeyBindings. Version change notes are kept in CHANGELOG.md in the repository.
```

## Links

```text
[h2]Links[/h2]
[url=https://github.com/Abysmal683/AbysmalFramework]Source code, issues and full history[/url]
```

## Credits and transparency (end of page)

```text
[h2]Credits and transparency[/h2]
[list][*]Author: Abysmal683. MIT licence for code and assets.
[*]Built by Abysmal683 with AI assistance (el Gentleman, Organic Driven Development: specification-first tasks, test-first changes and a verification suite); every decision and review is the maintainer's.
[*]A library only: no gameplay rules, no items, buildings or creatures.
[*]It does not bundle third-party code, DLLs or assets, and dependent mods do not bundle a copy of this DLL.
[*]No telemetry, no network access, no runtime downloads.
[*]Verify it yourself: read the repository history and run pwsh scripts/verify.ps1.
[*]Issues and pull requests are welcome under CONTRIBUTING.md.
[*]Feedback, bug reports and ideas to improve this library are welcome: comment on this page or open an issue at https://github.com/Abysmal683/AbysmalFramework/issues.[/list]
```

## Byte budget

| Block | Estimated bytes |
|---|---:|
| Title and pitch | 200 |
| Three bullets | 330 |
| What it provides | 2,150 |
| Install | 480 |
| Using it from another mod | 400 |
| Development status | 470 |
| Links | 130 |
| Credits and transparency | 980 |
| **Total** | **about 4,850 of the 8,000-byte description limit** |

## BBCode note

Steam renders Steam BBCode, not Markdown: headings are `[h2]...[/h2]`, links are `[url=URL]text[/url]`, bullet lists are `[list][*]item[/list]`. The 8000-byte limit counts BBCode tags.
