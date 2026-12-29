---
title: develop
owner: TBD
sources:
  - docs/how-to/develop.md
status: current
---

# How to build and test

Last reviewed: **2026-12-25**.

## Build and test

```
dotnet build Source/Abysmal.Framework.csproj
dotnet build Source/Abysmal.Framework.csproj -c Release
dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj -c Release
```

## Verify before reporting

```
pwsh scripts/verify.ps1
```

Runs the Release build, the console tests, the localization parity check (`scripts/verify-localization.ps1`) and the tooling regression suite (`sh Tests/tooling/dev-tooling.test.sh`). Pass `-SkipToolingTests` to skip the tooling suite.

`RimWorldDir` defaults to `D:\SteamLibrary\steamapps\common\RimWorld` and can be overridden with the `ABYSMALFRAMEWORK_RIMWORLD_DIR` environment variable or `-p:RimWorldDir=...`.

## Hooks

Activate the structural pre-commit hook once per clone:

```
git config core.hooksPath .githooks
```

The hook never builds or runs the game; it checks staged whitespace, staged `bin`/`obj` output and conflict markers in staged added lines.

## Deploy

1. Build Release: `dotnet build Source/Abysmal.Framework.csproj -c Release` (produces `Assemblies/Abysmal.Framework.dll`).
2. Copy the package items — `About/`, `Assemblies/`, `Languages/` and `LICENSE` — into `RimWorld/Mods/AbysmalFramework`. Those four items are the installed mod folder and the Steam Workshop upload; do not include `docs/`, `Source/`, `Tests/`, `scripts/`, `odd/`, `README.md`, `CONTRIBUTING.md` or `CHANGELOG.md`.

See [`docs/how-to/install.md`](install.md).
