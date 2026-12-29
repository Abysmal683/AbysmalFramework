# Steam Workshop publication workspace — Abysmal Framework

Groundwork for publishing Abysmal Framework on the Steam Workshop. Nothing is uploaded to Steam
without explicit owner authorization, and no file outside this folder is published.

## What lives here

| Path | Tracked | Contents |
|---|---|---|
| `mod-page.md` | yes | Paste-ready Steam Workshop page copy in English (Steam BBCode, under 8000 bytes), mod-first order, credits and transparency last. |
| `raw/` | only `.gitignore` and `README.md` | Capture drop workspace for raw screenshots; every other file is ignored by `raw/.gitignore` and never committed. |
| `final/` | yes | Publish-ready composed assets (gallery, inline captures, preview, icon); see `final/README.md`. |

## Upload rule

Never upload `docs/`, `Source/`, `Tests/`, `scripts/` or `odd/` to the Workshop. The uploaded
package is the mod folder only: `About/`, `Languages/`, `Assemblies/` and `LICENSE`. Raw captures
in `raw/` are reference material, never mod content, and are never shipped.

## Pending assets (owner artwork)

| Asset | Size | Status |
|---|---|---|
| `About/Preview.png` | 512x512 | pending; owner artwork |
| `About/ModIcon.png` | 32x32 | pending; owner artwork |

`About/Preview.png` is the Workshop item preview thumbnail; changing it later requires re-uploading
the mod. Neither file exists in `About/` yet.

## References

- Standalone install how-to: `docs/how-to/install.md` in the repository.
- Feature/task record: `odd/tasks/steam-publication-prep.md`.
