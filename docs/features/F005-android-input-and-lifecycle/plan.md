# F005: plan

Spec: [spec.md](spec.md). Depends on F001; the full control check needs F003.

## Tasks

1. Android settings, then a first APK as early as possible, even before F002, to find build problems. JDK stays the bundled 17.
2. Check Back quits.
3. Scale drag and swipe thresholds by screen size or DPI.
4. Verify accelerometer axes and signs in both landscape directions.
5. Handle `OnApplicationPause`.
6. Set `Screen.sleepTimeout` to never sleep.

## Verification

On the phone, go through the controls table, rotate 180°, background and resume, press Back. Compare the look with the Editor (F002), since mobile GPUs differ. Try the HUD by touch and check that no notch or rounded corner cuts it (F003).
