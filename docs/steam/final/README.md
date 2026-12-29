# Steam Workshop final assets — Abysmal Framework

Composed, publish-ready images for the Steam Workshop page. Built locally from the raw captures in
`docs/steam/raw/`; the raw captures stay untracked and are never edited.

## Status

Nothing is present in this folder yet. All publish-ready assets are pending, waiting on owner
artwork or optional captures.

## Expected paths

| Path | Size | Status | Notes |
|---|---|---|---|
| `docs/steam/final/Preview.png` | 512x512 | pending | Workshop item preview; same file copied to `About/Preview.png`. Changing it requires re-uploading the mod. |
| `docs/steam/final/ModIcon.png` | 32x32 | pending | In-game mod list icon; same file copied to `About/ModIcon.png`. |
| `docs/steam/final/inline/` | 640 px wide | optional | Inline description captures used by `docs/steam/mod-page.md`; add only if the page copy references them. |

## Notes

- `About/Preview.png` and `About/ModIcon.png` do not exist in the repository yet; both are owner
  artwork decisions.
- Raw captures do not belong in this folder when they have no composed use; they stay in
  `docs/steam/raw/` untracked.
- Never ship `docs/` in a Workshop upload.
- Change notes and the current version (0.2.0) come from the repository root `CHANGELOG.md`; copy
  them into the Workshop change notes instead of duplicating them here.
