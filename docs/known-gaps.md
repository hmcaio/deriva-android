# Known gaps

What the port knowingly leaves broken or different from 2014. Add an entry when a gap is accepted; remove it when fixed.

| # | Gap | Cause | Decision |
|---|---|---|---|
| G1 | 68 `Rocks` objects in `Scene1` have no mesh, so they neither show nor collide | Their model (GUID `25e9f6601a458834d809c7df61ec3024`) was never in the 2014 repo, probably excluded by its `*.obj` ignore rule. Original files are lost | Leave the gaps (2026-12-02). A later option is to substitute `rock2`-`rock8` |
| G2 | 1 `rock` object in `Scene1` has no mesh | Unexplained | Leave it |
| G3 | Fractals all flock to the first waypoint instead of the nearest | 2014 bug in `FractalMan.SearchNearestNode` | Keep the 2014 behavior |
| G4 | No 2014 screenshot or video in either repo to compare the look against | Never committed | Open: supply one if it exists |
