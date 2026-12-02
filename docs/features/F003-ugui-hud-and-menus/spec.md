# F003: uGUI HUD and menus

## What and why

The removed `GUITexture`, `GUIText` and `OnGUI` interface returns on uGUI and behaves as in 2014.

## Elements

| Element | 2014 behavior |
|---|---|
| Screen fader | Full screen, periwinkle (130, 130, 216), fades with a quadratic curve around scene loads |
| Ambient overlay | Full-screen `ambient.png` |
| Tutorial circle | Bottom right, 5 px margin. Fades in to 25% opacity, pulses between 1/10 and 1/6 of screen width. Once touched: full color and 1/5 width while held, back to 25% and 1/10 when released. Destroyed after the player is first freed |
| Screenshot menu | `menu-bar.png`, 9/40 of screen height, centered, camera button on its left. Rests with its lower third visible. A downward swipe starting in the top quarter slides it down for 5 s |

## In scope

The four elements above, on all supported aspect ratios.

## Out of scope

- The Facebook button.
- The 2014 debug texts (`_DebugGUIText`, `_FPSViewer`, `_FPS`, `_GUI Text2`), except one FPS readout in development builds, for F004.
- Taking and saving the screenshot (F006). The button only raises the request.

## Acceptance criteria

- Each element behaves as in the table, with mouse in the Editor and touch on the phone.
- Nothing is cut off by a notch or rounded corner.
- No legacy GUI type or `TODO(F003)` remains.
