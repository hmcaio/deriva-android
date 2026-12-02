# deriva-android

Deriva is an experimental, contemplative mobile game: you fly a ship through a surreal world that changes color with the music. It started as a 2014 design thesis (FAAC-UNESP) by Jéssica Garcia and Caio Hideki, built in Unity 4.5.5f1 for Windows Phone 8. This repo migrates it to Unity 6.3 LTS and ports it to Android, for fun.

Original project: [hmcaio/DerivaGitHub](https://github.com/hmcaio/DerivaGitHub).

**Status:** the 2014 assets are imported and compile; it does not look right or run on a phone yet. See [docs/PRD.md](docs/PRD.md) and [docs/features/](docs/features/README.md).

## Build and run

Needs Unity Hub, Unity 6.3 LTS with Android Build Support, and an Android phone with USB debugging.

1. Open the project in Unity Hub.
2. Build Profiles > Android > Build.
3. `adb install -r <apk>`. Logs: `adb logcat -s Unity`.

## Docs

- [PRD](docs/PRD.md): scope and success criteria.
- [GLOSSARY](GLOSSARY.md): game terms.
- [ADRs](docs/adr/): decisions and why.
- [Features](docs/features/README.md): spec and plan per feature.
- [CHANGELOG](CHANGELOG.md).

## License

- Code: [GPL-3.0-or-later](LICENSE).
- Assets (music, 3D models, images; by Jéssica Garcia): [CC BY-NC-SA 4.0](LICENSE-ASSETS).

Why: [ADR 0005](docs/adr/0005-license.md).

---

*Em português:* Deriva é um jogo experimental e contemplativo, projeto de conclusão de curso em Design (FAAC-UNESP, 2014) de Jéssica Garcia e Caio Hideki. Este repositório migra o projeto para Unity 6.3 LTS e o porta para Android.
