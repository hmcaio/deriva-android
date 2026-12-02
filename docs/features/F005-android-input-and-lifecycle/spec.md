# F005: Android input and lifecycle

## What and why

The game installs on the author's phone and is controlled as the 2014 Windows Phone build was.

## Controls

| Input | Effect |
|---|---|
| Hold the Tutorial circle (start scene) | Nave thrusts |
| Hold anywhere (Stage) | Nave thrusts |
| Drag | Steers, relative to where the finger landed. Full turn speed at 100/480 of the screen height |
| Lift the finger in free flight | Sightseeing: no thrust, tilt steers relative to the tilt at lift-off. Top edge away: nose down. A side down: turns to that side. After returning to the app, the pose on return is the reference |
| Swipe down from the top quarter | Screenshot menu |
| Back | Quits |

## In scope

- Android build settings: IL2CPP, ARM64, landscape (both directions), id `com.br.hmcaio`, debug keystore.
- The controls above, pause/resume behavior, and keeping the screen awake.

## Out of scope

- Play Store, release signing, Input System migration, remapping controls.
- Vibration on quit (2014 had it; optional, add only if wanted).

## Acceptance criteria

- `adb install` works and every control behaves as listed.
- Steering sensitivity does not depend on screen resolution. 2014 clamps drag at 100 pixels, which is a far smaller movement on a modern screen.
- Switching apps and returning resumes the game and its music without a jump.
- No crash in a 10 minute session (`adb logcat -s Unity`).

## Decisions

- Keep the screen awake during play: Sightseeing has no touch, so the phone would dim.
- The test device runs Android 11.
- Tilt is read as angles, not as the raw acceleration components 2014 used: held near upright, those pitched the same way for either tip. A side down turns to that side, which 2014's code does the other way round on Android.
