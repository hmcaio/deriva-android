---
status: accepted
---
# Keep the legacy Input Manager

New Unity 6 projects default to the Input System package, but the existing touch, accelerometer and mouse code uses `UnityEngine.Input` (`TouchInputManager`, `PlayerControl`). We set Active Input Handling to the old Input Manager so that code compiles and behaves as in 2014. Migrating to the Input System is a separate, later change, not part of this migration.
