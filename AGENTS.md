# deriva-android

Unity 6.3 LTS Android port of Deriva (2014, Unity 4.5.5f1). Read [docs/PRD.md](docs/PRD.md) before scope decisions and [GLOSSARY.md](GLOSSARY.md) for game terms. The 2014 source is `~/Projects/DerivaGitHub` (`git@github.com:hmcaio/DerivaGitHub.git`); only its `Unity/` folder matters.

## Workflow

- GitHub flow: short branches off `main`, PR, squash merge. Conventional Commits with game scopes: `feat(ui)`, `fix(shader)`, `feat(android)`, `chore(unity)`, `refactor(input)`.
- Every change to behavior adds one `CHANGELOG.md` line under `[Unreleased]`. Releases are tagged `vX.Y.Z`; the APK goes on the GitHub Release, never in git.
- Each feature gets `docs/features/FNNN-slug/spec.md` then `plan.md` before code. Accepted shortfalls go in `docs/known-gaps.md`. Decisions that are hard to reverse, surprising and a real trade-off go in `docs/adr/` (`domain-modeling` skill).
- Never commit `*.apk`, `*.aab`, keystores, `Library/`, `Temp/`, `Builds/`.

## Unity

- Asset Serialization Force Text, Version Control Visible Meta Files. Commit every `.meta`, `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` + `packages-lock.json`.
- One concern per commit. Do not edit `Scene1` and a prefab in the same commit (YAML diffs are noisy).
- Merge `.unity`/`.prefab` conflicts with UnityYAMLMerge (ships with the editor).
- New code starts with `// SPDX-License-Identifier: GPL-3.0-or-later` ([ADR 0005](docs/adr/0005-license.md)). Assets fall under `LICENSE-ASSETS`.
- Target frame rate is 60 fps (`Application.targetFrameRate`). 2014 locked to 45 and turned the Nave per frame, so per-frame amounts are scaled to that rate.

## Build and run

Unity Hub, Unity 6.3 LTS with Android Build Support, phone with USB debugging, `adb devices` lists it. Build an APK from Build Profiles > Android, then `adb install -r <apk>`. Logs: `adb logcat -s Unity`.

Check without a phone: `unity run . --log-file <log> -- -executeMethod ProjectCheck.Run`, then read the `[check]` lines. The Editor compiles only its own `#if` branch, so this also compiles the Android one.
