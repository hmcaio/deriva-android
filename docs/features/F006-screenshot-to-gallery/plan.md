# F006: plan

Spec: [spec.md](spec.md). Depends on F003 (button) and F005 (build).

## Tasks

1. Hide the menu, wait for end of frame, `ScreenCapture.CaptureScreenshotAsTexture`, encode to PNG, destroy the texture, show the menu.
2. Insert into MediaStore through `AndroidJavaObject`; add a Java plugin only if that is not enough.
3. In the Editor, write to `Application.persistentDataPath` instead.

The 2014 code rotated the captured image to work around Windows Phone; do not port that.

## Verification

Take screenshots in both landscape directions and open them in the gallery.
