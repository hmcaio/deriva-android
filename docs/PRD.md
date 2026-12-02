# PRD: deriva-android

## Vision

Bring Deriva, a 2014 contemplative, audio-reactive 3D flight game (design thesis, FAAC-UNESP), back as a modern Unity build that runs on the author's Android phone. For fun, single user.

## Scope

In:
- The existing gameplay on Android: touch steering, accelerometer recentering, three scenes (menu, level, loading), four music tracks.
- Screenshot menu that saves to the phone gallery.
- The 2014 app icon and splash screen.
- Unity 6.3 LTS, URP ([ADR 0001](adr/0001-unity-6-3-lts.md), [0002](adr/0002-urp-render-pipeline.md)).

Out:
- Play Store release, signing, store listing.
- Facebook login/posting and the Windows Phone 8 build ([ADR 0003](adr/0003-new-repo-drop-wp8-and-facebook.md)).
- New content, new levels, Input System migration ([ADR 0004](adr/0004-keep-legacy-input-manager.md)).
- iOS, desktop, Web.

## Success criteria

- Installs by `adb install` and plays `Scene0` through `Scene1` on the author's phone (Android 11) with no crash in a 10 minute session.
- Looks like the 2014 build: flat colors, exponential fog, audio-reactive color.
- Holds 60 fps on `Scene1`. The 2014 build locked to 45, which a 60 Hz screen cannot pace evenly; the Nave keeps its 2014 turn speed. Set `Application.targetFrameRate` explicitly, since Unity on Android defaults to 30.
- Touch gestures, back button and screenshot-to-gallery work.

## Constraints

- Music, models and the logo (icon and splash) are by Jéssica Garcia ([ADR 0005](adr/0005-license.md)). Other images and assets are assumed to be by the two authors; confirm before the repo goes public.
- Source of truth for the original behavior is the 2014 repo, `hmcaio/DerivaGitHub`.

## Plan

Feature specs and plans: [features/](features/README.md). Accepted shortfalls: [known gaps](known-gaps.md).
