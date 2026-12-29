# Steam Workshop raw captures

## Purpose

This folder is the drop workspace for raw, unannotated captures that feed the Steam Workshop page
presentation. Composed publish-ready images are built later and land in `docs/steam/final/`.

Nothing in this folder is mod content, and nothing in this folder ships in the mod.

## Before you capture (session setup)

- Window resolution: 1920x1080 (2560x1440 preferred when the monitor allows).
- UI Scale: 1.0-1.25.
- Game language: English (captures showing localized text are fine if clearly labeled).
- Disable the learning helper, tutorial popups and notifications.
- Dev mode off when capturing.
- Capture while the game is paused, in daylight.
- Use a throwaway colony, never the main save.
- Capture at native resolution and crop later, never upscale.

## File naming

- Still images: `NN-shot-name.png` (JPEG only if PNG is unavailable).
- One capture per file, no annotations, no collages.

## Needed captures (artwork not ready)

Only needed if the preview and icon artwork cannot be produced without captures:

- `01-mod-list.png` — the RimWorld mod list showing **Abysmal Framework** loaded before a mod
  that depends on it (for example Ordered Work), with the dependency order visible.
- `02-framework-error.png` — a frame showing a framework error string in a dialog: a save-name
  field showing one of the `Abysmal.Framework.Name.Error.*` messages (for example "Enter a name."
  or "That name is reserved by the system.") with the field and disabled confirm action visible.
- `03-inline-error.png` (optional) — close crop of the same error message for an inline image.

## Where the outputs go

- Composed images land in `docs/steam/final/` (see `../final/README.md` for expected paths).
- The Workshop item preview is `About/Preview.png` at 512x512; changing it requires re-uploading
  the mod.
- The in-game mod list icon is a separate `About/ModIcon.png` at 32x32.
- Both files are pending owner artwork.

## Exclusions

- Never include this folder in a Steam Workshop upload: exclude `docs/`, `Source/`, `Tests/`,
  `scripts/` and `odd/` from the uploaded package.
- Do not include saves, personal data or local file paths in captures.
