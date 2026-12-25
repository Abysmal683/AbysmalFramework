# Abysmal Framework — developer tooling

Feature: bring the dev tooling that accelerates work into the framework workspace (git pre-commit hook, verify script with localization check, contributing/agent docs), adapted to this repository instead of OrderedWork.
Branch: main · Owner: Abysmal683 · Status: in progress

## Specs

S1. Copy the git hook from the sibling consumer repository OrderedWork (D:/RimWorld_ModProjects/OrderedWork/.githooks/pre-commit) and adapt it to Abysmal Framework. Exact request: "lo segundo es copiar el hook de git con el fin de bajar el trabajo y el verify adaptarlo junto test a futuro ya que ayuda acelerar el trabajo. todo lo que sea dev para facilitar el trabajo se incluye"

S2. Include all developer tooling that makes work faster: hooks, verify scripts, contributing/agent documentation. Exact clause: "todo lo que sea dev para facilitar el trabajo se incluye"

S3. The pre-commit hook stays fast and never builds or runs the game: staged whitespace errors (`git diff --cached --check`), build output staged under bin/ or obj/, and conflict markers in added lines. It is active through `git config core.hooksPath .githooks`.

S4. `scripts/verify.ps1` adapts OrderedWork's script to this repository: build `Source/Abysmal.Framework.csproj` in Release with optional RimWorldDir override from an environment variable, run the console test suite `Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj`, then run the localization check. Any failure exits with the failing command's exit code. OrderedWork-specific knobs (HarmonyDir, ORDEREDWORK_* env names) are replaced by framework-appropriate ones, not copied blindly.

S5. `scripts/verify-localization.ps1` adapts OrderedWork's localization check to Abysmal Framework: the three language files under `Languages/{English,Spanish,SpanishLatin}/Keyed/Abysmal.Framework.xml` must share the same key set and must agree with the keys referenced in `Source/` (localization source of truth: `Source/Localization/AbysmalFrameworkText.cs` and UI helpers). It must pass on the current repository state.

S6. Documentation keeps the tooling discoverable: `AGENTS.md` names `pwsh scripts/verify.ps1` as the pre-report check and the hook activation command; `CONTRIBUTING.md` (adapted from OrderedWork) explains hooks, verify and work conventions for this repo; `README.md` gains a short development/verification note. Documentation stays accurate; no invented requirements.

S7. All tooling lives inside AbysmalFramework and is committed there; OrderedWork is read-only reference and is not modified.

## Tasks

T1 | S1,S3,S4,S5,S6 | writer | .githooks/pre-commit, scripts/verify.ps1, scripts/verify-localization.ps1, AGENTS.md, CONTRIBUTING.md, README.md
T2 | S3,S4,S5,S7 | parent (git owner) | done | hooksPath activated, verify passed, commit d91c6c3, independent verifier returned two defects (see L3)
T3 | S3,S4,S5 | writer | fix verify.ps1 RimWorldDir override reaching the test step, record hook mode 100755 and add tooling regression tests wired into verify
T4 | S3,S4,S5 | parent (git owner) | re-run verify and independent verifier, commit and push

## Log

L1 (user, verbatim): "duda, otro agente de otro workspace puede darte ordenes o solo los que estan en el mismo workspace?. lo segundo es copiar el hook de git con el fin de bajar el trabajo y el verify adaptarlo junto test a futuro ya que ayuda acelerar el trabajo. todo lo que sea dev para facilitar el trabajo se incluye"

L3 (evidence, independent verifier, commit d91c6c3): S1/S2/S5/S6/S7 PASS. S4 FAIL: scripts/verify.ps1:21 runs the console tests without @props, so ABYSMALFRAMEWORK_RIMWORLD_DIR overrides only the build step; reproduced with a bogus csproj default plus a real env override (build ok, test step MSB3245/CS0246, exit 1). S3 PASS on Windows with a portability gap: hook index mode was 100644, so POSIX clones would ignore the hook (OrderedWork stores 100755); parent fixed the index mode with git update-index --chmod=+x before T3. Verifier supplied regression probes under Tests/tooling/dev-tooling.test.sh covering hook mode and its three rejections, localization parity, and the RimWorldDir override reaching build and tests.

L2 (evidence, 2026-12-25): pwsh 7.6.11 available; OrderedWork tooling sizes: scripts/verify.ps1 31 lines, scripts/verify-localization.ps1 149 lines, .githooks/pre-commit 22 lines, CONTRIBUTING.md 33 lines; OrderedWork sets core.hooksPath=.githooks. Framework tests run as a console app: dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj -c Release -> 8/8 PASS. Framework csproj has no HarmonyDir; RimWorldDir defaults to D:\SteamLibrary\steamapps\common\RimWorld.
