# F006: screenshot to gallery

## What and why

The camera button in the Screenshot menu saves the view to the phone gallery. The 2014 Android path was never written.

## In scope

- Capture the game view without the Screenshot menu.
- Save a PNG to `Pictures/Deriva`, named `Deriva_<date>_<time>.png`.

## Out of scope

- Sharing, Facebook, editing.

## Acceptance criteria

- The image appears in the gallery app, upright, without the menu.
- No storage permission prompt on Android 10 or later.
- A failed save is logged and does not interrupt play.

## Decisions

- Android 10+ only: older versions need a storage permission, and the test device runs Android 11.
