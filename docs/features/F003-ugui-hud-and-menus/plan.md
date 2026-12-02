# F003: plan

Spec: [spec.md](spec.md). Depends on F001. Reference: `GameMaster.cs`, `TouchTut.cs`, `SSMenu.cs` in the old repo.

## Tasks

1. One persistent Canvas (Screen Space Overlay, Scale With Screen Size, landscape reference). Keep the 2014 proportions of screen size, not pixel values.
2. Fader and ambient overlay as `Image`; fades keep their curve and durations from `Constants`.
3. Tutorial circle: `Image` plus the existing state logic; replace `GUITexture.HitTest` with `RectTransformUtility.RectangleContainsScreenPoint`.
4. Screenshot menu: replace `OnGUI` with an animated panel and `Button`. A touch on the button must not also steer the Nave.
5. Safe area handling.
6. Development-build FPS readout replacing `FPSViewer`; delete the debug texts.

Use the `ui-ugui` skill.

## Verification

Play in the Editor at 16:9 and 20:9, run the tutorial from first launch, open the menu and let it time out. Repeat on the phone.
