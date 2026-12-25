# Contributing to Abysmal Framework

Thanks for wanting to improve Abysmal Framework. This project is released under the MIT License; see [`LICENSE`](LICENSE).

## Issues and pull requests

- Open an **issue** to report a bug or propose an idea.
- Open a focused **pull request** for a change. Keep it to **one behavior per PR** so it can be reviewed and reverted cleanly.

## Local hooks

Activate the repository pre-commit hook once per clone:

```sh
git config core.hooksPath .githooks
```

The hook stays fast: it does not build or run the game. It checks staged whitespace errors, staged `bin/` or `obj/` build output, and conflict markers in staged added lines.

## Before requesting review

A pull request is ready for review when:

- The project builds and `pwsh scripts/verify.ps1` passes, including the tooling regression suite (`sh Tests/tooling/dev-tooling.test.sh`).
- Keyed localization stays at parity across **English**, **Spanish** and **Spanish (Latin America)** (`Languages/{English,Spanish,SpanishLatin}/Keyed/Abysmal.Framework.xml`) and agrees with the keys referenced from `Source/`.
- **Tests accompany behavior changes**; a behavior change without test coverage is not ready.
- The change respects the framework boundary: generic UI kit and RimWorld-free infrastructure only; no gameplay rules or domain state. See [`README.md`](README.md) and [`AGENTS.md`](AGENTS.md).
- Documentation, localization keys and tests accompany behavior changes; contract changes update [`API.md`](API.md) and [`README.md`](README.md).

## Clean-room rule

Do not paste code or assets from mods with restrictive, non-commercial or unknown licenses. If you used a reference mod to understand behavior or UX, cite it in the PR and say what you consulted (for example, a capability check or a UI pattern). Concepts and public API behavior are fine; copied implementation or art is not.

## AI assistance

If AI assistance was used to prepare the PR, declare it in the PR body and describe what it helped with.

## Licensing of contributions

By submitting a contribution you agree that it is accepted under the repository's [MIT License](LICENSE). The maintainer reviews every change, may restructure it, and has the last word on whether and how it is merged.

## Do not include

Do not attach or commit saves, generated build output, `Config/` user data, or any private data (personal information, tokens, credentials, or logs containing them).
