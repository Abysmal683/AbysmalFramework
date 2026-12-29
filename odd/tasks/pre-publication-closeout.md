# Abysmal Framework — pre-publication closeout

Feature: close the gaps that block a trustworthy Steam Workshop publication of Abysmal Framework: reconcile every statement with the slice 1+2 reality, add contract guard tests that demonstrate reliability, and prepare version + change notes.
Branch: main · Owner: Abysmal683 · Status: done

## Specs

S1. Owner instruction (verbatim): "que te falta para publicar, task pendientes y observaciones. debemos demostrar fiabilidad y que estan relacionados de buena manera."

S2. Docs match reality after slice 2 (9 new files, tests 8 -> 11): README status/log, API.md section 5 evidence, About.xml description, docs/steam/mod-page.md (currently says slice 2 planned and not started) and docs/how-to counts.

S3. Reliability demonstrated by automated contract guard tests in the pure test project (file-based, no RimWorld assemblies), at minimum: About.xml identity (packageId Abysmal683.AbysmalFramework, name Abysmal Framework, author Abysmal683, downloadUrl present, supportedVersions 1.7, modVersion non-empty); Core stays RimWorld-free (Source/Core has no Verse/RimWorld/UnityEngine using or type references); localization parity (the 5 Abysmal.Framework.Name.Error.* keys present once in all 3 language files); csproj invariants (OutputPath ..\Assemblies, no private RimWorld assembly copy); every slice-2 source file exists and declares the expected Abysmal.Framework.* namespace; no OrderedWork reference in Source.

S4. Version + change notes: CHANGELOG.md at the repo root with 0.1.0 (slice 1) and 0.2.0 (slice 2) entries; About.xml modVersion 0.2.0; docs/steam/mod-page.md describes slice 1 + slice 2 as shipped and drops "not started".

S5. Owner-only publication steps stay open: About/Preview.png 512x512, About/ModIcon.png 32x32, Workshop upload, git tag and GitHub release.

S6. No OrderedWork file is modified.

## Tasks

T1 | S2,S4 | writer | done | About.xml 0.2.0 + scroll/drag description; CHANGELOG.md (0.1.0, 0.2.0); README status/log 11/11 + CHANGELOG link; API.md section 5 11/11; docs/steam/mod-page.md 5825 bytes with slice 2 shipped; docs/steam/final/README.md change-notes note
T2 | S3 | writer | done | 6 pure contract guard tests in Tests/Abysmal.Framework.Tests/Program.cs (About identity, Core RimWorld-free scan, localization parity, csproj invariants, slice 2 surface, no OrderedWork tokens); suite 11 -> 17
T3 | S2,S3 | parent | done | build 0/0, 17/17 tests, verify.ps1 exit 0, committed and pushed, Mods/AbysmalFramework re-synced
T4 | S2 | writer | done | 11 -> 17 counts fixed in README/API.md s5/s6, CHANGELOG 0.2.0, docs/steam/mod-page.md (6046 bytes); package wording = About/, Assemblies/, Languages/, LICENSE in install.md, develop.md and mod-page Install
T5 | S2 | parent | done | Release rebuilt, Mods/AbysmalFramework trimmed to the exact upload package (9 files: About.xml, Preview.png, ModIcon.png, Abysmal.Framework.dll + pdb, 3 language XMLs, LICENSE), hashes match repo, verify.ps1 exit 0, committed and pushed

## Log

L1 (user, verbatim): "que te falta para publicar, task pendientes y observaciones. debemos demostrar fiabilidad y que estan relacionados de buena manera."

L5 (evidence, T5, 2026-12-29): after the docs commit the installed Mods/AbysmalFramework holds exactly About/{About.xml,Preview.png,ModIcon.png}, Assemblies/{Abysmal.Framework.dll,Abysmal.Framework.pdb}, Languages/{English,Spanish,SpanishLatin}/Keyed/Abysmal.Framework.xml and LICENSE; sha256 equal to the repo build; docs/, README.md, CONTRIBUTING.md and CHANGELOG.md removed from the installed copy; tests 17/17; verify.ps1 exit 0.

L4 (evidence, pre-upload audit, 2026-12-29): docs drift found — README.md:3, API.md:129, CHANGELOG.md, docs/steam/mod-page.md:56 say 11 tests while the suite is 17 after the 6 contract guards; docs/steam/README.md upload rule says the package is About/, Languages/, Assemblies/ and LICENSE, but Mods/AbysmalFramework also carries docs/, README.md, CONTRIBUTING.md, CHANGELOG.md; repo and deployed DLL hashes differ (non-reproducible build hash: 7569c302 vs 8c0610b9) so the parent rebuilds and re-syncs.

L3 (evidence, T1-T3, 2026-12-28): About.xml XML well-formed and modVersion 0.2.0; docs/steam/mod-page.md 5825 bytes (< 8000); grep for stale "8/8|8 PASS|slice 2 not started" in edited docs = 0 matches; test suite 17/17 PASS; verify.ps1 exit 0 (Release 0/0, 17 console tests, localization 3x5 keys, 12 tooling probes); CHANGELOG.md added.

L2 (evidence, 2026-12-28): About/ contains only About.xml (no Preview.png/ModIcon.png); no CHANGELOG.md; no git tags and no GitHub releases; README.md:3 and API.md:129 still say 8/8 tests and slice 2 not started; docs/steam/mod-page.md:72 says slice 2 planned and not started; tests are 11/11 after slice 2; verify.ps1 exit 0.
