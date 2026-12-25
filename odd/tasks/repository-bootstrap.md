# Abysmal Framework — repository bootstrap

Feature: stand up version control and a public GitHub repository for the Abysmal Framework workspace so framework work happens here, not inside OrderedWork.
Branch: main · Owner: Abysmal683 · Status: in progress

## Specs

S1. The AbysmalFramework workspace becomes a Git repository with a public GitHub remote owned by Abysmal683.
Exact request: "dato, aqui se debe elevantar un git y un github publico"

S2. Purpose of the split (framing request verbatim): "comprueba la estructura del proyecto. con el fin de enfocar el desarrollo desde este workspace sin seguir contaminando el de OrderedWork, pero ayudandose mutuamente para el objectivo de crear este framework para otros mods futuro"

S3. Repository hygiene mirrors the sibling consumer repository OrderedWork (D:/RimWorld_ModProjects/OrderedWork) so both workspaces stay consistent:
- `.gitignore`: bin/, obj/, .vs/, *.user, *.suo, *.pdb, *.cache, Thumbs.db, desktop.ini, Assemblies/, .codegraph/, .atl/
- `.gitattributes`: `* text=auto eol=lf`, binaries (png/jpg/jpeg/dll/pdb/zip/7z/rar), PowerShell/bat/cmd as crlf
- `.editorconfig`: root, utf-8, lf, final newline, trim trailing whitespace, C# 4 spaces
- `LICENSE`: MIT, "Copyright (c) 2026 Abysmal683" (same as OrderedWork LICENSE)
- `AGENTS.md`: framework agent entrypoint (scope: shared infrastructure for Abysmal mods; no gameplay rules; RimWorld-free Core; accurate build and test commands)

S4. Nothing generated or local is committed: build outputs (Source/obj, Source/bin, Tests/.../bin|obj), the compiled Assemblies/ folder, and agent tooling caches (.atl/, .codegraph/).

S5. The public repository is Abysmal683/AbysmalFramework on github.com, public visibility, created over SSH with `gh repo create`, initial commit pushed to branch `main`.

S6. No file outside AbysmalFramework is modified by this feature; OrderedWork is only read as a convention reference.

## Tasks

T1 | S3,S4 | writer | files: .gitignore, .gitattributes, .editorconfig, LICENSE, AGENTS.md at workspace root
T2 | S1,S5,S6 | parent (git owner) | git init -b main, initial commit, gh repo create --public --push, verify remote and tracked file list

## Log

L1 (user, verbatim): "comprueba la estructura del proyecto. con el fin de enfocar el desarrollo desde este workspace sin seguir contaminando el de OrderedWork, pero ayudandose mutuamente para el objectivo de crear este framework para otros mods futuro"

L2 (user, verbatim): "dato, aqui se debe elevantar un git y un github publico"

L3 (evidence, 2026-12-25): gh auth logged in as Abysmal683 (ssh protocol, repo scope); sibling remote git@github.com:Abysmal683/OrderedWork.git (public); OrderedWork .gitignore ignores Assemblies/ and .atl/; workspace has no .git yet and contains build outputs under Source/obj and Tests/Abysmal.Framework.Tests/{bin,obj}.
