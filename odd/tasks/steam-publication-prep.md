# Abysmal Framework — Steam Workshop publication groundwork

Feature: prepare the ground for publishing Abysmal Framework on the Steam Workshop, using the OrderedWork publication work (almost finished) as the reference method.
Branch: main · Owner: Abysmal683 · Status: prepared, pending owner go-ahead and assets

## Specs

S1. Owner instruction (verbatim): "y te cree otr ocompañero pero en este workspace, dale el contexto para empezar preparar el terreno para subir a steam, como referencia, el workspace tiene un agente enfocado a la publicacion que ya casi termina."

S2. Reference method (OrderedWork, 2026-12-28): `odd/tasks/steam-workshop-assets.md` (T1-T4 done), `docs/steam/raw/` (capture drop workspace with its own `.gitignore` = `*` except the README, raw captures untracked), `docs/steam/final/` (committed publish-ready assets: gallery 1920x1080, inline 640 px wide, Preview.png 512x512), `docs/steam/credits-and-transparency.md` (paste-ready Steam BBCode under 8000 bytes, mod-first order, credits/transparency last), `About/Preview.png` copy of the 512x512 preview.

S3. Framework-specific facts: slice 1 only (Abysmal.Framework.Core helpers + UI leaf types, 5 localization keys EN/ES/ESLat, 8 pure tests, API.md frozen); it is a library dependency of other mods (OrderedWork declares modDependencies + loadAfter on Abysmal683.AbysmalFramework); packageId Abysmal683.AbysmalFramework, author Abysmal683, modVersion 0.1.0, supportedVersions 1.7, MIT license; public repo https://github.com/Abysmal683/AbysmalFramework; About.xml already carries downloadUrl.

S4. Prep deliverables (per the reference): `About/Preview.png` (512x512) and `About/ModIcon.png` (32x32); a short library-focused Workshop page copy under 8000 bytes in `docs/steam/`; `docs/steam/raw/.gitignore` + README if a capture drop is needed; Workshop metadata (title "Abysmal Framework", tags Library/Framework, visibility, change notes for 0.1.0); statement that consumer mods loadAfter Abysmal683.AbysmalFramework and that the framework itself has no modDependencies.

S5. Publication risks from the reference: Workshop preview thumbnail is About/Preview.png (512x512) and changing it requires re-uploading the mod; never upload docs/, Source/, Tests/, scripts/, odd/ to the Workshop; raw captures are never mod content; keep page copy under 8000 bytes.

S6. Nothing is uploaded to Steam Workshop without explicit owner authorization; no OrderedWork file is modified by this feature.

S9. Owner report (verbatim, 2026-12-29): "revisa el debug, me salto algo al abrir en dev mode la seccions de mods." Log evidence: Player.log line 289/921 ERROR [Verse] XML error: <downloadUrl>https://github.com/Abysmal683/AbysmalFramework</downloadUrl> doesn't correspond to any field in type ModMetaDataInternal; line 311 WARN Mod Ordered Work dependency (Abysmal683.AbysmalFramework) needs to have <downloadUrl> and/or <steamWorkshopUrl> specified. Reference shape (workshop mod About.xml): top-level <url> is valid; <steamWorkshopUrl> and <downloadUrl> are valid only inside a <modDependencies><li> entry.

S8. Owner instruction (verbatim, 2026-12-29): "actualiza documentacion y procede con el modIcon"

S7. Owner preview brief (verbatim, 2026-12-29): "manda al otro agente de este workspace que desarrolle el preview png. puede tener en su diseno algo que represente su proposito que seria los marcos y modulos estandarizados, y si agregara una marca personal, seria mi buho que ya te subo una copia de el como referencia, pero seria simplificarlo a algo mas minimalista. la imagen de mi buho esta en steam/raw, llamado buho_sin_fondo.png"
Reference image: docs/steam/raw/buho_sin_fondo.png (owner owl artwork, untracked by raw/.gitignore).

## Tasks

