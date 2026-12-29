---
title: install
owner: TBD
sources:
  - docs/how-to/install.md
status: current
---

# How to install

Last reviewed: **2026-12-25**.

## Build first

```
dotnet build Source/Abysmal.Framework.csproj -c Release
```

This writes `Assemblies/Abysmal.Framework.dll` (and its `.pdb`). `Assemblies/` is git-ignored, so a fresh clone has no DLL and the Release build is required before installing.

## Install

The installed mod folder and the Steam Workshop upload are the package, and the package is exactly four items: `About/`, `Assemblies/`, `Languages/` and `LICENSE`. Do not include `docs/`, `Source/`, `Tests/`, `scripts/`, `odd/`, `README.md` or `CHANGELOG.md`.

1. Copy those four items into `RimWorld/Mods/AbysmalFramework`.
2. Enable **Abysmal Framework** in RimWorld's mod list before the mods that depend on it.

The install is a plain directory copy: there is no deploy script and no junction/symlink. The sibling mod uses the same manual copy.

## For dependent mods

- Declare `modDependencies` and `loadAfter` on `Abysmal683.AbysmalFramework` in the dependent mod's `About/About.xml`.
- Never bundle a duplicate `Abysmal.Framework.dll` inside a dependent mod.
