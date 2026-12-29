# Abysmal Framework — agent entrypoint

Shared framework for Abysmal mods: reusable UI kit plus generic RimWorld-free
infrastructure (record stores, validation, cleanup rules). It holds no gameplay rules;
domain logic stays in each gameplay mod. Framework work belongs in this workspace, not
inside OrderedWork.

## Boundaries

- `Source/Core/` stays free of RimWorld/Unity/Verse types; pure tests run without game assemblies.
- `Source/UI/` and `Source/UI/Layout/` may reference RimWorld UI APIs.
- Read `API.md` before changing the public surface; names/signatures are frozen for dependent mods.

## Build and test

- Build: `dotnet build Source/Abysmal.Framework.csproj`
- Test: `dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj`
- Pre-report verification: `pwsh scripts/verify.ps1` (Release build, console tests, localization parity, then `sh Tests/tooling/dev-tooling.test.sh`; `ABYSMALFRAMEWORK_RIMWORLD_DIR` overrides `RimWorldDir`).
- Hook activation: `git config core.hooksPath .githooks` (structural pre-commit checks only; no build, no game).
- `RimWorldDir` defaults to `D:\SteamLibrary\steamapps\common\RimWorld`; override with `-p:RimWorldDir=...`.
- Build output goes to `Assemblies/` (ignored by git).
- How-to: `docs/how-to/develop.md` (build, test, verify, hooks, deploy) and `docs/how-to/install.md` (manual copy into `RimWorld/Mods/AbysmalFramework`).

## Conventions

- Update `API.md` and `README.md` with any contract change.
- Documentation, localization keys (EN/ES/ES-LatAm parity) and tests accompany behavior changes.