T1 | S4 | writer | done | docs/steam/mod-page.md (111 lines, 4747 bytes), docs/steam/README.md, docs/steam/raw/.gitignore + README.md, docs/steam/final/README.md
T2 | S4 | owner | approve the generated Preview.png and ModIcon.png artwork before upload
T8 | S4 | writer | done | mod-page Credits and transparency now says "MIT licence for code and assets" and "Built by Abysmal683 with AI assistance (el Gentleman, Organic Driven Development: ...)", byte budget row updated, file 6108 bytes
T7 | S4,S9 | writer | done | About.xml top-level <downloadUrl> replaced by valid <url>https://github.com/Abysmal683/AbysmalFramework</url> (line 5); guard test now requires <url> and rejects top-level <downloadUrl>/<steamWorkshopUrl> (suite 17/17, RED/GREEN observed); README+CHANGELOG annotated; commit 69265e9 pushed; About.xml deployed to Mods/AbysmalFramework (0cbd12a2...)
T6 | S4,S8 | writer | done | About/ModIcon.png 32x32 RGB sRGB (2,111 bytes, sha256 dc6a274d...) + byte-identical docs/steam/final/ModIcon.png; generator docs/steam/tools/generate-preview.py now emits Preview + ModIcon in one deterministic run (16x supersample; Preview hash unchanged 387891d7...); docs/steam/README.md, final/README.md and raw/README.md refreshed (no pending artwork)
T5 | S4,S7 | writer | done | About/Preview.png 512x512 RGB sRGB (71,052 bytes, sha256 387891d7...), byte-identical copy docs/steam/final/Preview.png, generator docs/steam/tools/generate-preview.py (Pillow, deterministic), docs/steam/README.md + final/README.md status updated; design: 3x3 identical rounded cards + minimalist owl emblem (violet rim, gold eyes/beak) on an abyssal background, no text, legible at 64-128 px
T3 | S4,S5 | parent | verify Workshop upload exclusion list and page copy size; record evidence
T4 | S6 | owner | published | item 3865877972 (https://steamcommunity.com/sharedfiles/filedetails/?id=3865877972) published 2026-12-29 from RimWorld; package 9 files / 152,009 bytes; `About/PublishedFileId.txt` (`3865877972`, 10 bytes) tracked in `About/`; page Description (paste `docs/steam/mod-page.md`) and 0.2.0 change notes (`CHANGELOG.md`) still pending owner edit
T10 | S4 | cosmetic | done | docs/steam/mod-page.md Localization line drops the ".*" wildcard ("five Abysmal.Framework.Name.Error keys") because the live Steam page auto-linkified "Abysmal.Framework.Name.Error.*" into a bogus link; owner must edit the live Workshop Description (item 3865877972) and remove the ".*" after Abysmal.Framework.Name.Error
T11 | S4 | cosmetic | done | Dropping the "*" wildcard was NOT enough: Steam still auto-linkified the dotted token (linkfilter u=http://&quot;Abysmal.Framework.Name.Error&quot;) even quoted. docs/steam/mod-page.md "What it provides" now avoids any dotted identifier run: "[b]Localization:[/b] five framework name-error keys (suffixes Empty, ControlCharacter, InvalidCharacter, ReservedDeviceName, TrailingDotOrSpace) with English, Spanish and Spanish (Latin America) parity." Owner must paste this no-dots Localization line into the live Workshop Description (item 3865877972) instead of pasting the old dotted wording

## Log

L1 (user, verbatim): "y te cree otr ocompañero pero en este workspace, dale el contexto para empezar preparar el terreno para subir a steam, como referencia, el workspace tiene un agente enfocado a la publicacion que ya casi termina."

L2 (evidence, explore of OrderedWork publication work, 2026-12-28): steam-workshop-assets.md T1-T4 done, pending captures/640 px compositions/final BBCode page/commit decision; docs/steam/raw has untracked PNG captures and a self-contained .gitignore; docs/steam/final has gallery (16 PNG 1920x1080), inline (6 PNG 640 px), Preview.png 512x512 (94.7 KB) and README; docs/steam/credits-and-transparency.md is paste-ready BBCode <8000 bytes; OrderedWork About.xml has no steamWorkshopUrl/downloadUrl fields; exclusions rule (never ship docs/, Source/, Tests/, scripts/, odd/) and "preview thumbnail is About/Preview.png 512x512, changing it requires re-uploading the mod".

L6 (evidence, T7, 2026-12-29): Player.log 10:58:44 and 11:00:00 ERROR [Verse] XML error: <downloadUrl> doesn't correspond to any field in type ModMetaDataInternal; line 311 WARN Mod Ordered Work dependency (Abysmal683.AbysmalFramework) needs <downloadUrl> and/or <steamWorkshopUrl>. Workshop reference (Mehni.Numbers About.xml) shows top-level <url> and dependency-level <steamWorkshopUrl>/<downloadUrl> inside modDependencies li. Fix verified: [xml] parse ok, <url> at line 5, no direct-child downloadUrl/steamWorkshopUrl; tests 17/17; verify.ps1 exit 0. The OrderedWork-side dependency fields were relayed to the OrderedWork session; DLL copy to Mods/AbysmalFramework failed with "Device or resource busy" because RimWorld is open (source unchanged).

L5 (evidence, T6, 2026-12-29): About/ModIcon.png size (32, 32) RGB PNG with sRGB chunk; sha256 equal to docs/steam/final/ModIcon.png (dc6a274d...); About/Preview.png unchanged (387891d7...); re-running python docs/steam/tools/generate-preview.py reproduces all four hashes; grep pending in docs/steam = only the intentional "no pending owner artwork remains"; inspected icon at 32 px and upscaled; verify.ps1 exit 0.

L4 (evidence, T5, 2026-12-29): python Pillow reports About/Preview.png size (512, 512) RGB PNG with sRGB chunk; sha256 equal to docs/steam/final/Preview.png (387891d7...); re-running the generator reproduces the same hash; verify.ps1 exit 0 (build 0/0, 17 tests, localization, 12 tooling probes); inspected the render visually at 512 and 128/96/64 px thumbnails; nothing under docs/steam/raw/ tracked.

L3 (evidence, T1, 2026-12-28): docs/steam/mod-page.md 111 lines / 4747 bytes (paste-only blocks 3302 bytes, under the 8000 limit); docs/steam/README.md 33 lines, docs/steam/raw/.gitignore 3 lines (git check-ignore confirms raw PNGs ignored, .gitignore and README.md un-ignored), docs/steam/raw/README.md 49 lines, docs/steam/final/README.md 25 lines; About/Preview.png and About/ModIcon.png confirmed absent and documented as pending (T2); every cited repo path exists; no code change. Publication remains an owner decision (S6): nothing uploaded.

L7 (evidence, T4, 2026-12-29): owner uploaded Abysmal Framework to the Steam Workshop from RimWorld; item 3865877972, URL https://steamcommunity.com/sharedfiles/filedetails/?id=3865877972; published size 152,009 bytes equals the 9-file package plus the 10-byte About/PublishedFileId.txt (content 3865877972, no trailing newline); live page shows title Abysmal Framework, tags Mod + 1.7, preview present, but Description is still only the short About.xml sentence and Change Note is "[Auto-generated text]: Initial upload." — pending owner edits. `About/PublishedFileId.txt` tracked in the repo; `docs/steam/mod-page.md` gained an explicit feedback line in the last block (still under 8000 bytes); docs/steam/README.md, README.md and CHANGELOG.md record the publication.
