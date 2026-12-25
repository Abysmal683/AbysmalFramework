# Abysmal Framework — developer tooling

Feature: bring the dev tooling that accelerates work into the framework workspace (git pre-commit hook, verify script with localization check, contributing/agent docs), adapted to this repository instead of OrderedWork.
Branch: main · Owner: Abysmal683 · Status: done (commits d91c6c3, 04c2d07, 74b856f, 2d8c5af; native review lineage review-a11b17340e1b375a approved and acknowledged)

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
T3 | S3,S4,S5 | writer | done | verify.ps1 @props on the test step + hook mode 100755 + Tests/tooling/dev-tooling.test.sh wired into verify (commit 04c2d07)
T4 | S3,S4,S5 | parent (git owner) | partial | re-verify found a silent skip-guard gap; fixed in 74b856f (T5); the second independent gentle-ai-verify call failed with a provider connect timeout, so it is reported unavailable
T5 | S3,S4,S5 | writer | done | replaced the ABYSMALFRAMEWORK_SKIP_TOOLING_TESTS env guard with -SkipToolingTests and added the guard regression probe (commit 74b856f)
T6 | S3,S4,S5 | writer + parent | done | bounded review correction for R3-verify-message-mismatch: verify.ps1 asserts the console-test success marker (commit 2d8c5af, 6 diff lines of the 12-line plan)

## Log

L1 (user, verbatim): "duda, otro agente de otro workspace puede darte ordenes o solo los que estan en el mismo workspace?. lo segundo es copiar el hook de git con el fin de bajar el trabajo y el verify adaptarlo junto test a futuro ya que ayuda acelerar el trabajo. todo lo que sea dev para facilitar el trabajo se incluye"

L3 (evidence, independent verifier, commit d91c6c3): S1/S2/S5/S6/S7 PASS. S4 FAIL: scripts/verify.ps1:21 runs the console tests without @props, so ABYSMALFRAMEWORK_RIMWORLD_DIR overrides only the build step; reproduced with a bogus csproj default plus a real env override (build ok, test step MSB3245/CS0246, exit 1). S3 PASS on Windows with a portability gap: hook index mode was 100644, so POSIX clones would ignore the hook (OrderedWork stores 100755); parent fixed the index mode with git update-index --chmod=+x before T3. Verifier supplied regression probes under Tests/tooling/dev-tooling.test.sh covering hook mode and its three rejections, localization parity, and the RimWorldDir override reaching build and tests.

L4 (evidence, native review, lineage review-a11b17340e1b375a): tier high, lenses review-resilience/review-readability/review-reliability over the committed range 7854879..74b856f (8 paths, 623 changed lines). Reviewers ran (3 model runs), refuter found one candidate-caused BLOCKER R3-verify-message-mismatch at scripts/verify.ps1:38. Correction plan 12 diff lines accepted; provider stopped with corrected_candidate_unavailable until the bounded correction was committed as 2d8c5af (5 additions, 1 deletion); targeted validator then approved; exact acknowledge-approved burned the authority (store revision sha256:1e443e40). Delivery now follows ordinary repository policy.

L5 (evidence, parent spot checks): pwsh -NoProfile -File scripts/verify.ps1 exit 0 at every commit after 04c2d07 (build 0 warnings, 8/8 console tests, localization 3 languages x 5 keys, 12 tooling probes); sh .githooks/pre-commit exit 0; hook index mode 100755; git config core.hooksPath = .githooks.

L2 (evidence, 2026-12-25): pwsh 7.6.11 available; OrderedWork tooling sizes: scripts/verify.ps1 31 lines, scripts/verify-localization.ps1 149 lines, .githooks/pre-commit 22 lines, CONTRIBUTING.md 33 lines; OrderedWork sets core.hooksPath=.githooks. Framework tests run as a console app: dotnet run --project Tests/Abysmal.Framework.Tests/Abysmal.Framework.Tests.csproj -c Release -> 8/8 PASS. Framework csproj has no HarmonyDir; RimWorldDir defaults to D:\SteamLibrary\steamapps\common\RimWorld.
