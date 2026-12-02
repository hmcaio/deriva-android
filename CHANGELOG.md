# Changelog

Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). One line per entry, user-visible effect first. Versions follow SemVer and match the Android `bundleVersion`.

## [Unreleased]

## [0.1.0] - 2026-12-02

### Added

- The 2014 game, imported into Unity 6.3: its three scenes load and play in the Editor.
- The 2014 flat colors and periwinkle fog, in place of all-white objects.
- Glows around Fractals, replacing the light halos that URP does not draw.
- Fractal and Portal lights as bright as in 2014.
- Fractals change color with the music again, and the music no longer fades as the Nave flies away.
- The screen fades, ambient tint, tutorial circle and screenshot menu, rebuilt on uGUI.
- An Android build that installs and starts on a phone.
- Runs at 60 fps, with the Nave turning as fast as at the 2014 rate of 45.
- Tilting steers the way the phone moves, however upright it is held.
- Drag steering takes the same share of the screen at any resolution, so it is no longer twitchy on dense screens.
- The screen stays on while the game is open.
- A hold cut off by leaving the app no longer keeps the Nave thrusting.
- Returning to the app during Sightseeing does not turn the Nave, however the phone is now held.
- Spinning objects are capped at the 2014 speed again.
- The big triangles and big Fractals are solid again and turn slowly, instead of letting the Nave through while spinning wildly.
- Fractals flock with their 2014 strength at any frame rate.
- The camera button saves a screenshot to `Pictures/Deriva` in the phone gallery.
- The 2014 app icon and splash screen, in place of Unity's.

### Removed

- Windows Phone 8 and Facebook support.
