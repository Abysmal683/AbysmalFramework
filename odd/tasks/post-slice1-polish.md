# Abysmal Framework — post-slice-1 polish

Feature: close the two facts found after the slice 1 migration closed with the owner's in-game validation — the startup warning about the framework About.xml lacking downloadUrl and the framework docs still describing the pre-migration state.
Branch: main · Owner: Abysmal683 · Status: done

## Specs

S1. Owner instruction (verbatim): "vale procede los ajustes que necesites aqui, y manda lo que aun falte a tu compañero, para que proceda apenas tenga oportunidad, y te cree otr ocompañero pero en este workspace, dale el contexto para empezar preparar el terreno para subir a steam, como referencia, el workspace tiene un agente enfocado a la publicacion que ya casi termina."

S2. Startup warning found in the RimWorld log (2026-12-28, Player.log line 289): "Mod Ordered Work dependency (Abysmal683.AbysmalFramework) needs to have <downloadUrl> and/or <steamWorkshopUrl> specified." The framework About/About.xml must carry a downloadUrl pointing at the public repository; packageId, name, author and modVersion stay unchanged.

S3. Framework docs describe the post-migration state truthfully: public repository URL present, OrderedWork consumes slice 1 (T1-T5 closed 2026-12-28), slice 2 still pending. No stale "paused" or "files were not edited" claims.

S4. The installed copy at D:\SteamLibrary\steamapps\common\RimWorld\Mods\AbysmalFramework is re-synced from a fresh Release build so its About.xml and DLL match the repo.

S5. OrderedWork files are not modified from this workspace.

## Tasks

T1 | S2,S3 | writer | done | About/About.xml +downloadUrl (line 11), README.md +6/-4 lines (public repo URL, post-migration state)
T2 | S4 | parent | done | Release 0 errors, 8/8 tests, About+Assemblies+Languages+docs synced to Mods/AbysmalFramework, DLL hash 62e19a81 matches deployed

## Log

L1 (user, verbatim): "vale procede los ajustes que necesites aqui, y manda lo que aun falte a tu compañero, para que proceda apenas tenga oportunidad, y te cree otr ocompañero pero en este workspace, dale el contexto para empezar preparar el terreno para subir a steam, como referencia, el workspace tiene un agente enfocado a la publicacion que ya casi termina."

L2 (evidence, 2026-12-28, coordinator read of Player.log): 0 exceptions, 0 assembly/missing-dependency failures; load order lists Abysmal683.AbysmalFramework (line 910) before Abysmal683.OrderedWork (line 922); one WARN at line 289 about missing downloadUrl/steamWorkshopUrl on the framework About.xml. Installed framework DLL hash 4305d624... vs repo build 62e19a81... (same source, rebuilt by OrderedWork verify.ps1).

L3 (evidence, T2, 2026-12-28): `dotnet build Source/Abysmal.Framework.csproj -c Release` 0 errors; `dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj -c Release` -> All Abysmal Framework tests passed.; deployed About.xml line 11 <downloadUrl>https://github.com/Abysmal683/AbysmalFramework</downloadUrl>; sha256 of Assemblies/Abysmal.Framework.dll equals the deployed copy (62e19a81e50c0d5d...). Framework README reconciled to the post-migration state. Steam publication groundwork documented separately in odd/tasks/steam-publication-prep.md.
