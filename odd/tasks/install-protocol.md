# Abysmal Framework — install and development protocol

Feature: adopt OrderedWork's install method for the framework — a documented manual copy of the mod folder into `RimWorld/Mods/<Folder>` — and document how to build, verify and deploy, so the framework mod can be installed and active before opening the game.
Branch: main · Owner: Abysmal683 · Status: done (commit includes docs/how-to/install.md, docs/how-to/develop.md and the deployed mod copy)

## Specs

S1. Apply the sibling repository's method. Exact request: "aplica el mismo metodo que ordenerwork."

S2. Evidence of that method (D:/RimWorld_ModProjects/OrderedWork, 2026-12-25): `RimWorld/Mods/OrderedWork` is a plain directory copy (Attributes Directory, no LinkType/Target — not a junction or symlink); `scripts/` has no deploy script (only verify.ps1 and verify-localization.ps1); the only install procedure is `docs/how-to/install.md`: copy the mod folder to `RimWorld/Mods/<Folder>`, enable it in the mod list, back up the save. `CONTRIBUTING.md` has no install instructions. Therefore the framework mirrors a documented manual copy, NOT a new deploy script and NOT a junction.

S3. Framework documentation mirrors OrderedWork's docs shape: `docs/how-to/install.md` and `docs/how-to/develop.md` (same front-matter keys as the sibling docs where they still make sense; do not invent a commit hash for `verified`).

S4. `docs/how-to/install.md` states, accurately for this repo: build first with `dotnet build Source/Abysmal.Framework.csproj -c Release` (the built `Assemblies/` folder is git-ignored, so a fresh clone has no DLL); copy this folder to `RimWorld/Mods/AbysmalFramework`; enable `Abysmal Framework` in the mod list before the mods that depend on it. Consumer rule: dependents declare `modDependencies` plus `loadAfter` on `Abysmal683.AbysmalFramework` and never bundle a duplicate `Abysmal.Framework.dll`.

S5. `docs/how-to/develop.md` states the build, console test, verification and hook commands that exist in this repo (`dotnet build Source/Abysmal.Framework.csproj`, `dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj -c Release`, `pwsh scripts/verify.ps1`, `git config core.hooksPath .githooks`, optional `ABYSMALFRAMEWORK_RIMWORLD_DIR` override) and the deploy step (build, then copy the folder into `RimWorld/Mods/AbysmalFramework`).

S6. README.md and AGENTS.md point to the new docs where they already talk about install/verification; no unrelated content is rewritten.

S7. The framework mod is installed once with the same manual copy: the built `Assemblies/Abysmal.Framework.dll` (plus pdb), `About/About.xml` and `Languages/` land in `D:\SteamLibrary\steamapps\common\RimWorld\Mods\AbysmalFramework` so the mod is active before opening the game. No OrderedWork file is modified by this feature.

## Tasks

T1 | S3,S4,S5,S6 | writer | done | docs/how-to/install.md (31 lines), docs/how-to/develop.md (46 lines), README.md pointer, AGENTS.md pointer
T2 | S1,S2,S7 | parent | done | Release build, mod folder copied to RimWorld/Mods/AbysmalFramework, hashes match, committed and pushed

## Log

L1 (user, verbatim): "vale acceptable siempre y cuando no carguemos un problema. cual seria el plan y las secciones a traerte, ademas ya tienes el protocolo esperado para instalar una copia dll? para asi activarla antes de abrir el juego."

L2 (user, verbatim): "aplica el mismo metodo que ordenerwork."

L3 (evidence, 2026-12-25): OrderedWork Mods/OrderedWork is a plain copy; OrderedWork scripts/ holds only verify.ps1 and verify-localization.ps1; its docs/how-to/install.md is the only install procedure; Mods directory has no AbysmalFramework folder yet.

L4 (evidence, T2): dotnet build Source/Abysmal.Framework.csproj -c Release -> 0 warnings, 0 errors; copied About, Assemblies, Languages, docs, README.md, LICENSE, CONTRIBUTING.md into D:\SteamLibrary\steamapps\common\RimWorld\Mods\AbysmalFramework; sha256 of Assemblies/Abysmal.Framework.dll equals the deployed copy (4305d6249ec3d191ef20c5682ef86997deb5ab50576e4269103169ff3e8efaf3); deployed About.xml packageId is Abysmal683.AbysmalFramework. Deploy is the manual folder copy OrderedWork uses; nothing in OrderedWork was modified.
