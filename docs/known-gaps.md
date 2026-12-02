# Known gaps

What the port knowingly leaves broken or different from 2014. Add an entry when a gap is accepted; remove it when fixed.

| # | Gap | Cause | Decision |
|---|---|---|---|
| G1 | 68 `Rocks` objects in `Scene1` have no mesh, so they neither show nor collide | Their model (GUID `25e9f6601a458834d809c7df61ec3024`) was never in the 2014 repo, probably excluded by its `*.obj` ignore rule. Original files are lost | Leave the gaps (2026-12-02). A later option is to substitute `rock2`-`rock8` |
| G2 | 1 object, `rock_038` in the `Portal` prefab, has no mesh | It points to a mesh that `portal.fbx` no longer contains | Leave it |
| G3 | Fractals all flock to the first waypoint instead of the nearest | 2014 bug in `FractalMan.SearchNearestNode` | Keep the 2014 behavior |
| G4 | No 2014 screenshot or video in either repo to compare the look against | Never committed | None exists (2026-12-02). The look is judged from memory and the 2014 settings |
| G5 | Prefabs `Eletrosfera_old`, `track2` and `track_complete` have missing references | Stale in 2014; nothing uses them | Leave them |
| G6 | Quitting logs null reference errors from `AudioManager.Instance` | 2014 code reads the singleton while it is being destroyed | Leave until it causes harm |
| G7 | The screenshot button is the camera icon alone | 2014 drew it with the default `OnGUI` button box behind | Keep the icon alone (2026-12-02) |
| G8 | The log warns of triangles over 500 units in the `limits` mesh | Unity checks the raw mesh. `_Limits` scales it by 0.18, leaving edges of at most 498 units | Leave the model as it is (2026-12-02) |
